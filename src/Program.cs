using System.Diagnostics;
using Detection_Yolo;
using PREN_Roboter.Graph;
using PREN_Roboter.Util;


namespace PREN_Roboter;

public static class Program
{
    public static async Task Main(string[] args)
    {
        /*
        var configuration = new AppSettings();
        
        Console.WriteLine($"Some path in settings {configuration.YoloModelPath()}");
        Console.WriteLine($"Always put to absolute {Path.GetFullPath(configuration.YoloModelPath())}");
        
        // Bilderkennung        
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();
        Yolo yolo = new Yolo();
        DetectionResult result = await yolo.AnalyzeLiveImage();
        Console.WriteLine($"Ergebnis der Analyse: {result}");
        stopwatch.Stop();
        Console.WriteLine($"Dauer der Analyse: {stopwatch.Elapsed.TotalSeconds} Sekunden");
        */
        
        var algo = new Algo();

        int ziel = 6;
        List<int> pfad = algo.SearchGoal(ziel);

        Console.WriteLine("Pfad zum Ziel " + ziel + ": " + string.Join(" -> ", pfad));

        var trigMatches = algo.FindProbablySameObservedPointsTrigonometric(pfad, positionTolerance: 10);

        Console.WriteLine("Vermutlich doppelt erkannte Punkte:");
        foreach (var match in trigMatches)
        {
            Console.WriteLine($"  -> Punkt {match.Item2} und Punkt {match.Item1} sehen vermutlich denselben Punkt {match.Item3}");
        }
        
    }
}