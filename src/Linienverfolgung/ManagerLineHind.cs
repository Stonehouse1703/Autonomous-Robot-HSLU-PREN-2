using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Linienverfolgung
{
    internal class ManagerLineHind
    {
        public static void start()
        {
            HindernisManager hindernisManager = new HindernisManager();
            LineTracing lineTracing = new LineTracing();
            StepperMotor stepperMotor = new StepperMotor();


            // Fahre und wenn ein hinderniss kommt, beweltige es
            if (lineTracing.Start() == true)
            {
                hindernisManager.Hindernis();
            }

            // fahre (wenn auf knoten skippe) und wenn noch eins kommt dann muss es ein pylon sein
            if (lineTracing.Start() == true)
            {
                Console.WriteLine("2. Objekt sprich Pylone erreicht !!");
                stepperMotor.DrehenRechts(180, 4, 400);
            }
            else
            {
                Console.WriteLine("Node reached");
            }
        }
    }
}
