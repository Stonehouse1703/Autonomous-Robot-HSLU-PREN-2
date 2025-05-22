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
using System.Security.Cryptography;
using System.Linq.Expressions;

namespace Linienverfolgung
{
    delegate void PointEventHandler();
    internal class LineTracing
    {
        public event PointEventHandler? Detected;
        private UartMessung uartMessung; //evt in der Funktion start definieren
        private I2c i2c = I2c.Instance;                    //Instanz von I2C
        private StepperMotor steppermotor = new StepperMotor();

        private enum BH1750Pos
        {
            Front = 0b_0000_0001, RightUp = 0b_0000_0010, RightDown = 0b_0000_0100,
            ControlRight = 0b_0000_1000, Center = 0b_0001_0000, ControlLeft = 0b_0010_0000,
            LeftDown = 0b_0100_0000, LeftUp = 0b_1000_0000, all = 0b_1111_1111
        }
        private enum Bh1750Array
        {
           RightUp, RightDown, ControlRight, ControlLeft, LeftDown, LeftUp, Center, Front
        }
        private enum Resolution
        {
            fullsteps = 1, halfsteps = 2, QuarterStep = 4, EighthStep = 8
        }

        //Parameter
        private int speedRight = 2000;  //default Speed
        private int speedLeft = 2000;   //default Speed
        private static Resolution resolution = Resolution.QuarterStep;
        private readonly GpioController gpio = InitGPIO.gpio;
        private object gpioLock = new object();
        private object stepLock = new object();
        object _lock = new object();
        private bool hindernisDetected = false;
        private bool point = false; //true falls kein Punkt oder Hindernis erreicht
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
            while (!point && !hindernisDetected)
            {
                SetSafePin(InitGPIO.Step_L, PinValue.High);
                DelayMicroseconds(speedRight);
                SetSafePin(InitGPIO.Step_L, PinValue.Low);
                DelayMicroseconds(speedLeft);
            }
        }
        private void MoveLeft()
        {
            while (!point && !hindernisDetected)
            {
                SetSafePin(InitGPIO.Step_R, PinValue.High);
                DelayMicroseconds(speedLeft);
                SetSafePin(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds(speedLeft);
            }
        }

        private void Control()
        {
            //Regel Parameter
            const int baseSpeed = 400;
            int minValue = 250; // maximum Speed
            int maxValue = 2000; //minimum Speed
            int[] positionweights = { -3, -2, -1, 1, 2, 3 }; // Gewichtung je nach Sensor
            int Kp = 90;
            int Kd = 1000;
            int Ki = 0;

            //Rampe Parameter
            int slowDistance = 200;       //Distanz ab wann das Fahrzeug langsamer fahren soll
            int slowFactorUart = 10;          // Faktor wie fest abgebremst werden soll
            int startFactor = 40;

            //Variabeln
            float integral = 0;
            float previousPosition = 0;
            float derivative = 0;
            double slow = 0;
            int[] bh1750Values = new int[8];
            long weightedSum = 0;
            long total = 0;
            float correction = 0;
            float position = 0;
            int speedRightBare = 0;
            int speedLeftBare = 0;
            bool lineDetected = false;
            point = false;
            hindernisDetected = false;

            i2c.ChooseChannel((byte)BH1750Pos.all); // Alle Helligkeitssensoren messen
            i2c.WriteBh1750(0x13, 20);

            //Er startet mit einer Rampe vom Punkt aus
            while((bh1750Values[(int)Bh1750Array.LeftDown] >= i2c.Führgrösse) &&
                    (bh1750Values[(int)Bh1750Array.RightDown] >= i2c.Führgrösse) &&
                    (bh1750Values[(int)Bh1750Array.Center] >= i2c.Führgrösse))
            {
                if (speedRight > baseSpeed)
                {
                    speedRight -= startFactor;
                }
                if (speedLeft > baseSpeed)
                {
                    speedLeft -= startFactor;
                }
                i2c.ChooseChannel((byte)BH1750Pos.LeftDown);
                bh1750Values[(int)Bh1750Array.LeftDown] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.RightDown);
                bh1750Values[(int)Bh1750Array.RightDown] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.Center);
                bh1750Values[(int)Bh1750Array.Center] = i2c.ReadBH1750();
                Thread.Sleep(20);
            }

