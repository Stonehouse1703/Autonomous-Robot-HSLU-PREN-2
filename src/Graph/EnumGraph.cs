namespace PREN_Roboter.Graph;

public enum EnumDirection
{
    left,
    middle,
    right
}

public enum EnumEndPoint
{
    A,
    B,
    C,
    DOT,
    unknown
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