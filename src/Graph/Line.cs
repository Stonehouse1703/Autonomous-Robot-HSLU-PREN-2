namespace PREN_Roboter.Graph;


public class Line
{
    private static int nextId = 0; // Dadurch geht ID immer 1 hoch -> also 0, 1, 2, 3, ...
    private int id;
    private int degree;
    private EnumLine kind;
    private float? distance;
    
    public Line(EnumLine enumLine, float? distance)
    {
        this.id = nextId++;
        this.kind = enumLine;
        this.distance = distance;
    }

    #region getter/
    
        public int getId()
        {
            return id;
        }
    
        public EnumLine getKind()
        {
            return kind;
        }
        
        public float? getDistance()
        {
            return distance;
        }

    #endregion
    

    public override string ToString()
    {
        return "Line: " + id + " at " + degree + "° with kind: " + kind + " and distance " + distance;
    }
}