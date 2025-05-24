using System.Device.Gpio;

namespace Init_Gpio;

public static class Light
{
    public static void LightForSecond(int seconds)
    {
        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.High);

        Thread.Sleep(seconds * 1000); 

        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.Low);
        
    }

    public static void LightOn()
    {
        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.High);
    }
    
    public static void LightOff()
    {
        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.Low);
    }

}