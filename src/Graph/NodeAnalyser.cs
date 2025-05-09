using Linienverfolgung;

public class NodeAnalyser
{
    private enum BH1750Pos
    {
        Front = 0b_0000_0001, RightUp = 0b_0000_0010, RightDown = 0b_0000_0100,
        ControlRight = 0b_0000_1000, Center = 0b_0001_0000, ControlLeft = 0b_0010_0000,
        LeftDown = 0b_0100_0000, LeftUp = 0b_1000_0000, all = 0b_1111_1111
    }
    private enum Bh1750Array
    {
        Front, RightUp, RightDown, ControlRight, Center, ControlLeft, LeftDown, LeftUp
    }
    
    private static int ROTATION_STEP = 5;
    private static int tolerance = 10; 
    private int startDegree;
    private int currentDegree;
    private int stepsTaken;
    private int totalSteps;
    private StepperMotor steppermotor = new StepperMotor();
    private I2c i2c;

    public NodeAnalyser(int startDegree)
    {
        if (360 % ROTATION_STEP != 0)
            throw new Exception("Rotation step must divide 360 exactly");

        this.startDegree = startDegree;
        this.currentDegree = startDegree;
        this.stepsTaken = 0;
        this.totalSteps = 360 / ROTATION_STEP;
        this.i2c = I2c.Instance;
    }

    // Gibt den nächsten Winkel zurück, an dem eine Linie erkannt wurde – oder -1, wenn keine mehr.
    public int getNextLine()
    {
        while (stepsTaken < totalSteps)
        {
            if (lineDetected() && !IsWithinTolerance(currentDegree, startDegree))
            {
                int detectedAt = currentDegree;
                for (int i = 0; i <=3; i++)
                {
                    step();
                }     
                return detectedAt;
            }
            step();
        }

        // 360° erreicht, keine weitere Linie
        return -1;
    }

    private void step()
    {
        
        steppermotor.DrehenRechts(ROTATION_STEP,4,400);
        currentDegree = (currentDegree + ROTATION_STEP) % 360;
        stepsTaken++;
    }
    private bool lineDetected()
    {
        i2c.ChooseChannel((byte)BH1750Pos.Front);
        //i2c.WriteBh1750(0x1, 1); // Power ON ist glaubs nicht nötig
        i2c.WriteBh1750(0x23, 20);
        if (i2c.ReadBH1750() > i2c.Führgrösse)
        {
            return true;
        }else { return false; }
    }

    // TODO: @Raffi da müsst mer eig. nur no Sensore hinzuefüege, wo Linie detektieret und falls ja, müns eifach true retour gäh
    //private bool lineDetected()
    //{
    //    if (currentDegree == 45) return true;
    //    if (currentDegree == 315) return true;
    //    if (currentDegree == 225) return true;
    //    if (currentDegree == 0) return true;
    //    return false;
    //}
    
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