using Linienverfolgung;

public class NodeAnalyser
{
    private static int ROTATION_STEP = 5;
    private static int tolerance = 20; 
    private int startDegree;
    private int currentDegree;
    private int stepsTaken;
    private int totalSteps;
    private StepperMotor steppermotor = new StepperMotor();
    private I2c i2c;
    private int lastdetectedLineDegrees = -99;
    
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
        while (stepsTaken <= totalSteps)
        {
            TurnIncrement(1);
            if (lineDetected())
            {
                if ((totalSteps / 2) - 3 < stepsTaken && stepsTaken < (totalSteps / 2 ) + 3)
                {
                    Console.WriteLine($"Skipped origin line {stepsTaken} near {totalSteps / 2}");
                    continue;
                }
                
                // Add a step to be in middle of line.
                TurnIncrement(1);
                var detectedLine = currentDegree % 360;
                lastdetectedLineDegrees = detectedLine;
                Console.WriteLine($"NodeAnalyzer: Line detected at {detectedLine}");
                return detectedLine;
            }
        }
        return -1;
    }
    private void TurnIncrement(int times)
    {
        steppermotor.DrehenRechts(ROTATION_STEP * times,4,400);
        currentDegree = (currentDegree + ROTATION_STEP * times) % 360;
        stepsTaken += times;
    }
    
    private bool lineDetected()
    {
        i2c.ChooseChannel((byte)BH1750Pos.Front);
        //i2c.WriteBh1750(0x1, 1); // Power ON ist glaubs nicht nötig
        i2c.WriteBh1750(0x23, 20);

        var stillSameLine = (currentDegree - 20) < lastdetectedLineDegrees
                            && lastdetectedLineDegrees < currentDegree + 20;
        
        // only detect line if it is not the same as last detected
        return i2c.ReadBH1750() > i2c.Führgrösse && !stillSameLine;
    }
    public bool isFinished()
    {
        return stepsTaken >= totalSteps;
    }
}