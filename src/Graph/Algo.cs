using System.Drawing;
using Detection_Yolo;
namespace PREN_Roboter.Graph;

public class Algo
{
    private EnumDirection direction;
    private EnumEndPoint endPoint;
    private Node currentNode;
    private int degree;
    private Yolo yolo = new Yolo();
    
    private List<Node> allNodes = new List<Node>();
    private List<Node> visitedNodes = new List<Node>();
    private List<Line> allLines = new List<Line>();

    public Algo(EnumDirection direction, EnumEndPoint endPoint)
    {
        this.direction = direction;
        this.endPoint = endPoint;
        this.degree = 0;
    }

    public void init()
    {
        this.currentNode = new Node();
        Line initialLine = new Line(EnumLine.Init, currentNode.getId());
        initialLine.setStartPoint(-1);
        initialLine.setEndPoint(-1);
        currentNode.addLine(180, initialLine);
        this.allLines.Add(initialLine);
    }

    public EnumEndPoint getEndPoint()
    {
        return this.endPoint;
    }
    
    public void setDirection(EnumDirection direction)
    {
        this.direction = direction;
    }
    
    public void setEndPoint(EnumEndPoint endPoint)
    {
        this.endPoint = endPoint;
    }
    
    public void setCurrentNode(int id)
    {
        this.currentNode = allNodes.FirstOrDefault(node => node.getId() == id);
    }
    
    public Node getCurrentNode()
    {
        return this.currentNode;
    }

    public void addNode(Node node)
    {
        this.allNodes.Add(node);
    }
    
    public void moveToNextPoint()
    {
        int nextNodeID = currentNode.getNeighborNodeIDByLineKey(getBestLine());
        this.currentNode = getNodeById(nextNodeID);
    }

    public int getBestLine()
    {
        Dictionary<int, Line> lines = currentNode.getLines();
    
        if (lines.Count == 0)
            throw new InvalidOperationException("No allLines available");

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
                Line line = new Line(EnumLine.Barrier, currentNode.getId());
                currentNode.addLine(detectedDegree, line);
                newNode.addLine(detectedDegree, line);
                allLines.Add(line);

                // Neuen Node zur Liste hinzufügen
                visitedNodes.Add(newNode);
                Console.WriteLine($"Neuer Node erstellt: {newNode}");

                point.continueRotation();
            }

            Thread.Sleep(100); // Simulation
        }
    }
    
    public Node getNodeById(int id)
    {
        return allNodes.FirstOrDefault(node => node.getId() == id);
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