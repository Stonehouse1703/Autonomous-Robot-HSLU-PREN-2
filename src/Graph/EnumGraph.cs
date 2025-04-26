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
    c
}

public enum enumKind
{
    line,
    barrier,
    pylon,
    barrierAndPylon,
    unknown
}

public enum DetectionResult
{
    EmptyLine,
    Barrier,
    Pylon,
    BarrierAndPylon,
    Unknown,
}