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
        InitGPIO.Initialize();
        Console.WriteLine("Drücke eine Taste, falls du für die kalibration bereit bist.");
        Console.ReadKey();  // Wartet auf eine Tasteneingabe

        I2c.Instance.calibaration(); //Führgrösse für Linienverfolgung wird definiert

        ManagerLineHind.start(); //Fahrzeug fährt an der Linie entlang und verschiebt Hindeerniss

        /*
        EnumDirection direction;
        EnumEndPoint endPoint;

        Button button = new Button();
        InitGPIO inititGPIO = new InitGPIO();
        Yolo yolo = new Yolo();
        Light light = new Light();


        #region Initialization
            inititGPIO.Initialize();

            EnumLine result = await yolo.AnalyzeLiveImage();
            Console.WriteLine($"Ergebnis der Analyse: {result}");
        # endregion Initialization

        #region Buttons
            direction = button.Direction();
            light.LightForSecond(1);
            endPoint = button.EndPoint();
            light.LightForSecond(1);
        #endregion Buttons
        */
        //ToDo: DriveToNextPoint()

        #region Algorithm


        Algo algo = new Algo(EnumDirection.left, EnumEndPoint.a);

            await algo.init();

            await algo.goToNextPoint();
            
            Console.WriteLine(algo.ToString());
        #endregion
    }
}