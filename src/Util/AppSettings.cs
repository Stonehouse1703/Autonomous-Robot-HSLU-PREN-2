using Microsoft.Extensions.Configuration;

namespace PREN_Roboter.Util;

public class AppSettings
{
    private readonly IConfiguration _config = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("Resources/appsettings.json", optional: false, reloadOnChange: true)
        .Build();
    
    public string YoloModelPath()
    {
        return _config.GetSection("YoloModelPath").Get<string>()!;
    }
    
    public string YoloPointsModelPath()
    {
        return _config.GetSection("YoloPointsModelPath").Get<string>()!;
    }
}

