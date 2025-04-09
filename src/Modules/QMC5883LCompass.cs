using System;
using System.Device.I2c;
using System.Collections.Generic;
using System.Threading;

public class QMC5883LCompass
{
    private const byte Address = 0x0D; // Standard I2C-Adresse
    private const byte ConfigReg = 0x09;
    private const byte XReg = 0x00;
    private const byte YReg = 0x02;
    private const byte ZReg = 0x04;
    
    private I2cDevice _sensor;
    private int _xMin = int.MaxValue, _xMax = int.MinValue;
    private int _yMin = int.MaxValue, _yMax = int.MinValue;
    private int _zMin = int.MaxValue, _zMax = int.MinValue;
    private Queue<double> _xBuffer = new Queue<double>();
    private Queue<double> _yBuffer = new Queue<double>();
    private readonly int _bufferSize = 10;

    public QMC5883LCompass(int busId = 1)
    {
        var settings = new I2cConnectionSettings(busId, Address);
        _sensor = I2cDevice.Create(settings);
        Initialize();
    }

    private void Initialize()
    {
        // Konfiguration wie im Python-Code (0x01 = Mode Control)
        _sensor.Write(new byte[] { ConfigReg, 0x01 });
        Thread.Sleep(50);
    }

    public (short X, short Y, short Z) ReadRaw()
    {
        // Lese X, Y, Z (je 2 Bytes) - Little-Endian!
        byte[] xBytes = new byte[2];
        byte[] yBytes = new byte[2];
        byte[] zBytes = new byte[2];
        
        _sensor.WriteByte(XReg);
        _sensor.Read(xBytes);
        
        _sensor.WriteByte(YReg);
        _sensor.Read(yBytes);
        
        _sensor.WriteByte(ZReg);
        _sensor.Read(zBytes);

        short x = (short)(xBytes[0] | (xBytes[1] << 8));
        short y = (short)(yBytes[0] | (yBytes[1] << 8));
        short z = (short)(zBytes[0] | (zBytes[1] << 8));

        return (x, y, z);
    }

    public void Calibrate(int samples = 100)
    {
        Console.WriteLine("Bitte den Sensor in alle Richtungen drehen...");
        Thread.Sleep(2000);

        for (int i = 0; i < samples; i++)
        {
            var (x, y, z) = ReadRaw();
            
            _xMin = Math.Min(_xMin, x);
            _xMax = Math.Max(_xMax, x);
            _yMin = Math.Min(_yMin, y);
            _yMax = Math.Max(_yMax, y);
            _zMin = Math.Min(_zMin, z);
            _zMax = Math.Max(_zMax, z);
            
            Thread.Sleep(100);
        }
        Console.WriteLine($"Kalibrierung: X({_xMin}-{_xMax}), Y({_yMin}-{_yMax}), Z({_zMin}-{_zMax})");
    }

    public (double X, double Y, double Z) GetCalibratedData()
    {
        var (x, y, z) = ReadRaw();
        
        double xCal = (x - (_xMax + _xMin) / 2.0) / ((_xMax - _xMin) / 2.0);
        double yCal = (y - (_yMax + _yMin) / 2.0) / ((_yMax - _yMin) / 2.0);
        double zCal = (z - (_zMax + _zMin) / 2.0) / ((_zMax - _zMin) / 2.0);
        
        return (xCal, yCal, zCal);
    }

    public double GetHeading()
    {
        var (x, y, _) = GetCalibratedData();
        
        // Gleitender Mittelwert
        _xBuffer.Enqueue(x);
        _yBuffer.Enqueue(y);
        if (_xBuffer.Count > _bufferSize)
        {
            _xBuffer.Dequeue();
            _yBuffer.Dequeue();
        }
        
        double avgX = _xBuffer.Count > 0 ? _xBuffer.Average() : x;
        double avgY = _yBuffer.Count > 0 ? _yBuffer.Average() : y;
        
        double heading = Math.Atan2(avgY, avgX) * 180 / Math.PI;
        if (heading < 0) heading += 360;
        
        return heading;
    }
}
