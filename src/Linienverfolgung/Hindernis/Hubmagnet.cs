using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Init_Gpio;
using System.Device.Gpio;

namespace Linienverfolgung
{
    internal class Hubmagnet
    {

        private readonly GpioController gpio = InitGPIO.gpio;

        public void Rückstellen()
        {
            Console.WriteLine("Bolzen eingezogen...");
            gpio.Write(InitGPIO.Hubmagnet_IN2, PinValue.Low);
            gpio.Write(InitGPIO.Hubmagnet_IN1, PinValue.High);
     
        }

        public void Ausstossen()
        {
            Console.WriteLine("Bolzen durch Feder ausgestossen.");
            gpio.Write(InitGPIO.Hubmagnet_IN1, PinValue.Low);
            gpio.Write(InitGPIO.Hubmagnet_IN2, PinValue.Low);
        }
    }
}
