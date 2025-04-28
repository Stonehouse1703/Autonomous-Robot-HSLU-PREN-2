namespace PREN_Roboter.Graph;

public class Node
{
    private static int nextId = 0; // Dadurch geht ID immer 1 hoch -> also 0, 1, 2, 3, ...
    private int id;
    private int linesCount;
    private EnumEndPoint endPoint = EnumEndPoint.empty;
    
    private Dictionary<int, Line> lines = new Dictionary<int, Line>();
    private Line cameFromLine; 
    private int cameFromDegree;
    
    public Node()
    {
        this.id = nextId++;
    }

    /*
     * Fügt eine Linie zu dem Knoten hinzu
     * @param degree: Grad der Linie
     * @param enumLine: Art der Linie (EnumLine)
     * @param distance: Abstand zum nächsten Punkt
     */
    public void addLine(int degree, Line line)
    {
        lines[degree] = line; // Oder .Add(degree, line) wenn du sicher bist, dass es noch nicht existiert
        linesCount++;
    }
    
    public void setCameFromLine(Line line, int degree)
    {
        this.cameFromDegree = degree;
        this.cameFromLine = line;
    }

    #region getter/setter
        public int getId()
        {
            return id;
        }
        
        public int getLinesCount()
        {
            return linesCount;
        }
        
        public Dictionary<int, Line> getLines()
        {
            return lines;
        }
        
        public EnumEndPoint getEndPoint()
        {
            return endPoint;
        }
        
        public void setEndPoint(EnumEndPoint endPoint)
        {
            this.endPoint = endPoint;
        }
    #endregion

    public override string ToString()
    {
        string linesInfos = "";
        foreach (KeyValuePair<int, Line> kvp in lines)
        {
            // Winkel (Key) + Line-Informationen
            linesInfos += $"Bei {kvp.Key}°: {kvp.Value}\n"; 
        }

        // Korrektur der Position (x,y) + Formatierung
        return $"ID: {id} with lines: \n{linesInfos}"; 
    }

    public int getNeighborNodeIDByLineKey(int degree)
    {
        if (lines.TryGetValue(degree, out Line line))
        {
            return line.getEndPoint();
        }
        return -1; // Falls keine Linie mit dem Schlüssel existiert
    }
}