using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Device.Gpio;
using System.Diagnostics;
using Init_Gpio;

namespace Linienverfolgung
{
    internal class Heben
    {
        public void PrepareGlocke()
        {
            Console.WriteLine("Glocke initialisieren");
            HebeBisOben();
            SenkenBisUnten();
            Hindernisheben(); 
            Console.WriteLine("Glocke initialisiert");
        }
        
        private readonly GpioController gpio = InitGPIO.gpio;

        public void HebeBisOben()
        {
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
            gpio.Write(InitGPIO.Heben_IN1, PinValue.High);
            Thread.Sleep(50); // save EMV problems with DC_motor

            while (gpio.Read(InitGPIO.Endanschlag_oben) == PinValue.High ) //Evtl. Fehler abfangen
            {
                // warte bis Endschalter oben erreicht oder 5s Timeout
                Thread.Sleep(5);
            }
            gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
        }
        public void Hindernisheben()
        {
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
            gpio.Write(InitGPIO.Heben_IN1, PinValue.High);
            Thread.Sleep(400); 

            gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
        }
        public void SenkenBisUnten()
        {
            StepperMotor stepperMotor = new StepperMotor();
            Hubmagnet hubmagnet = new Hubmagnet();

            gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
            gpio.Write(InitGPIO.Heben_IN2, PinValue.High);
            Thread.Sleep(50); // save EMV problems with DC_moto

            /*Wenn nach 5 Sekunden, der Endanschlag nicht angibt fährt er wieder nach oben und ein wenig zurück*/
            var timeout = TimeSpan.FromSeconds(3);
            var stopwatch = Stopwatch.StartNew();

            while (gpio.Read(InitGPIO.Endanschlag_unten) == PinValue.High)
            {
                if (stopwatch.Elapsed > timeout)
                {
                    hubmagnet.Ausstossen();
                    Console.WriteLine("Timeout! Endanschlag unten wurde nicht erreicht.");
                    HebeBisOben();
                    stepperMotor.Rückwärts(20, 4, 800);

                    hubmagnet.Rückstellen();

                    gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
                    gpio.Write(InitGPIO.Heben_IN2, PinValue.High);
                    Thread.Sleep(50); // save EMV problems with DC_moto
                    stopwatch = Stopwatch.StartNew();
                }
                Thread.Sleep(5);
            }
          
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
        }
    }
}

