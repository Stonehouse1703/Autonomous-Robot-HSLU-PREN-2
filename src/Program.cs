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
        Console.WriteLine("Drücke eine Taste, falls du für die kalibration bereit bist.");
        button.callibration();
        I2c.Instance.calibaration(); //Führgrösse für Linienverfolgung wird definiert
        
        #region Buttons
        direction = button.Direction();
        light.LightForSecond(1);
        endPoint = button.EndPoint();
        light.LightForSecond(1);
        #endregion Buttons
        
        ManagerLineHind.start(); //Fahrzeug fährt an der Linie entlang und verschiebt Hindeerniss
        
        Algo algo = new Algo(direction, endPoint);
        await algo.init(); 
        await algo.goToNextPoint();
        Console.WriteLine(algo.ToString());
        
    }
}