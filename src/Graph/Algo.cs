using System.Drawing;
using Detection_Yolo;
using Linienverfolgung;
using PWM_Kamera;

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
    private StepperMotor stepperMotor = new StepperMotor();

    public Algo(EnumDirection direction, EnumEndPoint endPoint)
    {
        this.direction = direction;
        this.endPoint = endPoint;
        this.degree = 0;
    }

    public async Task init()
    {
        this.currentNode = new Node();
        Line initialLine = new Line(EnumLine.Init, currentNode.getId());
        initialLine.setStartPoint(-1);
        initialLine.setEndPoint(-1);
        currentNode.addLine(180, initialLine);
        await nodeAnalyser();
        visitedNodes.Add(currentNode);
    }

    public async Task goToNextPoint()
    {
        while (true)
        {
            Node nextNode = new Node();
            int selectetDegree = getBestLine();

            Line selectetLine = currentNode.getLineByKey(selectetDegree);
            if (selectetLine == null)
                throw new InvalidOperationException("No line found for the given degree");

            // Rotation in die gewünschte Richtung
            int angleDifference = (selectetDegree - this.degree + 360) % 360;
            if (angleDifference != 0)
            {
                if (angleDifference <= 180)
                {
                    stepperMotor.DrehenRechts(angleDifference, 4, 400);
                }
                else
                {
                    stepperMotor.DrehenLinks(360 - angleDifference, 4, 400);
                }
            }
            this.degree = selectetDegree;
            
            selectetLine.setEndPoint(nextNode.getId());

            if (nextNode.getId() > 1)
            {
                stepperMotor.Rückwärts(200, 4, 400);
                PwmHelper.SetServoAngle(12, 180);
                EnumEndPoint detectedEndPoint = await yolo.AnalyzeLiveImage();;
                this.currentNode.setEndPoint(detectedEndPoint);
                b
                if(this.endPoint == detectedEndPoint)
                {
                    Console.WriteLine("Ziel erreicht");
                    return;
                }
            }

            Line lineForBack = selectetLine.getCopyOfLine();
            lineForBack.setStartPoint(nextNode.getId());
            lineForBack.setEndPoint(currentNode.getId());
            this.currentNode = nextNode;
            this.currentNode.addLine((selectetDegree + 180) % 360, lineForBack);
            this.degree = selectetDegree;
            await nodeAnalyser();
            visitedNodes.Add(currentNode);
        }
    }

    private int getBestLine()
    {
        if (currentNode == null)
            throw new InvalidOperationException("Current node is not initialized.");
        
        Dictionary<int, Line> lines = currentNode.getAllLegalLines();
        
        if (lines.Count == 0)
            throw new InvalidOperationException("No lines available");

        if (lines.Count == 1)
        {
            int degreeLine = 0;
            foreach (var line in lines)
            {
                degreeLine = line.Key;
            }
            
            Node nextNode = getNodeById(lines.First().Value.getEndPoint());
            Console.WriteLine((degreeLine + 180) % 360);
            Line linetoDeadEnd = nextNode.getLineByKey((degreeLine + 180) % 360);
            linetoDeadEnd.setBlocked(true);
        }

        // Zielwinkel basierend auf Richtung relativ zur aktuellen Gradzahl
        int targetOffset = direction switch
        {
            EnumDirection.left => 45,
            EnumDirection.middle => 0,
            EnumDirection.right => 315,
            _ => throw new ArgumentException("Invalid direction")
        };

        int targetDegree = (this.degree + targetOffset) % 360;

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

    private async Task nodeAnalyser()
    {
        NodeAnalyser nodeAnalyser = new NodeAnalyser(this.degree);

        while (!nodeAnalyser.isFinished())
        {
            int detectedAngle = nodeAnalyser.getNextLine();

            if (detectedAngle != -1)
            {
                Line line = new Line(EnumLine.EmptyLine, currentNode.getId());
                currentNode.addLine(detectedAngle , line);
                Console.WriteLine($"Linie erkannt bei {detectedAngle}°");
            }
        }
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
        int degree = getBestLine();
        int nextNodeID = currentNode.getNeighborNodeIDByLineKey(degree);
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
