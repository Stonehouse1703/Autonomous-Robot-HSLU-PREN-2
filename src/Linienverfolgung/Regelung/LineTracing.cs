using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Device.Gpio;
using System.Device.I2c;
using System.Diagnostics;
using System.Reflection;
using System.Diagnostics.Metrics;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Init_Gpio;

namespace Linienverfolgung
{
    internal class LineTracing
    {
        private I2cBus bus;
        private I2c Multiplexer;
        private I2c BH1750;
        public LineTracing() {
            bus = I2cBus.Create(1);
            Multiplexer = new I2c(bus, 0x70);
            BH1750 = new I2c(bus, 0x23);
        }
        private enum BH1750Pos
        {
            Front = 0b_0000_0001, RightUp = 0b_0000_0010, RightDown = 0b_0000_0100,
            ControlRight = 0b_0000_1000, Center = 0b_0001_0000, ControlLeft = 0b_0010_0000,
            LeftDown = 0b_0100_0000, LeftUp = 0b_1000_0000, all = 0b_1111_1111
        }
        private enum Bh1750Array
        {
            Front, RightUp, RightDown, ControlRight, Center, ControlLeft, LeftDown, LeftUp
        }
        private enum Resolution
        {
            fullsteps = 1, halfsteps = 2, QuarterStep = 4, EighthStep = 8
        }
        object _lock = new object();

        //Parameter
        private volatile int speedRight = 400;  //default Speed
        private volatile int speedLeft = 400;   //default Speed
        private const int baseSpeed = 400;
        private int[] positionweights = { 0, -3, -2, -1, 0, 1, 2, 3 }; // Gewichtung je nach Sensor
        private int[] sumweights =      { 0, 1, 1, 1, 0, 1, 1, 1 };
        private int Kp = 50;
        private static Resolution resolution = Resolution.QuarterStep;
        private readonly GpioController gpio = InitGPIO.gpio;
        private int Führgrösse;
        private int[] bh1750Values = new int[8];
        private volatile bool point = true; //true falls kein Punkt oder Hindernis erreicht
        private object gpioLock = new object();
        private object stepLock = new object();

        //Orientierung
        private double x = 0;
        private double y = 0;
        private double orientation = Math.PI/2; //90° ist Geradeaus
        private const double Radabstand = 0.200;//Meter
        private const double RadRadius = 0.025;
        private const double stepsPerRevolution = 800; //Fullseps = 200, halfsteps =400, quarterSteps=800;
        private double distancePerStept = (2 * Math.PI * RadRadius) / stepsPerRevolution;
        private double leftDistance = 0;
        private double rightDistance = 0;
        private volatile int leftSteps;
        private volatile int rightSteps;

        static void DelayMicroseconds(int microseconds)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            
            long ticks = microseconds * (System.Diagnostics.Stopwatch.Frequency / 1_000_000);

