using System;
using System.Collections.Generic;
using System.Device.Gpio;
using System.Diagnostics.Metrics;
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
        private UartMessung subsonic = UartMessung.Subsonic;


        public HindernisManager()
        {
            heben = new Heben();
            hubmagnet = new Hubmagnet();
            stepperMotor = new StepperMotor();
        }

        public void Hindernis() //Zum fahren folgendes MItgeben: 1. Anzahl Schritte 2. Schrittauflösung 3. kürzeste Pausenzeit in mS z.B. 1
        {
            // gibt true zurück sobald das Programm fertig ist mit dem Hindernis erkennen.
            Console.WriteLine("Hindernisbewältigung gestartet...");
            heben.SenkenBisUnten();
            heben.HebeBisOben();

            int distance = subsonic.OneMeasure();
            while(distance == 1)
            {
                Console.WriteLine("falsche Uart Messung");
                Thread.Sleep(100);
                distance = subsonic.OneMeasure();
                
            }
            if (distance > 100 || distance == 0)
            {
                Console.WriteLine("Keine Pylone erkannt");

                stepperMotor.Vorwärts(100, 4, 500);
                // heben.HebeBisOben();

                hubmagnet.Rückstellen();
                heben.SenkenBisUnten();
                hubmagnet.Ausstossen();

                Thread.Sleep(1000);
                heben.Hindernisheben();
                //stepperMotor.TurnUntilLineDetected(true);
                stepperMotor.DrehenRechts(178, 4, 500); //Jeweils Winkel statt Schritte

                stepperMotor.Rückwärts(300, 4, 500);
                heben.SenkenBisUnten();
                hubmagnet.Rückstellen();
                Thread.Sleep(1000);


                heben.HebeBisOben();
                hubmagnet.Ausstossen();
                stepperMotor.Rückwärts(100, 4, 500);

                //stepperMotor.TurnUntilLineDetected(false);
                stepperMotor.DrehenLinks(178, 4, 500);  //Jeweils Winkel statt Schritte
                heben.SenkenBisUnten();
                heben.Hindernisheben();
                Console.WriteLine("Hindernisbewältigung abgeschlossen.");
            }
            else
            {
                Console.WriteLine("Pylone erkannt");
                //stepperMotor.TurnUntilLineDetected(true);
                stepperMotor.DrehenRechts(180, 4, 500);
            }
        }
    }
}
