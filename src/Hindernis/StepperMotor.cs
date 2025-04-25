using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Device.Gpio;

using Init_Gpio;

namespace Linienverfolgung
{
    internal class StepperMotor
    {

        private readonly GpioController gpio = InitGPIO.gpio;

      

        public void Vorwärts(int steps, int resolution)
        {
            steps = setSteps(steps, resolution);
            Console.WriteLine("Fahre vorwärts...");
            gpio.Write(InitGPIO.DIR_L, PinValue.Low);
            gpio.Write(InitGPIO.DIR_R, PinValue.High);
            FühreSchritteAus(steps);
            setSteps(0, 1);
        }

        public void Rückwärts(int steps,int resolution)
        {
            steps = setSteps(steps, resolution);
            Console.WriteLine("Fahre rückwärts...");
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            FühreSchritteAus(steps);
            setSteps(0, 1);
        }

        public void Drehen(int winkel,int resolution)
        {

            int steps = (int)(((double)winkel / 360) * ((20.9 * 200) / 5));

            steps = setSteps(steps, resolution);
            Console.WriteLine($"Drehe um ");
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.High);
            FühreSchritteAus(steps);
            setSteps(0, 1);
        }

        


        private void FühreSchritteAus(int steps)
        {
            
           while(true) //for (int i = 0; i < steps; i++)
            {
                gpio.Write(InitGPIO.Step_L, PinValue.High);
                gpio.Write(InitGPIO.Step_R, PinValue.High);
                Thread.SpinWait(21000);
                gpio.Write(InitGPIO.Step_L, PinValue.Low);
                gpio.Write(InitGPIO.Step_R, PinValue.Low);
                Thread.SpinWait(21000);
            }
        }

        private int setSteps(int steps, int Auflösung)
        {
            if (Auflösung == 1) {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                return (steps);
            }
            else if (Auflösung == 2) {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                return (steps * 2);
            }
            else if (Auflösung == 4) {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.High);
                return (steps * 4);
            }
            else if (Auflösung == 8) {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.High);
                return (steps * 8);
            }
            else {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                Console.WriteLine("Error micro Step incorrect");
                return (0); }
        }

    }


}
