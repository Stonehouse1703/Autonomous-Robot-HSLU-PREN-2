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

        public void Vorwärts(int steps, int resolution, int delayMin)
        {
            int calculatetSteps = setSteps(steps, resolution);
            Console.WriteLine("Fahre vorwärts...");
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            FühreSchritteAus(calculatetSteps, delayMin);
            setSteps(0, 1);
        }

        public void Rückwärts(int steps, int resolution, int delayMin)
        {
            int calculatetSteps = setSteps(steps, resolution);
            Console.WriteLine("Fahre rückwärts...");
            gpio.Write(InitGPIO.DIR_L, PinValue.Low);
            gpio.Write(InitGPIO.DIR_R, PinValue.High);
            FühreSchritteAus(calculatetSteps, delayMin);
            setSteps(0, 1);
        }
        public void DrehenRechts(int winkel, int resolution, int top_speed)
        {
            const double spurweite_cm = 20;
            const double raddurchmesser_cm = 4.9;
            const int schritteProUmdrehung = 200;

            double radUmdrehungen = (winkel * spurweite_cm) / (360.0 * raddurchmesser_cm);
            int steps = (int)(radUmdrehungen * schritteProUmdrehung);

            steps = setSteps(steps, resolution);
            Console.WriteLine($"Drehe um {winkel}°, Schritte: {steps}");
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.High);
            FühreSchritteAus(steps, top_speed);
        }

        public void DrehenLinks(int winkel, int resolution, int top_speed)
        {
            const double spurweite_cm = 20;
            const double raddurchmesser_cm = 4.9;
            const int schritteProUmdrehung = 200;

            double radUmdrehungen = (winkel * spurweite_cm) / (360.0 * raddurchmesser_cm);
            int steps = (int)(radUmdrehungen * schritteProUmdrehung);

            steps = setSteps(steps, resolution);
            Console.WriteLine($"Drehe um {winkel}°, Schritte: {steps}");
            gpio.Write(InitGPIO.DIR_L, PinValue.Low);
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            FühreSchritteAus(steps, top_speed);
        }

        private void FühreSchritteAus(int steps, int delayMin)
        {
            int stepsBremsen = 200;
            int delayMax = 1000;
            double k = 10; // Anstiegsgeschwindigkeit
            int stepsCount = 0;


            for (; stepsCount < (steps - stepsBremsen); stepsCount++)
            {
                double delay = delayMin + (delayMax - delayMin) * Math.Exp(-k * stepsCount / stepsBremsen);

                gpio.Write(InitGPIO.Step_L, PinValue.High);
                gpio.Write(InitGPIO.Step_R, PinValue.High);
                DelayMicroseconds((int)delay);

                gpio.Write(InitGPIO.Step_L, PinValue.Low);
                gpio.Write(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds((int)delay);
            }

            for (int i = 0; stepsCount <= steps; stepsCount++)
            {
                double progress = (double)i / stepsBremsen;

                double delay = delayMin + (delayMax - delayMin) * (1 - Math.Exp(-k * progress));

                gpio.Write(InitGPIO.Step_L, PinValue.High);
                gpio.Write(InitGPIO.Step_R, PinValue.High);
                DelayMicroseconds((int)delay);

                gpio.Write(InitGPIO.Step_L, PinValue.Low);
                gpio.Write(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds((int)delay);
                i++;
            }

        }
        private int setSteps(int steps, int Auflösung)
        {
            if (Auflösung == 1)
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                return (steps);
            }
            else if (Auflösung == 2)
            {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                return (steps * 2);
            }
            else if (Auflösung == 4)
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.High);
                return (steps * 4);
            }
            else if (Auflösung == 8)
            {
                gpio.Write(InitGPIO.MS1, PinValue.High);
                gpio.Write(InitGPIO.MS2, PinValue.High);
                return (steps * 8);
            }
            else
            {
                gpio.Write(InitGPIO.MS1, PinValue.Low);
                gpio.Write(InitGPIO.MS2, PinValue.Low);
                Console.WriteLine("Error micro Step incorrect");
                return (0);
            }
        }
        static void DelayMicroseconds(int microseconds)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            long ticks = microseconds * (System.Diagnostics.Stopwatch.Frequency / 1_000_000);

            while (sw.ElapsedTicks < ticks) { }
        }

    }


}
