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


            if (lineTracing.Start() == true)
            {
                hindernisManager.Hindernis();
            }
            else
            {
                Console.WriteLine("Endpunkt erreicht");
            }

            if (lineTracing.Start() == true)
            {
                Console.WriteLine("Pylone erreicht erreicht");
            }
            else
            {
                Console.WriteLine("Endpunkt erreicht");
            }
        }
    }
}
