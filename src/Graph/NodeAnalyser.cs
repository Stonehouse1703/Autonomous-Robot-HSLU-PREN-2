using Linienverfolgung;

public class NodeAnalyser
{
    private static int ROTATION_STEP = 5;
    private static int tolerance = 20; 
    private StepperMotor steppermotor;
    private I2c i2c;
    private double lastdetectedLineDegrees = -99;
    private double madeDegrees;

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
    public NodeAnalyser(StepperMotor stepperMotor)
    {
        if (360 % ROTATION_STEP != 0)
            throw new Exception("Rotation step must divide 360 exactly");

        steppermotor = stepperMotor;
        this.i2c = I2c.Instance;
    }
    // Gibt den nächsten Winkel zurück, an dem eine Linie erkannt wurde – oder -1, wenn keine mehr.
    public int getNextLine()
    {
        while (madeDegrees <= 360)
        {
            madeDegrees += steppermotor.TurnSmallToRight();
            if (lineDetected())
            {
                // 30 Grad Kegel wo origin line ignoriert wird
                if ( 180 - 15 < this.madeDegrees && this.madeDegrees < 180 + 15)
                {
                    Console.WriteLine($"Skipped origin line {this.madeDegrees}");
                    continue;
                }
                
                // Add a step to be in middle of line.
                madeDegrees += steppermotor.TurnSmallToRight();
                lastdetectedLineDegrees = madeDegrees;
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

        var stillSameLine = (madeDegrees - 15) < lastdetectedLineDegrees
                            && lastdetectedLineDegrees < madeDegrees + 15;
        
        // only detect line if it is not the same as last detected
        return i2c.ReadBH1750() > i2c.Führgrösse && !stillSameLine;
    }
    public bool isFinished()
    {
        return madeDegrees >= 360;
    }
}