using System.Device.Gpio;
using PREN_Roboter.Graph;

namespace Init_Gpio;

public class Button
{
    public EnumDirection Direction()
    {
        while (true)
        {
            if (InitGPIO.gpio.Read(InitGPIO.Wahl_A) == PinValue.Low)
            {
                return EnumDirection.left;
            }

            if (InitGPIO.gpio.Read(InitGPIO.Wahl_B) == PinValue.Low)
            {
                return EnumDirection.middle;
            }

            if (InitGPIO.gpio.Read(InitGPIO.Wahl_C) == PinValue.Low)
            {
                return EnumDirection.right;
            }
        }
    }

    public EnumEndPoint EndPoint()
    {
        while (true)
        {
            if (InitGPIO.gpio.Read(InitGPIO.Wahl_A) == PinValue.Low)
            {
                return EnumEndPoint.a;
            }

            if (InitGPIO.gpio.Read(InitGPIO.Wahl_B) == PinValue.Low)
            {
                return EnumEndPoint.b;
            }

            if (InitGPIO.gpio.Read(InitGPIO.Wahl_C) == PinValue.Low)
            {
                return EnumEndPoint.c;
            }
        }
    }

    public void callibration()
    {
        while (true)
        {
            if (InitGPIO.gpio.Read(InitGPIO.Start) == PinValue.Low)
            {
                return;
            }
        }
    }
}