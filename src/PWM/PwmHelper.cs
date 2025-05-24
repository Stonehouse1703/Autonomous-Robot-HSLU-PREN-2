using System;
using System.Diagnostics;
//use  PwmHelper.SetServoAngle(12, 180); to set Servo 180 Grad
namespace PWM_Kamera
{
    internal static class PwmHelper
    {
        
        /// <summary>
        /// 5 = straight, 35 = node 
        /// </summary>
        /// <param name="angle"></param>
        public static void SetServoAngle(int angle) 
        {
            angle = Math.Clamp(angle, 5, 140);

            int gpio = 12;
            int frequency = 50; // 50 Hz für Servo
            int minPulse = 500; // 0.5 ms
            int maxPulse = 2500; // 2.5 ms

            // Umrechnen von Winkel in Pulsbreite (µs)
            int pulseWidth = minPulse + (angle * (maxPulse - minPulse) / 180);

            // In pigpio-Einheit: DutyCycle = pulseWidth * 1000000 / 20000 (Periode 20ms)
            int dutyCycle = pulseWidth * 1000000 / 20000;

            string command = $"pigs hp {gpio} {frequency} {dutyCycle}";
            RunCommand(command);
        }

        public static void StopServo(int gpio)
        {
            RunCommand($"pigs hp {gpio} 0 0");
        }

        private static void RunCommand(string cmd)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"{cmd}\"",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            process.WaitForExit();
        }
    }
}
