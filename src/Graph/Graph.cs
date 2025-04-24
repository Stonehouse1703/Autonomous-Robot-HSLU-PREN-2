namespace PREN_Roboter.Graph;

public enum enumKind
{
    line,
    barrier,
    pylon,
    barrierAndPylon,
    unknown
}

public class Graph
{
    public int Point { get; private set; }
    public int Direction { get; private set; }
    public enumKind Kind { get; private set; }
    
    public Graph(int point, int direction, enumKind kind)
    {
        Point = point;
        Direction = direction;
        Kind = kind;
    }
}