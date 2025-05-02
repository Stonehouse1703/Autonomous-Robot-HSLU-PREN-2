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
        private I2cDevice i2cdevice;
       
        public I2c(I2cBus bus, int deviceAddress)
        {

            i2cdevice = bus.CreateDevice(deviceAddress);

        }

        public void ChooseChannel(byte channel)
        /*only use with Multiplexer*/
        /*You can write with I2C in the control register which Channel you want to be active*/
        {
            i2cdevice.WriteByte(channel);
        }

        public void WriteBh1750(byte Messmodus, int Messzeit)
        {
            /*only use with BH1750*/
            i2cdevice.WriteByte(Messmodus);  // Messmodus einstellen 0x13 L-Resolution 0x10 H-Resolution 
            Thread.Sleep(Messzeit);          // Messzeit 16ms l-Resolution  120ms H-Resolution
        }

        public int ReadBH1750()
        {
            byte[] data = new byte[2];
            i2cdevice.Read(data);
            return (data[0] << 8) | data[1];
        }
    }
}
