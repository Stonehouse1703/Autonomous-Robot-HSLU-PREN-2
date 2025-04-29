using System.Device.Gpio;
using System.Diagnostics;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using Detection_Yolo;
using Init_Gpio;
using PREN_Roboter.Graph;
using PREN_Roboter.Util;


namespace PREN_Roboter;

public static class Program
{
    public static async Task Main(string[] args)
    {
        EnumDirection direction;
        EnumEndPoint endPoint;
        
        Button button = new Button();
        InitGPIO inititGPIO = new InitGPIO();
        Yolo yolo = new Yolo();
        Light light = new Light();
        
        /*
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
            algo.init(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            
            Console.WriteLine(algo.ToString());

        #endregion 

    }
    
    
}