using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Device.Gpio;
using Linienverfolgung;

namespace Init_Gpio
{
    public class InitGPIO
    {
        public static GpioController gpio = new GpioController();

        public  const int GPIO_4 = 4;
        public  const int Hubmagnet_IN1 = 17;
        public const int Zielhinweis = 27;
        public const int GPIO_22 = 22;
        public const int GPIO_10 = 10;
        public const int Step_L = 9;
        public const int Start = 11;
        public const int Wahl_A = 5;
        public const int Wahl_B = 6;
        public const int Wahl_C = 13;
        public const int Endanschlag_oben = 19;
        public const int Endanschlag_unten = 26;
        public const int Hubmagnet_IN2 = 18;
        public const int Heben_IN1 = 23;
        public const int Heben_IN2 = 24;
        public const int DIR_L = 25;
        public const int MS2 = 8;
        public const int MS1 = 7;
        public const int DIR_R = 16;
        public const int Step_R = 20;
        public const int Reset_stepper = 21;

        public static void Initialize()
        {
        
           
                Console.WriteLine("GPIO Pins werden initialisiert...");

                // **Alle GPIO-Pins werden hier einmalig geöffnet**
                gpio.OpenPin(Hubmagnet_IN1, PinMode.Output);
                gpio.OpenPin(Zielhinweis, PinMode.Output);
                gpio.OpenPin(Step_L, PinMode.Output);
                gpio.OpenPin(Hubmagnet_IN2, PinMode.Output);
                gpio.OpenPin(Heben_IN1, PinMode.Output);
                gpio.OpenPin(Heben_IN2, PinMode.Output);
                gpio.OpenPin(DIR_L, PinMode.Output);
                gpio.OpenPin(MS2, PinMode.Output);
                gpio.OpenPin(MS1, PinMode.Output);
                gpio.OpenPin(DIR_R, PinMode.Output);
                gpio.OpenPin(Step_R, PinMode.Output);
                gpio.OpenPin(Reset_stepper, PinMode.Output);

                gpio.OpenPin(Start, PinMode.InputPullUp);
                gpio.OpenPin(Wahl_A, PinMode.InputPullUp);
                gpio.OpenPin(Wahl_B, PinMode.InputPullUp);
                gpio.OpenPin(Wahl_C, PinMode.InputPullUp);
                gpio.OpenPin(Endanschlag_oben, PinMode.InputPullUp);
                gpio.OpenPin(Endanschlag_unten, PinMode.InputPullUp);

                // **Stepper-Reset durchführen**
                gpio.Write(Reset_stepper, PinValue.Low);
                Thread.Sleep(10); // 10ms Reset-Pulse
                gpio.Write(Reset_stepper, PinValue.High);

                Console.WriteLine("Alle GPIO Pins erfolgreich initialisiert.");
            
        }
    }

}

