using System.Drawing;
using Detection_Yolo;
using Init_Gpio;
using Linienverfolgung;
using PWM_Kamera;

namespace PREN_Roboter.Graph;

public class Algo
{
    private EnumDirection direction;
    private EnumEndPoint endPoint;
    private Node currentNode;
    private Yolo yolo = new Yolo();
    private List<Node> allNodes = new List<Node>();
    private List<Node> visitedNodes = new List<Node>();
    private StepperMotor stepperMotor = new StepperMotor();
    private I2c i2c;
    private double startDegree;
    private int toleranzeDegree = 20;
    
    public Algo(EnumDirection direction, EnumEndPoint endPoint)
    {
        this.direction = direction;
        this.endPoint = endPoint;
        this.i2c = I2c.Instance;
        
        if (direction == EnumDirection.middle)
        {
            this.startDegree = (0 - toleranzeDegree + 360) % 360; 
        }
        else if (direction == EnumDirection.right)
        {
            this.startDegree = (45 - toleranzeDegree + 360) % 360;
        }
        else if (direction == EnumDirection.left)
        {
            this.startDegree = (315 - toleranzeDegree + 360) % 360;
        }
    }

    public async Task init()
    {
        this.currentNode = new Node();
        Line initialLine = new Line(EnumLine.Init, currentNode.getId());
        initialLine.setStartPoint(-1);
        initialLine.setEndPoint(-1);
        currentNode.addLine(180, initialLine);
        Console.WriteLine("Startpunkt wird analysiert");
        await nodeAnalyser();
        visitedNodes.Add(currentNode);
        Console.WriteLine($"Startpunkt analysiert mit {currentNode.getAllLegalLines().Count} erkannten Linien");
    }

    #region  Linienerkennung
    private enum BH1750Pos
    {
        Front = 0b_0000_0001, RightUp = 0b_0000_0010, RightDown = 0b_0000_0100,
        ControlRight = 0b_0000_1000, Center = 0b_0001_0000, ControlLeft = 0b_0010_0000,
        LeftDown = 0b_0100_0000, LeftUp = 0b_1000_0000, all = 0b_1111_1111
    }
    
    private enum Bh1750Array
    {
        Front, RightUp, RightDown, ControlRight, Center, ControlLeft, LeftDown, LeftUp
    }
    
    private bool lineDetected()
    {
        i2c.ChooseChannel((byte)BH1750Pos.Front);
        //i2c.WriteBh1750(0x1, 1); // Power ON ist glaubs nicht nötig
        i2c.WriteBh1750(0x23, 20);
        if (i2c.ReadBH1750() > i2c.Führgrösse)
        {
            return true;
        }else { return false; }
    }
    #endregion

    public async Task goToNextPoint()
    {
        while (true)
        {
            Node nextNode = new Node();
            int selectetDegree = GetBestLine();
            Console.WriteLine($"Die beste Linie ist bei {selectetDegree} Grad");
            
            Line selectetLine = currentNode.getLineByKey(selectetDegree);
            if (selectetLine == null)
                throw new InvalidOperationException("No line found for the given degree");

            // Rotation in die gewünschte Richtung
            int angleDifference = (selectetDegree - (int)stepperMotor.GlobalDegrees + 360) % 360;
            if (angleDifference != 0)
            {
                if (angleDifference <= 180)
                {
                    //Console.WriteLine("Drehe nach rechts um " + angleDifference + "°");
                    stepperMotor.DrehenRechts(angleDifference , 4, 400);
                    while (!lineDetected())
                    {
                        stepperMotor.TurnSmall();
                    }
                    stepperMotor.TurnSmall();
                }
                else
                {
                    //Console.WriteLine("Drehe nach links um " + (360 - angleDifference) + "°");
                    stepperMotor.DrehenLinks(360 - angleDifference, 4, 400);
                    while (!lineDetected())
                    {
                        stepperMotor.TurnSmall(false);
                    }
                    stepperMotor.TurnSmall(false);
                }
            }
            Console.WriteLine("Aktueller Winkel ist: " + stepperMotor.GlobalDegrees);
            Console.WriteLine("Aktuelle Linie ist: " + selectetDegree);
            
            Console.WriteLine("Färt biz vorwärts (weil sonst direkt wieder ein Punkt erkannt wird)");
            stepperMotor.Vorwärts(120, 4, 400);
            
            Console.WriteLine($"Fahre Linie mit {stepperMotor.GlobalDegrees} grad entlang\n");
            ManagerLineHind.start();
            
            selectetLine.setEndPoint(nextNode.getId());

            if (nextNode.getId() > 1) // Erste 2 Knoten sind eh nicht endknoten -> skip camera check
            {
                stepperMotor.Rückwärts(290, 4, 400);
                PwmHelper.SetServoAngle(30);
                Thread.Sleep(10);
                PwmHelper.SetServoAngle(70);
                EnumEndPoint detectedEndPoint = (EnumEndPoint)await yolo.AnalyzeSituation(true);
                Console.WriteLine($"Detected Nodetype {detectedEndPoint.ToString()}");
                stepperMotor.Vorwärts(290, 4, 400);
                PwmHelper.SetServoAngle(30);
                Thread.Sleep(10);
                PwmHelper.SetServoAngle(5);
                
                this.currentNode.setEndPoint(detectedEndPoint);
                if(this.endPoint == detectedEndPoint)
                {
                    Console.WriteLine("Ziel erreicht");
                    Light.LightOn();
                    return;
                }
            }

            Line lineForBack = selectetLine.getCopyOfLine();
            lineForBack.setStartPoint(nextNode.getId());
            lineForBack.setEndPoint(currentNode.getId());
            this.currentNode = nextNode;
            this.currentNode.addLine((selectetDegree + 180) % 360, lineForBack);
            await nodeAnalyser().ConfigureAwait(false);
            visitedNodes.Add(currentNode);
        }
    }

