public class Point
{
    private int degree = 0;
    private int rotationStep = 5;
    private bool isPaused = false;
    private bool finished = false;
    private int totalRotation = 0;

    // 5 Winkel (können null sein)
    private int?[] lineAngles = new int?[5]; 
    private const int AngleTolerance = 3;

    public Point()
    {
        degree = 0;
        totalRotation = 0;
        finished = false;
    }

    // Setze bis zu 5 Winkel (null = keine Linie an dieser Position)
    public void SetLineAngles(int? angle1, int? angle2, int? angle3, int? angle4, int? angle5)
    {
        lineAngles[0] = angle1;
        lineAngles[1] = angle2;
        lineAngles[2] = angle3;
        lineAngles[3] = angle4;
        lineAngles[4] = angle5;
    }

    public void rotate()
    {
        if (finished || isPaused) return;

        degree = (degree + rotationStep) % 360;
        totalRotation += rotationStep;

        if (IsOnLine())
        {
            isPaused = true;
            Console.WriteLine($"Linie bei {degree}° erkannt!");
        }

        if (totalRotation >= 360) finished = true;
    }

    private bool IsOnLine()
    {
        foreach (var angle in lineAngles)
        {
            if (angle.HasValue && Math.Abs(degree - angle.Value) <= AngleTolerance)
            {
                return true;
            }
        }
        return false;
    }

    // Rest bleibt unverändert
    public void continueRotation() => isPaused = false;
    public bool isFinished() => finished;
    public int getDegree() => degree;
    public bool lineDetected() => isPaused;
}