using Linienverfolgung;

public class NodeAnalyser
{
    private static int ROTATION_STEP = 5;
    private static int tolerance = 20; 
    private StepperMotor steppermotor;
    private I2c i2c;
    private double lastdetectedLineDegreesRight = -99;
    private double madeDegrees;
    private int steps = 4;
    double StartDegree;
    double cameFromDegree;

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
    public NodeAnalyser(StepperMotor stepperMotor, double StartDegree)
    {
        if (360 % ROTATION_STEP != 0)
            throw new Exception("Rotation step must divide 360 exactly");

        steppermotor = stepperMotor;
        this.i2c = I2c.Instance;
        this.cameFromDegree = ((stepperMotor.GlobalDegrees - 180 + 360) % 360);
        this.StartDegree = StartDegree;
        steppermotor.TurnToDegree(StartDegree);
    }
    
    // Gibt den nächsten Winkel zurück, an dem eine Linie erkannt wurde – oder -1, wenn keine mehr.
    public int getNextLine()
    {
        while (madeDegrees <= 360)
        {
            madeDegrees += steppermotor.TurnSmall(30, true);
            if (lineDetected() && !stillSameLine())
            {
                // 30 Grad Kegel wo origin line ignoriert wird
                if ( cameFromDegree - 15 < steppermotor.GlobalDegrees && steppermotor.GlobalDegrees < cameFromDegree + 15)
                {
                    Console.WriteLine("Das ist die Linien von hinten, diese wird übersprungen!!!!");
                    //Skipped origin line
                    continue;
                }

                while (lineDetected())
                {
                    madeDegrees += steppermotor.TurnSmall(steps, true);
                }
                lastdetectedLineDegreesRight = madeDegrees;
                
                var count = 0;
                madeDegrees -= steppermotor.TurnSmall(steps, false);
                count++;
                while (lineDetected())
                {
                    madeDegrees -= steppermotor.TurnSmall(steps, false);
                    count++;
                }

                madeDegrees += steppermotor.TurnSmall(steps * (count / 2), true);
                
                // Add a step to be in middle of line.
                madeDegrees += steppermotor.TurnSmall();
                Console.WriteLine($"NodeAnalyzer: Line detected at {steppermotor.GlobalDegrees}");
                return (int)steppermotor.GlobalDegrees;
            }
        }
        return -1;
    }
    
    private bool lineDetected()
    {
        i2c.ChooseChannel((byte)BH1750Pos.Front);
        //i2c.WriteBh1750(0x1, 1); // Power ON ist glaubs nicht nötig
        i2c.WriteBh1750(0x23, 20);

        // only detect line if it is not the same as last detected
        return i2c.ReadBH1750() > i2c.Führgrösse;
    }

    public bool stillSameLine()
    {
        return (madeDegrees - 15) < lastdetectedLineDegreesRight
                            && lastdetectedLineDegreesRight < madeDegrees + 15;
    }
    
    public bool isFinished()
    {
        return madeDegrees >= 360;
    }
}