    private int GetBestLine()
    {
        if (currentNode == null)
            throw new InvalidOperationException("Current node is not initialized.");

        Dictionary<int, Line> lines = currentNode.getAllLegalLines();

        if (lines.Count == 0)
            throw new InvalidOperationException("No lines available");

        if (lines.Count == 1)
        {
            var onlyLine = lines.First();

            Node nextNode = getNodeById(onlyLine.Value.getEndPoint());

            if (nextNode != null)
            {
                Line linetoDeadEnd = nextNode.getLineByKey((onlyLine.Key + 180) % 360);
                if (linetoDeadEnd != null)
                {
                    linetoDeadEnd.setBlocked(true);
                }
            }

            return onlyLine.Key;
        }

        // Zielrichtung anhand EnumDirection
        double targetDegree = direction switch
        {
            EnumDirection.right => 45,
            EnumDirection.middle => 0,
            EnumDirection.left => 315,
            _ => throw new ArgumentException("Invalid direction")
        };

        const int tolerance = 30;
        int bestDegree = -1;
        double smallestDiff = double.MaxValue;
        int comingFrom = (int)(stepperMotor.GlobalDegrees + 180) % 360;

        // Suche nach Linie ausser der Rücklinie in die bevorzugte Richtung
        foreach (var line in lines)
        {
            var diffToTarget = Math.Abs(line.Key - targetDegree);
            diffToTarget = Math.Min(diffToTarget, 360 - diffToTarget);

            var diffToComingFrom = Math.Abs(line.Key - comingFrom);
            diffToComingFrom = Math.Min(diffToComingFrom, 360 - diffToComingFrom);

            // Rückrichtung überspringen vorerst
            if (diffToComingFrom <= tolerance)
            {
                Console.WriteLine($"skip weil rücklinie: diff 180 {diffToComingFrom}");
                continue;
            }

            if (diffToTarget < smallestDiff)
            {
                Console.WriteLine($"new best dif tar {diffToTarget}, diff commingfrom {diffToComingFrom}");
                smallestDiff = diffToTarget;
                bestDegree = line.Key;
            }
        }

        // Sollte Sackgasse sein, fahre zurück.
        if (bestDegree < 0)
        {
            Console.WriteLine("[Algo] Sackgasse, fahre zurück!");
            bestDegree = comingFrom;
        }

        if (bestDegree == -1)
            throw new InvalidOperationException("No suitable direction found");

        return bestDegree;
    }


    private async Task nodeAnalyser()
    {
        NodeAnalyser nodeAnalyser = new NodeAnalyser(stepperMotor, startDegree);

        Console.WriteLine($"\n--------------Node----------------");
        Console.WriteLine($"AnalyzeNode looking at degree {stepperMotor.GlobalDegrees}:\n");
        while (!nodeAnalyser.isFinished())
        {
            int detectedAngle = nodeAnalyser.getNextLine();
            if (detectedAngle != -1)
            {
                EnumLine detectedLineState = (EnumLine)await yolo.AnalyzeSituation(false);
                Console.WriteLine($"Resultat: {detectedLineState}-Linie erkannt bei {detectedAngle}°\n");

                if (detectedLineState == EnumLine.Pylon || detectedLineState == EnumLine.BarrierAndPylon)
                    continue;

                Line line = new Line(detectedLineState, currentNode.getId());
                currentNode.addLine(detectedAngle, line);

                // 🔍 Prüfe, ob Linie im Toleranzbereich zum Zielwinkel liegt
                double diffToStart = Math.Abs(detectedAngle - startDegree);
                diffToStart = Math.Min(diffToStart, 360 - diffToStart);

                if (diffToStart <= toleranzeDegree)
                {
                    Console.WriteLine($"Linie im Toleranzbereich ({toleranzeDegree}°) gefunden → Abbruch der Analyse");
                    return; // ⛔ sofort Methode verlassen
                }
            }

        }
        Console.WriteLine($"--------------Node Analzed-----------");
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
        int degree = GetBestLine();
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
        string result = $"[Algo] Aktueller Punkt: {currentNode}, Richtung: {direction}, Endpunkt: {endPoint}, Grad: {stepperMotor.GlobalDegrees}\n";
        result += "[Algo] Besuchte Knoten:\n";
        
        foreach (var node in visitedNodes)
        {
            result += node.ToString() + "\n";
        }
        
        return result;
    }
}
