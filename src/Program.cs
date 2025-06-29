using Detection_Yolo;
using Init_Gpio;
using Linienverfolgung;
using PREN_Roboter.Graph;
using PREN_Roboter.Util;
using PWM_Kamera;


namespace PREN_Roboter;

public static class Program
{
    public static async Task Main(string[] args)
    {
        
        Button button = new Button();
        Yolo yolo = new Yolo();
        Heben heben = new Heben();
        
        EnumDirection direction;
        EnumEndPoint endPoint;
        
        
        EnumLine result = (EnumLine)await yolo.AnalyzeSituation(false);
        Console.WriteLine($"Ergebnis der Analyse: {result}");
        
        InitGPIO.Initialize();
        
        heben.HebeBisOben();
        heben.SenkenBisUnten();
        heben.Hindernisheben(); 
        PwmHelper.SetServoAngle(5);

        
        Light.LightOff();
        Console.WriteLine("Drücke den Start, falls du für die kalibration bereit bist.");
        button.callibration();
        I2c.Instance.calibaration(); //Führgrösse für Linienverfolgung wird definiert
        Console.WriteLine("Kalibration abgeschlossen.");
        Light.LightForSecond(1);
        
        #region Buttons
        Console.WriteLine("Wähle nun die richtung aus!");
        direction = button.Direction();
        Console.WriteLine("Richtung ist: " + direction);
        Light.LightForSecond(1);
        
        Console.WriteLine("Wähle nun den Endpunkt aus!");
        endPoint = button.EndPoint();
        Console.WriteLine("Endpunkt ist: " + endPoint);
        Console.WriteLine("Drücke den Start, um das Fahrzeug zu starten.");
        Light.LightForSecond(1);
        
        button.callibration();
        Thread.Sleep(500);
        Console.WriteLine("Leeeeets gooo!");
        #endregion Buttons
        
        Console.WriteLine("Fahrzeug fährt zum ersten Punkt");
        ManagerLineHind.start(); //Fahrzeug fährt an der Linie entlang und verschiebt Hindeerniss
        
        Algo algo = new Algo(direction, endPoint);
        Console.WriteLine("Algo wird initialisiert");
        await algo.init(); 
        await algo.goToNextPoint();
        Console.WriteLine(algo.ToString());
    }
}