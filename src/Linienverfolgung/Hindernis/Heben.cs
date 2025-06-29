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


        private readonly GpioController gpio = InitGPIO.gpio;

        public void HebeBisOben()
        {
            Console.WriteLine("Heben bis Endanschlag oben...");
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
            gpio.Write(InitGPIO.Heben_IN1, PinValue.High);
            Thread.Sleep(50); // save EMV problems with DC_motor

            while (gpio.Read(InitGPIO.Endanschlag_oben) == PinValue.High ) //Evtl. Fehler abfangen
            {
                // warte bis Endschalter oben erreicht oder 5s Timeout
                Thread.Sleep(5);
            }
                Console.WriteLine("oben");
            gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
        }
        public void Hindernisheben()
        {
            Console.WriteLine("Heben kurz oben...");
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
            gpio.Write(InitGPIO.Heben_IN1, PinValue.High);
            Thread.Sleep(400); 

            Console.WriteLine("oben");
            gpio.Write(InitGPIO.Heben_IN1, PinValue.Low);
        }
        public void SenkenBisUnten()
        {
            StepperMotor stepperMotor = new StepperMotor();
            Hubmagnet hubmagnet = new Hubmagnet();

            Console.WriteLine("Senken bis Endanschlag unten...");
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
                    Console.WriteLine("Senken bis Endanschlag unten...");
                    Thread.Sleep(50); // save EMV problems with DC_moto
                    stopwatch = Stopwatch.StartNew();
                }
                Thread.Sleep(5);
            }
          
            Console.WriteLine("unten");
            gpio.Write(InitGPIO.Heben_IN2, PinValue.Low);
        }
    }
}

