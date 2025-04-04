using PREN_Roboter.Modules;
using PREN_Roboter.Util;
//tEST
//Test2
namespace PREN_Roboter;

public static class Program
{
    public static void Main(string[] args)
    {
        var configuration = new AppSettings();
        
        Console.WriteLine($"Roboter is looking at {CompassModule.GetDegree()} degrees from north.");
        Console.WriteLine($"Some path in settings {configuration.YoloModelPath()}");
        Console.WriteLine($"Always put to absolute {Path.GetFullPath(configuration.YoloModelPath())}");
        
        var cameraModule = new CameraModule();
        cameraModule.Run();
    }
}