            while (!point && !hindernisDetected)
            {
                i2c.ChooseChannel((byte)BH1750Pos.Front);
                bh1750Values[(int)Bh1750Array.Front] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.RightUp);
                bh1750Values[(int)Bh1750Array.RightUp] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.RightDown);
                bh1750Values[(int)Bh1750Array.RightDown] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.ControlRight);
                bh1750Values[(int)Bh1750Array.ControlRight] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.Center);
                bh1750Values[(int)Bh1750Array.Center] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.ControlLeft);
                bh1750Values[(int)Bh1750Array.ControlLeft] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.LeftDown);
                bh1750Values[(int)Bh1750Array.LeftDown] = i2c.ReadBH1750();
                i2c.ChooseChannel((byte)BH1750Pos.LeftUp);
                bh1750Values[(int)Bh1750Array.LeftUp] = i2c.ReadBH1750();

                //Überprüft ob sich ein Sensor auf der Linie befindet
                lineDetected = false;
                for(int i =0; i<=5; i++)
                {
                    //Console.WriteLine($"Der Helligkeitswert von {array} lautet {bh1750Values[(int)array]}."); 
                    if (bh1750Values[i] > i2c.Regelgrösse)
                    {
                        lineDetected = true;
                    }
                    //else
                    //{
                    //    bh1750Values[i] = 0;
                    //}
                }
                //Überprüft ob ein Punkt erkannt wurde
                if ((bh1750Values[(int)Bh1750Array.LeftDown] >= i2c.Führgrösse) && 
                    (bh1750Values[(int)Bh1750Array.RightDown] >= i2c.Führgrösse) &&
                    (bh1750Values[(int)Bh1750Array.Center] >= i2c.Führgrösse))
                {
                    Console.WriteLine("Punkt erreicht");
                    point = true;
                    if (Detected != null) //Event point detected wird ausgeführt
                    {
                        Detected();
                    }
                }
                else if (lineDetected == true )
                {
                    weightedSum = 0;
                    total = 0;
                    for (int i = 0; i <= 5; i++)
                    {
                        weightedSum += bh1750Values[i] * positionweights[i];
                        total += bh1750Values[i];
                    }
                    /*
                    * position = 0 Linie in der Mitte
                    * position = negativ Linie ist Rechts
                    * position = positiv Linie ist Links
                    */
                    position = (float)weightedSum / total;
                    derivative = position - previousPosition;
                    integral += position;

                    correction = Kp * position + Kd * derivative;
                    
                    previousPosition = position;


                    integral = Math.Clamp(integral, -100, 100);
                    

                    Console.WriteLine($"Correction is{correction}");


                    if (uartMessung.Distance < slowDistance && uartMessung.Distance != 0)
                    {//wird langsamer sobald eine Hindernis erkennt wird
                        slow = (slowDistance - uartMessung.Distance) * slowFactorUart;
                    }
                    //else if (bh1750Values[(int)Bh1750Array.Front] < i2c.Regelgrösse)
                    //{//wird langsamer sobald der Sensor vorne nicht mehr auf der Linie ist
                    //    if(slow<1000)
                    //    slow += slowFactorBh1750;
                    //}
                    //else
                    //{
                    //    if (slow > 0)
                    //    {
                    //        slow -= slowFactorBh1750;
                    //    }
                    //}

                    //if ((bh1750Values[(int)Bh1750Array.Front] < i2c.Regelgrösse)&& (correction<0))
                    //{

                    //}
                    speedRightBare = baseSpeed + (int)correction + (int)slow;
                    speedLeftBare = baseSpeed - (int)correction + (int)slow;

                    speedRight = Math.Clamp(speedRightBare, minValue, maxValue);
                    speedLeft = Math.Clamp(speedLeftBare, minValue, maxValue);
                }
                Thread.Sleep(16);
            }
            i2c.ChooseChannel((byte)BH1750Pos.all); // Alle Helligkeitssensoren auswählen
            i2c.WriteBh1750(0x0, 1); // Schaltet alle Sensoren in den PowerDown modus
        }
        public bool Start()
        {
            uartMessung = new UartMessung();
            // Ultraschallsensor Hinderniserkannt Event abbonieren
            uartMessung.Detected += HindernisDetected;
            // Punkt erkannt von Hindernis abboniert
            Detected += uartMessung.PointDetacted;

            Thread threadUltraschall = new Thread(uartMessung.StarteMessung);  //Thread für Sensormessung
            threadUltraschall.Priority = ThreadPriority.Highest;
            threadUltraschall.Start();

            Thread threadControl = new Thread(Control);                         //Thread für Regelung
            threadControl.Priority = ThreadPriority.AboveNormal;
            threadControl.Start();


            gpio.Write(InitGPIO.DIR_L, PinValue.High);                          //Vorwärts fahren
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            SetResolution(resolution);

            Thread threadLeft = new Thread(MoveLeft);                           //Thread für Motor links 
            threadLeft.Priority = ThreadPriority.Normal;
            threadLeft.Start();

            Thread threadRight = new Thread(MoveRight);                         // Thread für Motor rechts
            threadRight.Priority = ThreadPriority.Normal;
            threadRight.Start();

            threadControl.Join();   //thread werden beendet sobald ein Punkt oder Linie erkannt wird
            threadLeft.Join();
            threadRight.Join();
            threadUltraschall.Join();

            if (hindernisDetected)  //Falls eine Pylone erkennt wird muss er zurückfahren
            {
                return true;
            }
            else { return false; }
        }
        public void HindernisDetected()
        {
            hindernisDetected = true;
        }
    }
}
