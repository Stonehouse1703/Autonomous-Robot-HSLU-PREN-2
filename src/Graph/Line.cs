using System.Runtime.CompilerServices;

namespace PREN_Roboter.Graph;


public class Line
{
    private static int nextId = 0; // Dadurch geht ID immer 1 hoch -> also 0, 1, 2, 3, ...
    private int id;
    private int[] connectionsNodes = new int[2];
    private EnumLine kind;
    
    // Wird fürs Backtracking verwendet -> falls true gesetzt wird es nie gewählt -> eig. Linie "löschen"
    private bool blockedLine = false;
    
    public Line(EnumLine enumLine, int currentNode)
    {
        this.id = nextId++;
        this.kind = enumLine;
        this.connectionsNodes[0] = currentNode;
        this.connectionsNodes[1] = -1; // -1 bedeutet, dass der andere Knoten noch nicht gesetzt ist
    }
    
    public Line(EnumLine enumLine, int startPoint, int endPoint)
    {
        this.id = nextId++;
        this.kind = enumLine;
        this.connectionsNodes[0] = startPoint;
        this.connectionsNodes[1] = endPoint;
    }

    #region getter/setter
    
        public int getId()
        {
            return id;
        }
    
        public EnumLine getKind()
        {
            return kind;
        }

        public int getStartPoint()
        {
            return connectionsNodes[0];
        }
        
        public int getEndPoint()
        {
            return connectionsNodes[1];
        }
        
        public void setStartPoint(int startPoint)
        {
            this.connectionsNodes[0] = startPoint;
        }
        
        public void setEndPoint(int endPoint)
        {
            this.connectionsNodes[1] = endPoint;
        }
        
        public void setKind(EnumLine kind)
        {
            this.kind = kind;
        }
        
        public bool getBlocked()
        {
            return blockedLine;
        }
        
        public void setBlocked(bool isVisited)
        {
            this.blockedLine = isVisited;
        }

        public Line getCopyOfLine()
        {
            Line copy = new Line(this.kind, this.connectionsNodes[0], this.connectionsNodes[1]);
            copy.setBlocked(this.blockedLine);
            return copy;
        }

    #endregion
    

    public override string ToString()
    {
        return "Line: " + id + " with kind: " + kind + " start at: " + connectionsNodes[0] + " and end at: " + connectionsNodes[1];
    }
}