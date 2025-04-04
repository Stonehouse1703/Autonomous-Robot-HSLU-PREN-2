using System;
using System.Collections.Generic;
using System.Device.Gpio;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hindernis
{
    internal class HindernisManager
    {
        private readonly Heben heben;
        private readonly Hubmagnet hubmagnet;
        private readonly StepperMotor stepperMotor;

        private readonly GpioController gpio = InitGPIO.gpio;

        public HindernisManager()
        {
            heben = new Heben();
            hubmagnet = new Hubmagnet();
            stepperMotor = new StepperMotor();
        }

        public void Hindernis()
        {
            Console.WriteLine("Hindernisbewältigung gestartet...");
            Thread.Sleep(1000);
            //heben.HebeBisOben();
            while (true)
            {
                stepperMotor.Vorwärts(100000, 1);
            }
            Thread.Sleep(1000);
            hubmagnet.Rückstellen();
            heben.SenkenBisUnten();
           hubmagnet.Ausstossen();
            Thread.Sleep(1000);

           heben.HebeBisOben();
           stepperMotor.Drehen(180,2); //Jeweisl Winkel
            Thread.Sleep(1000);
            stepperMotor.Rückwärts(200,2);
            heben.SenkenBisUnten();
            hubmagnet.Rückstellen();
            Thread.Sleep(1000);

           heben.HebeBisOben();
           hubmagnet.Ausstossen();
           stepperMotor.Rückwärts(250,2); //Parameter fertig
            Thread.Sleep(1000);
            stepperMotor.Drehen(180,2);  //Jeweils WInkel
            heben.SenkenBisUnten();
            Console.WriteLine("Hindernisbewältigung abgeschlossen.");
        }
    }
}
