using System.Drawing;
using Detection_Yolo;
namespace PREN_Roboter.Graph;

public class Algo
{
    private EnumDirection direction;
    private EnumEndPoint endPoint;
    private int currentNode;
    private int degree;
    private Yolo yolo = new Yolo();
    
    private List<Node> visitedNodes = new List<Node>();
    private List<Line> lines = new List<Line>();

    public Algo(EnumDirection direction, EnumEndPoint endPoint)
    {
        this.direction =  direction;  
        this.endPoint = endPoint;
        this.currentNode = 0;
        this.degree = 0;
    }

    public async Task start()
    {
        await pointAnalyser();
        Console.WriteLine("Bester Weg ist" + getBestLine());
        await pointAnalyser();
    }

    public int getBestLine()
    {
        Node currentNode = visitedNodes.Last();
        Dictionary<int, Line> lines = currentNode.getLines();
    
        if (lines.Count == 0)
            throw new InvalidOperationException("No lines available");

        int targetDegree = direction switch
        {
            EnumDirection.left => 45,      // Links -> 45°
            EnumDirection.middle => 0,     // Mitte -> 0°
            EnumDirection.right => 315,    // Rechts -> 315° (360-45)
            _ => throw new ArgumentException("Invalid direction")
        };

        int bestDegree = -1;
        int smallestDiff = int.MaxValue;

        foreach (var line in lines)
        {
            // Berechne die kleinste Winkeldifferenz (zyklisch 0-360)
            int diff = Math.Abs(line.Key - targetDegree);
            diff = Math.Min(diff, 360 - diff);  // Berücksichtigt z.B. 350° -> 10° Differenz

            if (diff < smallestDiff)
            {
                smallestDiff = diff;
                bestDegree = line.Key;
            }
        }
        
        return bestDegree;
    }

    /**
     * Analyse des aktuellen Punktes
     */
    public async Task pointAnalyser()
    {
        Point point = new Point();
        point.SetLineAngles(40, 180, 320, 0, null);
        
        Node currentNode = new Node();
        visitedNodes.Add(currentNode);

        while (!point.isFinished())
        {
            point.rotate();
            
            if (point.lineDetected())
            {
                int detectedDegree = point.getDegree();
                Console.WriteLine($"[Algo] Linie bei {detectedDegree}° erkannt");

                // Simulierte Distanz (ersetzen mit Yolo-Aufruf)
                float distance = 1.5f; // Beispielwert
                // EnumLine lineType = await yolo.AnalyzeLiveImage();
                // float? distance = yolo.getDistance();

                // Neuen Node erstellen, pro erkannten Linie
                Node newNode = new Node();
                
                // Linie zum aktuellen Node hinzufügen
                Line line = new Line(EnumLine.Barrier, distance);
                currentNode.addLine(detectedDegree, line);
                newNode.addLine(detectedDegree, line);
                lines.Add(line);

                // Neuen Node zur Liste hinzufügen
                visitedNodes.Add(newNode);
                Console.WriteLine($"Neuer Node erstellt: {newNode}");

                point.continueRotation();
            }

            Thread.Sleep(100); // Simulation
        }
    }
    
    public override string ToString()
    {
        string result = $"[Algo] Aktueller Punkt: {currentNode}, Richtung: {direction}, Endpunkt: {endPoint}, Grad: {degree}\n";
        result += "[Algo] Besuchte Knoten:\n";
        
        foreach (var node in visitedNodes)
        {
            result += node.ToString() + "\n";
        }
        
        return result;
    }
}