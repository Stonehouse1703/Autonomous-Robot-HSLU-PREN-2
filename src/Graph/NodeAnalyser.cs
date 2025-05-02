using Linienverfolgung;

public class NodeAnalyser
{
    private static int ROTATION_STEP = 5;
    private static int tolerance = 10; 
    private int startDegree;
    private int currentDegree;
    private int stepsTaken;
    private int totalSteps;
    //private StepperMotor steppermotor = new StepperMotor();

    public NodeAnalyser(int startDegree)
    {
        if (360 % ROTATION_STEP != 0)
            throw new Exception("Rotation step must divide 360 exactly");

        this.startDegree = startDegree;
        this.currentDegree = startDegree;
        this.stepsTaken = 0;
        this.totalSteps = 360 / ROTATION_STEP;
    }

    // Gibt den nächsten Winkel zurück, an dem eine Linie erkannt wurde – oder -1, wenn keine mehr.
    public int getNextLine()
    {
        while (stepsTaken < totalSteps)
        {
            if (lineDetected() && !IsWithinTolerance(currentDegree, startDegree))
            {
                int detectedAt = currentDegree;
                step(); 
                return detectedAt;
            }
            step(); 
        }

        // 360° erreicht, keine weitere Linie
        return -1;
    }

    private void step()
    {
        //steppermotor.rotate(ROTATION_STEP);
        currentDegree = (currentDegree + ROTATION_STEP) % 360;
        stepsTaken++;
    }

    // TODO: @Raffi da müsst mer eig. nur no Sensore hinzuefüege, wo Linie detektieret und falls ja, müns eifach true retour gäh
    private bool lineDetected()
    {
        if (currentDegree == 45) return true;
        if (currentDegree == 315) return true;
        if (currentDegree == 225) return true;
        if (currentDegree == 0) return true;
        return false;
    }
    
    public bool isFinished()
    {
        return stepsTaken >= totalSteps;
    }
    
    private bool IsWithinTolerance(int a, int b)
    {
        int diff = Math.Abs(a - b);
        diff = diff > 180 ? 360 - diff : diff; // Kreislogik (z.B. 5° und 355° sind 10° auseinander)
        return diff <= tolerance;
    }

}