            while (sw.ElapsedTicks < ticks) { }
        }
        private void SetResolution(Resolution Resolution)
        {
            if (Resolution == Resolution.fullsteps)
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
            }
            else if (Resolution == Resolution.halfsteps)
            {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
            }
            else if (Resolution == Resolution.QuarterStep)
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.High);
            }
            else if (Resolution == Resolution.EighthStep)
            {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.High);
            }
            else
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                Console.WriteLine("Error micro Step incorrect");
            }
        }
        private void SetSafePin(int Pin, PinValue Value)
        {
            lock (gpioLock) // mehrfach Zugriff auf gpio wird vermieden
            {
                gpio.Write(Pin, Value);
            }
        }
        private void MoveRight()
        {
            while (Point)
            { 
                SetSafePin(InitGPIO.Step_L, PinValue.High);
                DelayMicroseconds(SpeedRight);
                SetSafePin(InitGPIO.Step_L, PinValue.Low);
                DelayMicroseconds(SpeedLeft);
                rightSteps +=  1;
            }
        }
        private void MoveLeft()
        {
            while (Point)
            {
                SetSafePin(InitGPIO.Step_R, PinValue.High);
                DelayMicroseconds(speedLeft);
                SetSafePin(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds(speedLeft);
                leftSteps +=  1;
            }

        }
        private void Calibration()
        {
            int initFloor;
            Multiplexer.ChooseChannel((byte)BH1750Pos.all);
            BH1750.WriteBh1750(0x13, 20);
            Multiplexer.ChooseChannel((byte)BH1750Pos.Center);
            bh1750Values[(int)Bh1750Array.Center] = BH1750.ReadBH1750();
            Console.WriteLine($"Der Initialisierungswert der Linie lautet {bh1750Values[(int)Bh1750Array.Center]}");

            Multiplexer.ChooseChannel((byte)BH1750Pos.LeftDown);
            bh1750Values[(int)Bh1750Array.LeftDown] = BH1750.ReadBH1750();
            Multiplexer.ChooseChannel((byte)BH1750Pos.RightDown);
            bh1750Values[(int)Bh1750Array.RightDown] = BH1750.ReadBH1750();

            initFloor = (bh1750Values[(int)Bh1750Array.RightDown] + bh1750Values[(int)Bh1750Array.LeftDown]) / 2;

            Console.WriteLine($"Der Helligkeitswert des Boden lautet {bh1750Values[(int)Bh1750Array.LeftDown]}");

            Führgrösse = (bh1750Values[(int)Bh1750Array.Center] + initFloor) / 4; //Führgrösse
            Console.WriteLine($"Die Führgrösse lautet {Führgrösse}");

        }
        private void Control()
        {

            long weightedSum = 0;
            long total = 0;
            float correction = 0;
            float position = 0;
            bool lineDetected = false;
            point = true;

            //Vorwärts fahren
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            SetResolution(resolution);

            //Befehl zum messen
            Multiplexer.ChooseChannel((byte)BH1750Pos.all);
            BH1750.WriteBh1750(0x13, 20);

            Thread threadLeft = new Thread(MoveLeft);        //Task für Motor links und rechts
            threadLeft.IsBackground = true;
            threadLeft.Priority = ThreadPriority.Normal;
            threadLeft.Start();

            Thread threadRight = new Thread(MoveRight);
            threadRight.IsBackground = true;
            threadRight.Priority = ThreadPriority.Normal;
            threadRight.Start();


            while (Point)
            {
                
                // Misst alle Sensorwerte und passt sie an
                Multiplexer.ChooseChannel((byte)BH1750Pos.Front);
                bh1750Values[(int)Bh1750Array.Front] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.RightUp);
                bh1750Values[(int)Bh1750Array.RightUp] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.RightDown);
                bh1750Values[(int)Bh1750Array.RightDown] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.ControlRight);
                bh1750Values[(int)Bh1750Array.ControlRight] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.Center);
                bh1750Values[(int)Bh1750Array.Center] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.ControlLeft);
                bh1750Values[(int)Bh1750Array.ControlLeft] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.LeftDown);
                bh1750Values[(int)Bh1750Array.LeftDown] = BH1750.ReadBH1750();
                Multiplexer.ChooseChannel((byte)BH1750Pos.LeftUp);
                bh1750Values[(int)Bh1750Array.LeftUp] = BH1750.ReadBH1750();


                //Überprüft ob sich ein Sensor auf der Linie befindet
                lineDetected = false;
                foreach (Bh1750Array array in Enum.GetValues(typeof(Bh1750Array)))
                {
                    //Console.WriteLine($"Der Helligkeitswert von {array} lautet {bh1750Values[(int)array]}."); //---------------------------------------------------------
                    if (bh1750Values[(int)array] > Führgrösse)
                    {
                        lineDetected = true;
                        break;
                    }
                }
                //Überprüft ob ein Punkt wurde
                if ((bh1750Values[(int)Bh1750Array.LeftDown] >= Führgrösse) && (bh1750Values[(int)Bh1750Array.RightDown] > Führgrösse) ||
                    (bh1750Values[(int)Bh1750Array.LeftUp] >= Führgrösse) && (bh1750Values[(int)Bh1750Array.ControlLeft] > Führgrösse) ||
                     (bh1750Values[(int)Bh1750Array.RightUp] >= Führgrösse) && (bh1750Values[(int)Bh1750Array.ControlRight] > Führgrösse))
                {
                    Console.WriteLine("Punkt oder Hindernis erreicht");
                    gpio.Write(InitGPIO.DIR_L, PinValue.Low);
                    gpio.Write(InitGPIO.DIR_R, PinValue.Low);
                    point = false;
                }
                else if (lineDetected == true)
                {
                    weightedSum = 0;
                    total = 0;
                    foreach (Bh1750Array array in Enum.GetValues(typeof(Bh1750Array)))
                    {
                        weightedSum += bh1750Values[(int)array] * positionweights[(int)array];
                        total += bh1750Values[(int)array] + sumweights[(int)array];
                    }
                    /*
 * position = 0 Linie in der Mitte
 * position = negativ Linie ist Rechts
 * position = positiv Linie ist Links
 */

                    position = (float) weightedSum/total;
                    Console.WriteLine($"Die Position lautet {position}."); //---------------------------------------------------------
                    correction = Kp * position;
                    speedRight = baseSpeed + (int)correction;
                    speedLeft = baseSpeed - (int)correction;
                    //Console.WriteLine($"Speed Rechts ist {speedRight}, Speed Links ist {speedLeft}"); //---------------------------------------------------------
                }
                Orientation();
                Thread.Sleep(5); //-------------------------------------------------------------------------------------------------------
            }
        }

        public void Start()
        {
            Thread threadControl = new Thread(Control);
            threadControl.IsBackground = false;
            threadControl.Priority = ThreadPriority.Highest;
            threadControl.Start();
            Console.WriteLine("Thread Control wurde erstellt");
        }
        private void Orientation() 
        {
            lock (stepLock)
            {
                double deltaDistance;
                double deltaAngle;
                double orientationDeg;

                leftDistance = leftSteps * distancePerStept;
                rightDistance = rightSteps * distancePerStept;
                deltaDistance = (rightDistance + leftDistance) / 2;
                deltaAngle = (rightDistance - leftDistance) / Radabstand; // in Radiant


                x += deltaDistance * Math.Cos(orientation);
                y += deltaDistance * Math.Sin(orientation);
                orientation += deltaAngle;

                orientation = orientation % (2 * Math.PI); // normieren zweischen 0 und 2pi
                if (orientation < 0)
                    orientation += 2 * Math.PI;


                orientationDeg = orientation * 360 / (2 * Math.PI);
                Console.WriteLine($"x:{x} , y:{y} , Ausrichtung:{orientationDeg}");

                leftSteps = 0;
                rightSteps = 0;
            }
        }

        //Getter/Setter
        public bool Point
        {
            get { return point; }
        }
        private int SpeedRight
        {
            get { return speedRight; }
        }
        private int SpeedLeft {
            get { return speedLeft; }

        }
    }
}   
