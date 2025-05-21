using System;
using System.Collections.Generic;
using System.Device.I2c;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linienverfolgung
{
    internal class I2c
    {
        private enum Bh1750Array
        {
            Front, RightUp, RightDown, ControlRight, Center, ControlLeft, LeftDown, LeftUp
        }
        private enum BH1750Pos
        {
            Front = 0b_0000_0001, RightUp = 0b_0000_0010, RightDown = 0b_0000_0100,
            ControlRight = 0b_0000_1000, Center = 0b_0001_0000, ControlLeft = 0b_0010_0000,
            LeftDown = 0b_0100_0000, LeftUp = 0b_1000_0000, all = 0b_1111_1111
        }
        private I2cBus bus;
        private I2cDevice Multiplexer;
        private I2cDevice BH1750;

        private I2c()
        {
            bus = I2cBus.Create(1);
            Multiplexer = bus.CreateDevice(0x70);
            BH1750 = bus.CreateDevice(0x23);
        }


        public void ChooseChannel(byte channel)
        /*only use with Multiplexer*/
        /*You can write with I2C in the control register which Channel you want to be active*/
        {
            Multiplexer.WriteByte(channel);
        }

        public void WriteBh1750(byte Messmodus, int Messzeit)
        {
            /*only use with BH1750*/
            BH1750.WriteByte(Messmodus);  // Messmodus einstellen 0x13 L-Resolution 0x10 H-Resolution 0x23 oneTime lowResolution
            Thread.Sleep(Messzeit);          // Messzeit 16ms l-Resolution  120ms H-Resolution
        }

        public int ReadBH1750()
        {
            byte[] data = new byte[2];
            BH1750.Read(data);
            return (data[0] << 8) | data[1];
        }

        public void calibaration()
        {
            int initFloor;
            int initLinie;
            int[] bh1750Values = new int[8];

            ChooseChannel((byte)BH1750Pos.all);
            WriteBh1750(0x13, 20);
            ChooseChannel((byte)BH1750Pos.Center);
            bh1750Values[(int)Bh1750Array.Center] = ReadBH1750();
            ChooseChannel((byte)BH1750Pos.Front);
            bh1750Values[(int)Bh1750Array.Front] = ReadBH1750();


            ChooseChannel((byte)BH1750Pos.LeftDown);
            bh1750Values[(int)Bh1750Array.LeftDown] = ReadBH1750();
            ChooseChannel((byte)BH1750Pos.RightDown);
            bh1750Values[(int)Bh1750Array.RightDown] = ReadBH1750();

            initFloor = (bh1750Values[(int)Bh1750Array.RightDown] + bh1750Values[(int)Bh1750Array.LeftDown]) / 2;
            initLinie = (bh1750Values[(int)Bh1750Array.Center] + bh1750Values[(int)Bh1750Array.Front]) / 2;


            Führgrösse = (initLinie + initFloor) / 2; //für Punkterkennung
            Regelgrösse = (initLinie + initFloor) / 4; //für Linienerkennung
            Console.WriteLine($"Die Führgrösse lautet {Führgrösse}");
            Console.WriteLine($"Die Regelgrösse lautet {Regelgrösse}");
        }
        public static I2c Instance { get; } = new I2c();
        public int Führgrösse { get; private set; }
        public int Regelgrösse { get; private set; }
    }
}
