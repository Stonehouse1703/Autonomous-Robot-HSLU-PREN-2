using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using System;
using Hindernis;

namespace HindernisSystem
{
    internal static class HindernisDetector
    {
        // 1. Typ-Deklaration (Delegate)
        public delegate void Notifier(string str);
        static HindernisManager hindernisManager = new HindernisManager();

        // 2. Event
        public static event Notifier NotifyViews;

        // 3. Statischer Konstruktor
        static HindernisDetector()
        {
            NotifyViews += Update;
        }

        // 4. Methode, um das Event auszulösen
        public static void FireObstacleEvent(string message)
        {
            NotifyViews?.Invoke(message); // Event feuern
        }

        // 5. Event-Handler
        public static void Update(string sender)
        {
            Console.WriteLine("Message received: " + sender);
            hindernisManager.Hindernis();
        }
    }
}
