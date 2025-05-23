using System.Device.Gpio;
using System.Diagnostics;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using Detection_Yolo;
using Init_Gpio;
using Linienverfolgung;
using PREN_Roboter.Graph;
using PREN_Roboter.Util;


namespace PREN_Roboter;

public static class Program
{
    public static async Task Main(string[] args)
    {
        
        Button button = new Button();
        Yolo yolo = new Yolo();
        Light light = new Light();
        
        EnumDirection direction;
        EnumEndPoint endPoint;
            
        EnumLine result = await yolo.AnalyzeLiveImage();
        Console.WriteLine($"Ergebnis der Analyse: {result}");
        
        InitGPIO.Initialize();
        Console.WriteLine("Drücke den Start, falls du für die kalibration bereit bist.");
        button.callibration();
        I2c.Instance.calibaration(); //Führgrösse für Linienverfolgung wird definiert
        Console.WriteLine("Kalibration abgeschlossen.");
        
        #region Buttons
        Console.WriteLine("Wähle nun die richtung aus!");
        direction = button.Direction();
        Console.WriteLine("Richtung ist: " + direction);
        light.LightForSecond(1);
        Console.WriteLine("Wähle nun den Endpunkt aus!");
        endPoint = button.EndPoint();
        light.LightForSecond(1);
        Console.WriteLine("Endpunkt ist: " + endPoint);
        Console.WriteLine("Drücke den Start, um das Fahrzeug zu starten.");
        button.callibration();
        Console.WriteLine("Leeeeets gooo!");
        #endregion Buttons
        
        Console.WriteLine("Fahrzeug fährt zum ersten Punkt");
        ManagerLineHind.start(); //Fahrzeug fährt an der Linie entlang und verschiebt Hindeerniss
        
        Algo algo = new Algo(direction, endPoint);
        await algo.init(); 
        Console.WriteLine("Algo wird initialisiert");
        await algo.goToNextPoint();
        Console.WriteLine(algo.ToString());
        
    }
}