namespace PREN_Roboter.Graph;

// ToDO: Dient aktuell einfach zur Zweckgründen ob es Funktioniert -> Theoretisch sollte dies gehen. Muss jedoch noch angepasst und getestet werden -> Mit GPT erstellt

public class Point
{
    private int degree = 0;
    private int rotationStep = 5;
    private bool isPaused = false;
    private bool finished = false;
    private int totalRotation = 0;

    private bool testLineAt90 = true;
    private bool testLineAt180 = true;
    private bool testLineAt270 = true;

    public void start()
    {
        degree = 0;
        totalRotation = 0;
        finished = false;
    }

    public void rotate()
    {
        if (finished || isPaused) return;

        rotateRobot(rotationStep);

        degree = (degree + rotationStep) % 360;
        totalRotation += rotationStep;

        if (isOnLine())
        {
            isPaused = true; // Roboter pausiert für die Analyse
        }

        if (totalRotation >= 360)
        {
            finished = true; // 360° Umdrehung abgeschlossen
        }
    }

    public bool isFinished()
    {
        return finished;
    }

    public void continueRotation()
    {
        isPaused = false;
    }

    public int getDegree()
    {
        return degree;
    }

    public bool lineDetected()
    {
        return isPaused; // Falls gestoppt, wurde eine Linie erkannt
    }

    private void rotateRobot(int degrees)
    {
        //Console.WriteLine($"[Point] Drehe um {degrees}° -> aktueller Winkel: {degree}°");
    }

    private bool isOnLine()
    {
        // Test-Linien bei 90°, 180°, 270°
        if (testLineAt90 && Math.Abs(degree - 90) <= 3) return true;
        if (testLineAt180 && Math.Abs(degree - 180) <= 3) return true;
        if (testLineAt270 && Math.Abs(degree - 270) <= 3) return true;

        return false;
    }

    // Methoden, um die Testlinien an- oder auszuschalten
    public void setTestLines(bool line90, bool line180, bool line270)
    {
        testLineAt90 = line90;
        testLineAt180 = line180;
        testLineAt270 = line270;
    }
}
