namespace PREN_Roboter.Graph;


public class Graph
{
    public int Point { get; private set; }
    public int Direction { get; private set; }
    public Task<DetectionResult> Kind { get; private set; }
    
    public Graph(int point, int direction, Task<DetectionResult> kind)
    {
        Point = point;
        Direction = direction;
        Kind = kind;
    }
}