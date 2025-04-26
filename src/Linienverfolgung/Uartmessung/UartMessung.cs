using System.IO.Ports;
using System.Reflection.PortableExecutable;


namespace Linienverfolgung

{
    internal class UartMessung
    {
        public void StarteMessung()
        {
           
            const string uart = "/dev/ttyAMA0";
            byte[] data_unsorted = new byte[4];
            byte[] data_sorted = new byte[4];
            int bytesRead = 0;

            SerialPort myPort = new SerialPort(uart, 9600);
            myPort.Open();

            if (myPort == null || !myPort.IsOpen)
            {
                Console.WriteLine($"Error opening serial port {uart}");
                return;
            }
            Console.WriteLine($" Port {uart} open ");

            const int bufferSize = 5; // Anzahl der Werte im Durchschnitt
            float[] distanceBuffer = new float[bufferSize];
            int bufferIndex = 0;
            bool bufferFull = false;

            while (true)
            {
                DateTime startTime = DateTime.Now;

                while (myPort.BytesToRead < 4)
                {
                    if ((DateTime.Now - startTime).TotalMilliseconds > 1000) // 1 Sekunde Timeout
                    {
                        Console.WriteLine("Timeout: No data received within 1 second.");
                        break;
                    }
                }

                bytesRead = myPort.Read(data_unsorted, 0, 4);

                int index = bytesRead;
                if (bytesRead >= 4)
                {
                    index = (bytesRead - 4);
                }

                for (; index >= 0; index--)
                {
                    data_sorted[0] = data_unsorted[index];
                    if (data_sorted[0] == 0xFF)
                    {
                        break;
                    }
                }

                if (data_sorted[0] == 0xFF)
                {
                    data_sorted[1] = data_unsorted[index + 1];
                    data_sorted[2] = data_unsorted[index + 2];
                    data_sorted[3] = data_unsorted[index + 3];

                    int sum;
                    float distance;

                    sum = data_sorted[0] + data_sorted[1] + data_sorted[2] & 0x00ff;

                    if (sum == data_sorted[3])
                    {
                        distance = (data_sorted[1] << 8) + data_sorted[2];

                        if (distance >= 30)
                        {

                            // Speichere den Wert im Puffer
                            distanceBuffer[bufferIndex] = distance;
                            bufferIndex = (bufferIndex + 1) % bufferSize;

                            if (bufferIndex == 0)
                            {
                                bufferFull = true;
                            }

                            // Berechne den Durchschnitt nur, wenn der Puffer voll ist
                            if (bufferFull)
                            {
                                float average = 0;
                                for (int i = 0; i < bufferSize; i++)
                                {
                                    average += distanceBuffer[i];
                                }
                                average /= bufferSize;

                                Console.WriteLine($"Average Distance: {average}mm");
                            }
                            else
                            {
                                Console.WriteLine($"Distance: {distance}mm (Buffer not full yet)");
                            }
                            if (bufferFull && distance < 40)
                            {
                                //ToDo: Hier Event feuern
                                //HindernisSystem.HindernisDetector.FireObstacleEvent("Alarm: Hindernis erkannt!");
                            }
                        }
                       
                        else
                        {
                            Console.WriteLine("Distance less than 30mm");
                            
                         
                            return;

                        }

                    }
                    else
                    {
                        Console.WriteLine("Checksum not correct");
                    }
                }

            }
        }
    }
}

