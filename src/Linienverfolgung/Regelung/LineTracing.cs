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
using System.Xml.Serialization;

namespace Linienverfolgung
{
    delegate void PointEventHandler();
    internal class LineTracing
    {
        //Events
        public event PointEventHandler? Detected;

        //Abhängigkeiten
        private I2c i2c = I2c.Instance;                   
        private UartMessung subsonic = UartMessung.Subsonic;
        private StepperMotor steppermotor = new StepperMotor();
        private readonly GpioController gpio = InitGPIO.gpio;

        //Locks
        private object gpioLock = new object();

        //Zustand
        private bool hindernisDetected = false; 
        private bool point = false; //true falls kein Punkt oder Hindernis erreicht

        //Motorparameter
        private int speedRight = 2000;  //default Speed
        private int speedLeft = 2000;   //default Speed
        private static Resolution resolution = Resolution.QuarterStep;


        //enum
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
      

        //Hilfsmethoden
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
        private void SetSafePin(int pin, PinValue Value)
        {
            lock (gpioLock) // mehrfach Zugriff auf gpio wird vermieden
            {
                gpio.Write(pin, Value);
            }
        }
        private void MoveRight()
        {
            while (!point && !hindernisDetected)
            {
                SetSafePin(InitGPIO.Step_L, PinValue.High);
                DelayMicroseconds(speedRight);
                SetSafePin(InitGPIO.Step_L, PinValue.Low);
                DelayMicroseconds(speedRight);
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
        private void ReadBH1750Values(int[] bh1750Values)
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
        }
        private float CalculatePosition(int[] bh1750Values)
        {
            int[] positionweights = { -3, -2, -1, 1, 2, 3 }; // Gewichtung je nach Sensor
            long weightedSum = 0;
            long total = 0;
            for (int i = 0; i <= 5; i++)
            {
                weightedSum += bh1750Values[i] * positionweights[i];
                total += bh1750Values[i];
            }
            return (float)weightedSum / total;

        }
        private int Linecorrection(int[] bh1750Values)
        {
            /*
             * returns 1: robot is right from line
             * return 2: robot ist left from line
             */
            for (int i = 0; i <= 5; i++)
            {
                if (bh1750Values[i] > i2c.Regelgrösse)
                {
                    if (i <= (int)Bh1750Array.ControlRight)
                    {
                        return 1;
                    }
                    else if (i >= (int)Bh1750Array.ControlLeft)
                    {
                        return 2;

                    }
                }
            }
            return 0;
        }
        //Control Loop

        private void ControlLoop()
        {
            //Regel Parameter
            const int baseSpeed = 400;
            const int minValue = 250; // maximum Speed
            const int maxValue = 2000; //minimum Speed

            int Kp = 90;
            int Kd = 800;

            //Rampe Parameter
            int slowDistance = 250;       //Distanz ab wann das Fahrzeug langsamer fahren soll
            int slowFactorUart = 20;          // Faktor wie fest abgebremst werden soll

            //Variabeln
            bool lineNotDetectedMode = false;
            float previousPosition = 0;
            float derivative = 0;
            double slow = 0;
            int[] bh1750Values = new int[8];
            float correction = 0;
            float position = 0;
            int speedRightBare = 0;
            int speedLeftBare = 0;
            bool lineDetected = false;
            point = false;
            hindernisDetected = false;
            int lineCorrectionValue = 0;

            i2c.ChooseChannel((byte)BH1750Pos.all); // Alle Helligkeitssensoren messen
            i2c.WriteBh1750(0x13, 20);

            while (!point && !hindernisDetected)
            {
                ReadBH1750Values(bh1750Values);

                //Überprüft ob sich ein Sensor auf der Linie befindet
                lineDetected = false;
                for(int i =0; i<=5; i++)
                {
                    //Console.WriteLine($"Der Helligkeitswert von {array} lautet {bh1750Values[(int)array]}."); 
                    if (bh1750Values[i] > i2c.Regelgrösse)
                    {
                        lineDetected = true;
                    }
                }
                //Überprüft ob ein Punkt erkannt wurde
                if ((bh1750Values[(int)Bh1750Array.LeftDown] >= i2c.Führgrösse) && 
                    (bh1750Values[(int)Bh1750Array.RightDown] >= i2c.Führgrösse) &&
                    (bh1750Values[(int)Bh1750Array.Center] >= i2c.Führgrösse))
                {
                    point = true;
                    Detected?.Invoke();
                    break;
                }
                else if (lineDetected == true && lineNotDetectedMode == false )
                {
                    /*Regelung so lange die Linie erkannt wird*/

                    gpio.Write(InitGPIO.DIR_L, PinValue.High);                          //Vorwärts fahren
                    gpio.Write(InitGPIO.DIR_R, PinValue.Low);

                    position = CalculatePosition(bh1750Values);

                    derivative = position - previousPosition;

                    correction = Kp * position + Kd * derivative;
                    
                    previousPosition = position;

                    //slow = 0;                                                   //slow factor for subsonic

                    if (subsonic.Distance < slowDistance && subsonic.Distance != 0)
                    {//wird langsamer sobald eine Hindernis erkennt wird
                        SetResolution(Resolution.EighthStep);
                        //slow = (slowDistance - subsonic.Distance) * slowFactorUart;
                    }
                    else
                    {
                        SetResolution(resolution);
                    }

                    speedRightBare = baseSpeed + (int)correction;
                    speedLeftBare = baseSpeed - (int)correction;

                    speedRight = Math.Clamp(speedRightBare, minValue, maxValue);
                    speedLeft = Math.Clamp(speedLeftBare, minValue, maxValue);
                }
                else if (lineDetected == false || lineNotDetectedMode == true)
                { /*Falls keine Linie mehr erkannt wird fährt er Rückwärt und misst die welcher Sensor als erstes angibt, damit weis er auf welche Seite er korrigieren muss.
                   * Danach dreht er sich so lange bis der Sensor vorne angibt.
                   */
                    lineNotDetectedMode = true;
                    gpio.Write(InitGPIO.DIR_L, PinValue.Low); //Fährt rückwärts
                    gpio.Write(InitGPIO.DIR_R, PinValue.High);
                    speedLeft = 600;
                    speedRight = 600;

                    if (lineCorrectionValue == 0)
                    {
                        lineCorrectionValue = Linecorrection(bh1750Values);
                    }

                    if ((bh1750Values[(int)Bh1750Array.Center] > i2c.Regelgrösse) && lineCorrectionValue != 0)
                    {
                        gpio.Write(InitGPIO.DIR_L, PinValue.High);  //Vorwärts fahren
                        gpio.Write(InitGPIO.DIR_R, PinValue.Low);
                        if (lineCorrectionValue == 1)
                        {
                            speedLeft = 2000;
                            speedRight = 300;
                        }
                        else if (lineCorrectionValue == 2)
                        {
                            speedLeft = 300;
                            speedRight = 2000;
                        }
                        while (bh1750Values[(int)Bh1750Array.Front] < i2c.Regelgrösse)
                        {
                            ReadBH1750Values(bh1750Values);
                        }
                        lineCorrectionValue = 0;
                        lineNotDetectedMode = false;
                    }
                }

                Thread.Sleep(16);
            }
            i2c.ChooseChannel((byte)BH1750Pos.all); // Alle Helligkeitssensoren auswählen
            i2c.WriteBh1750(0x0, 1); // Schaltet alle Sensoren in den PowerDown modus
        }
        public bool Start()
        {
            // Ultraschallsensor Hinderniserkannt Event abbonieren
            subsonic.Detected += HindernisDetected;
            // Punkt erkannt von Hindernis abboniert
            Detected += subsonic.PointDetacted;

            Thread threadUltraschall = new Thread(subsonic.StarteMessung);  //Thread für Sensormessung
            threadUltraschall.Priority = ThreadPriority.Highest;
            threadUltraschall.Start();

            Thread threadControl = new Thread(ControlLoop);                         //Thread für Regelung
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
