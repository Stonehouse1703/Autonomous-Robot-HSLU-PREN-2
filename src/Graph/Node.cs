namespace PREN_Roboter.Graph;

public class Node
{
    private static int nextId = 0; // Dadurch geht ID immer 1 hoch -> also 0, 1, 2, 3, ...
    private int id;
    private int linesCount;
    private EnumEndPoint endPoint = EnumEndPoint.empty;
    
    private Dictionary<int, Line> lines = new Dictionary<int, Line>();

    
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
        lines[degree] = line; 
        linesCount++;
    }
    
    public int[] getAllDegrees()
    {
        int[] degrees = new int[linesCount];
        int i = 0;
        foreach (KeyValuePair<int, Line> kvp in lines)
        {
            degrees[i] = kvp.Key;
            i++;
        }
        return degrees;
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
        
        public Dictionary<int, Line> getAllLines()
        {
            return lines;
        }
        
        /**
         * Hier werden nur Linien zurückgegeben, die keine Pylone enhalten
         */
        public Dictionary<int, Line> getAllLegalLines()
        {
            Dictionary<int, Line> legalLines = new Dictionary<int, Line>();
            foreach (KeyValuePair<int, Line> kvp in lines)
            {
                if (kvp.Value.getKind() != EnumLine.Pylon &&
                    kvp.Value.getKind() != EnumLine.BarrierAndPylon &&
                    kvp.Value.getKind() != EnumLine.Init &&
                    kvp.Value.getVisited() == false) // Entferne das Semikolon hier
                {
                    legalLines.Add(kvp.Key, kvp.Value);
                }
            }
            return legalLines;
        }
        
        public EnumEndPoint getEndPoint()
        {
            return endPoint;
        }
        
        public void setEndPoint(EnumEndPoint endPoint)
        {
            this.endPoint = endPoint;
        }
        
        public Line getLineTo(int nodeId)
        {
            foreach (var lineEntry in lines)
            {
                if (lineEntry.Value.getEndPoint() == nodeId)
                {
                    return lineEntry.Value;
                }
            }
            return null;
        }
        
        public Line getLineByKey(int degree)
        {
            if (lines.TryGetValue(degree, out Line line))
            {
                return line;
            }
            return null; // Falls keine Linie mit dem Schlüssel existiert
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