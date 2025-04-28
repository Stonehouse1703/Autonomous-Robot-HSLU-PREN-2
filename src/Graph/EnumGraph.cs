namespace PREN_Roboter.Graph;

public enum EnumDirection
{
    left,
    middle,
    right
}

public enum EnumEndPoint
{
    a,
    b,
    c,
    empty
}

public enum EnumLine
{
    Init,
    Node,
    EmptyLine,
    Barrier,
    Pylon,
    BarrierAndPylon,
    Unknown,
}