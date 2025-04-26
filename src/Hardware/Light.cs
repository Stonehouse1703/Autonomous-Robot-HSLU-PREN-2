using System.Device.Gpio;

namespace Init_Gpio;

public class Light
{
    public void LightForSecond(int seconds)
    {
        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.High);

        Thread.Sleep(seconds * 1000); 

        InitGPIO.gpio.Write(InitGPIO.Zielhinweis, PinValue.Low);
        
    }

}