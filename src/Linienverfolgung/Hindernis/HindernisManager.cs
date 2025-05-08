using System;
using System.Collections.Generic;
using System.Device.Gpio;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Init_Gpio;

namespace Linienverfolgung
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

        public void Hindernis() //Zum fahrren folgendes MItgeben: 1. Anzahl Schritte 2. Schrittauflösung 3. kürzeste Pausenzeit in mS z.B. 1
        {
            // gibt true zurück sobald das Programm fertig ist mit dem Hindernis erkennen.
            Console.WriteLine("Hindernisbewältigung gestartet...");
            heben.SenkenBisUnten();
            heben.HebeBisOben();
            stepperMotor.Vorwärts(85, 4, 400);
            // heben.HebeBisOben();

            hubmagnet.Rückstellen();
            heben.SenkenBisUnten();
            hubmagnet.Ausstossen();
            Thread.Sleep(1000);
            heben.HebeBisOben();
            stepperMotor.Drehen(180, 4, 400); //Jeweils Winkel statt Schritte

            stepperMotor.Rückwärts(200, 4, 400);
            heben.SenkenBisUnten();
            hubmagnet.Rückstellen();


            heben.HebeBisOben();
            hubmagnet.Ausstossen();
            stepperMotor.Rückwärts(250, 4, 400);

            stepperMotor.Drehen(180, 4, 400);  //Jeweils Winkel statt Schritte
            heben.SenkenBisUnten();
            Console.WriteLine("Hindernisbewältigung abgeschlossen.");
        }
    }
}
