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

    public void init(int? lineDegree1, int? lineDegree2, int? lineDegree3, int? lineDegree4, int? lineDegree5)
    {
        this.currentNode = new Node();
        Line initialLine = new Line(EnumLine.Init, currentNode.getId());
        initialLine.setStartPoint(-1);
        initialLine.setEndPoint(-1);
        currentNode.addLine(180, initialLine);
        this.allLines.Add(initialLine);

        pointAnalyser(lineDegree1, lineDegree2, lineDegree3, lineDegree4, lineDegree5);
        
    }

    public void goToNextPoint(int? lineDegree1, int? lineDegree2, int? lineDegree3, int? lineDegree4, int? lineDegree5)
    {
        Node nextNode = new Node();
        Line selectetLine = this.currentNode.getLineByKey(getBestLine());
        selectetLine.setEndPoint(nextNode.getId());
        
        int angle = (getBestLine() + 180) % 360;
        nextNode.addLine(angle, selectetLine);
        this.currentNode = nextNode;
        pointAnalyser(lineDegree1, lineDegree2, lineDegree3, lineDegree4, lineDegree5);
    }

    private int getBestLine()
    {
        try
        {
            Dictionary<int, Line> lines = currentNode.getAllLegalLines();
            
            if (lines.Count == 0)
                throw new InvalidOperationException("No lines available");

            // 1. Wenn nur eine Linie vorhanden ist, diese nehmen (Backtracking-Fall)
            if (lines.Count == 1)
            {
                var singleLine = lines.First();
                Console.WriteLine($"[Backtrack] Nur eine Linie verfügbar: {singleLine.Key}°");
                return singleLine.Key;
            }

            // Zielwinkel basierend auf Richtung
            int targetDegree = direction switch
            {
                EnumDirection.left => 45,
                EnumDirection.middle => 0,
                EnumDirection.right => 315,
                _ => throw new ArgumentException("Invalid direction")
            };

            int bestDegree = -1;
            int smallestDiff = int.MaxValue;
            bool hasPerfectLine = false;

            // Toleranzbereich von ±15 Grad
            const int tolerance = 15;

            // 2. Suche nach perfekter Linie (Richtung ±15° UND EmptyLine)
            foreach (var line in lines)
            {
                int diff = Math.Abs(line.Key - targetDegree);
                diff = Math.Min(diff, 360 - diff);

                if (diff <= tolerance && line.Value.getKind() == EnumLine.EmptyLine)
                {
                    if (diff < smallestDiff)
                    {
                        smallestDiff = diff;
                        bestDegree = line.Key;
                        hasPerfectLine = true;
                    }
                }
            }

            // 3. Wenn keine perfekte EmptyLine gefunden, nimm die bevorzugte Richtung
            if (!hasPerfectLine)
            {
                smallestDiff = int.MaxValue;
                foreach (var line in lines)
                {
                    int diff = Math.Abs(line.Key - targetDegree);
                    diff = Math.Min(diff, 360 - diff);

                    if (diff < smallestDiff)
                    {
                        smallestDiff = diff;
                        bestDegree = line.Key;
                    }
                }
            }
            
            return bestDegree;
        } 
        catch (InvalidOperationException e)
        {
            Console.WriteLine($"[Algo] Fehler: {e.Message}");
        
            // Backtracking-Logik
            if (visitedNodes.Count > 1)
            {
                Node previousNode = visitedNodes[visitedNodes.Count - 2];
            
                // Finde die Linie zurück zum vorherigen Node
                foreach (var lineEntry in currentNode.getAllLines())
                {
                    if (lineEntry.Value.getEndPoint() == previousNode.getId())
                    {
                        Console.WriteLine($"[Backtrack] Gehe zurück zu Node {previousNode.getId()} via {lineEntry.Key}°");
                        return lineEntry.Key; // Rückgabe des Winkels
                    }
                }
            }
        
            return -1; 
        }
    }
    
    private async Task pointAnalyser(int? lineDegree1, int? lineDegree2, int? lineDegree3, int? lineDegree4, int? lineDegree5)
    {
        Point point = new Point();
        point.SetLineAngles(lineDegree1, lineDegree2, lineDegree3, lineDegree4, lineDegree5);
        
        while (!point.isFinished())
        {
            point.rotate();

            if (point.lineDetected())
            {
                int detectedDegree = point.getDegree();
                if (!currentNode.getAllDegrees().Contains(detectedDegree)) {
                    
                    Console.WriteLine($"[Algo] Linie bei {detectedDegree}° erkannt");

                    // Simulierte Distanz (ersetzen mit Yolo-Aufruf)
                    // EnumLine lineType = await yolo.AnalyzeLiveImage();
                    // float? distance = yolo.getDistance();

                    // Linie zum aktuellen Node hinzufügen
                    Line line = new Line(EnumLine.EmptyLine, currentNode.getId());
                    currentNode.addLine(detectedDegree, line);
                    allLines.Add(line);
                }
                point.continueRotation();
            }
            Thread.Sleep(100); // Simulation
        }
        visitedNodes.Add(currentNode);
        allNodes.Add(currentNode);
    }

    #region Getter / Setter 
        private Node getNodeById(int id)
        {
            return allNodes.FirstOrDefault(node => node.getId() == id);
        }
        
        
    
    #endregion
    
    #region UsedForTests
    
        public void addNode(Node node)
        {
            this.allNodes.Add(node);
        }
    
        public void moveToNextPoint()
        {
            int nextNodeID = currentNode.getNeighborNodeIDByLineKey(getBestLine());
            if (nextNodeID == -1)
                throw new InvalidOperationException("No valid next node found");
            this.currentNode = getNodeById(nextNodeID);
        }
        
        public void setDirection(EnumDirection direction)
        {
            this.direction = direction;
        }
    
        public void setCurrentNode(int id)
        {
            this.currentNode = allNodes.FirstOrDefault(node => node.getId() == id);
        }
    
        public Node getCurrentNode()
        {
            return this.currentNode;
        }
        
        public List<Node> getNodes()
        {
            return this.allNodes; 
        }

    #endregion
    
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