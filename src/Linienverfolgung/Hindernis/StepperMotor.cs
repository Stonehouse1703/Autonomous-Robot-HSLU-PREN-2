using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Device.Gpio;

using Init_Gpio;
using System.Drawing;

namespace Linienverfolgung
{
    public class StepperMotor
    {

        private readonly GpioController gpio = InitGPIO.gpio;
        private I2c i2c = I2c.Instance;
        const double spurweite_cm = 20.5;
        const double raddurchmesser_cm = 4.9;
        const int schritteProUmdrehung = 200;
        private double globalDegrees = 0;
        const double degreePerStep = 0.439;
        
        public double GlobalDegrees => Math.Round(globalDegrees,2);
        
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

        public double TurnToDegree(double targetDegree)
        {
            double currentDegree = globalDegrees;
            double diff = (targetDegree - currentDegree + 360) % 360;

            // Prüfe, ob nach rechts (diff <= 180) oder links drehen (360 - diff)
            bool turnRight = diff <= 180;
            double rotationAngle = turnRight ? diff : 360 - diff;

            int steps = (int)Math.Round(rotationAngle / degreePerStep);

            // Drehe mit TurnSmall
            return TurnSmall(steps, turnRight);
        }


        public double TurnSmall(bool toRight = true)
        {
            return TurnSmall(5, toRight);
        }

        public double TurnSmall(int psteps, bool toRight = true)
        {
            var resolution = 4;
            var top_speed = 400;
            

            PinValue direction;
            if (toRight)
            {
                direction = PinValue.High;
                this.globalDegrees = (globalDegrees + psteps * degreePerStep) % 360;
            }
            else
            {
                direction = PinValue.Low;
                this.globalDegrees = (globalDegrees - psteps * degreePerStep + 360) % 360;
            }
            
            var steps = setSteps(psteps, resolution);
            gpio.Write(InitGPIO.DIR_L, direction);
            gpio.Write(InitGPIO.DIR_R, direction);
            FühreSchritteAus(steps, top_speed);
            return psteps * degreePerStep;
        }
        
        public void DrehenRechts(double winkel, int resolution, int top_speed)
        {
            if (winkel <= 0 || winkel >= 360) return;

            globalDegrees = (globalDegrees + winkel + 360) % 360;
            
            double radUmdrehungen = (winkel * spurweite_cm) / (360.0 * raddurchmesser_cm);
            int steps = (int)(radUmdrehungen * schritteProUmdrehung);

            steps = setSteps(steps, resolution);
            gpio.Write(InitGPIO.DIR_L, PinValue.High);
            gpio.Write(InitGPIO.DIR_R, PinValue.High);
            FühreSchritteAus(steps, top_speed);
        }
        public void DrehenLinks(double winkel, int resolution, int top_speed)
        {
            if (winkel <= 0 || winkel >= 360) return;

            globalDegrees = (globalDegrees - winkel + 360) % 360;
            
            double radUmdrehungen = (winkel * spurweite_cm) / (360.0 * raddurchmesser_cm);
            int steps = (int)(radUmdrehungen * schritteProUmdrehung);

            steps = setSteps(steps, resolution);
            gpio.Write(InitGPIO.DIR_L, PinValue.Low);
            gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            FühreSchritteAus(steps, top_speed);
        }
        private void FühreSchritteAus(int steps, int delayMin)
        {
            int accelSteps = 500;
            int decelSteps = 500;
            int delayMax = 2000;

            for (int stepsCount = 0; stepsCount < steps; stepsCount++)
            {
                int delay;
                if (stepsCount < accelSteps) // Beschleunigung
                {
                    float factor = (float)stepsCount / accelSteps;
                    delay = (int)(delayMax - (delayMax - delayMin) * factor);
                }
                else if (stepsCount >= steps - decelSteps) // Verzögerung
                {
                    float factor = (float)(steps - stepsCount) / decelSteps;
                    delay = (int)(delayMax - (delayMax - delayMin) * factor);
                }
                else // konstante Geschwindigkeit
                {
                    delay = delayMin;
                }
                gpio.Write(InitGPIO.Step_L, PinValue.High);
                gpio.Write(InitGPIO.Step_R, PinValue.High);
                
                DelayMicroseconds(delay);

                gpio.Write(InitGPIO.Step_L, PinValue.Low);
                gpio.Write(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds(delay);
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

        public void TurnUntilLineDetected(bool direction)
        {
            /* Turn until Front sensor is detected
             *
             * Parameter:
             *  bool direction: 1 turns to right, 0 turns to left
             * */
            int sensorValue;
            int state = 0;
            /*Front Sensor start to measure*/
            i2c.ChooseChannel((byte)BH1750Pos.Front);
            i2c.WriteBh1750(0x13, 20);

            if (direction)
            {
                gpio.Write(InitGPIO.DIR_L, PinValue.High);
                gpio.Write(InitGPIO.DIR_R, PinValue.High);
            }
            else
            {
                gpio.Write(InitGPIO.DIR_L, PinValue.Low);
                gpio.Write(InitGPIO.DIR_R, PinValue.Low);
            }

            while (true)
            {
                i2c.ChooseChannel((byte)BH1750Pos.Front);
                sensorValue = i2c.ReadBH1750();
                if (sensorValue < i2c.Regelgrösse && state == 0)
                {
                    /*Sensor befindet sich neben der Linie*/
                    state = 1;
                }
                else if (sensorValue > i2c.Regelgrösse && state == 1)
                {
                    /*Sensor befindet sich wieder auf der Linie*/
                    break;
                }

                gpio.Write(InitGPIO.Step_L, PinValue.High);
                gpio.Write(InitGPIO.Step_R, PinValue.High);
                DelayMicroseconds(800);
                gpio.Write(InitGPIO.Step_L, PinValue.Low);
                gpio.Write(InitGPIO.Step_R, PinValue.Low);
                DelayMicroseconds(800);

            }

            i2c.ChooseChannel((byte)BH1750Pos.Front); // Alle Helligkeitssensoren auswählen
            i2c.WriteBh1750(0x0, 1); // Schaltet alle Sensoren in den PowerDown modus

        }

    }


}
