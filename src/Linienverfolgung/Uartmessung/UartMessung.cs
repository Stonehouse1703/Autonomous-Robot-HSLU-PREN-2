using System.Device.Gpio;
using System.IO.Ports;
using System.Reflection.PortableExecutable;


namespace Linienverfolgung

{
    delegate void UltraschallEventHandler();
    internal class UartMessung
    {
        public int Distance { get { return distance; } }

        public event UltraschallEventHandler? Detected;
        private bool punktErkannt = false;
        private int distance;
        //public bool slow;
        SerialPort myPort;

        public void PointDetacted()
        {
            punktErkannt = true;
        }
        public void StarteMessung()
        {
            openPort();
            punktErkannt = false;
            //slow = false;

            byte[] data_unsorted = new byte[4];
            byte[] data_sorted = new byte[4];
            int bytesRead = 0;

            const int bufferSize = 5; // Anzahl der Werte im Durchschnitt
            float[] distanceBuffer = new float[bufferSize];
            int bufferIndex = 0;
            bool bufferFull = false;

            while (!punktErkannt)
            {
                try
                {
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
                        float distanceRaw;
                        float distanceSum = 0;

                        sum = data_sorted[0] + data_sorted[1] + data_sorted[2] & 0x00ff;

                        if (sum == data_sorted[3])
                        {
                            distanceRaw = (data_sorted[1] << 8) + data_sorted[2];
                            distanceBuffer[bufferIndex] = distanceRaw;
                            bufferIndex = (bufferIndex + 1) % bufferSize;

                            if (bufferIndex == 0)
                            {
                                bufferFull = true;
                            }
                            if (bufferFull)
                            {
                                for (int i = 0; i < bufferSize; i++)
                                {
                                    distanceSum += distanceBuffer[i];
                                }
                                distance = (int)distanceSum / bufferSize;
                                if (distance == 0)
                                {
                                    //Console.WriteLine("Kein Hindernis erkannt oder außerhalb des Messbereichs");
                                }
                                else if (distance < 47)
                                {
                                    //Event das ein Hindernis erkannt wurde, wurde ausgelöst
                                    if (Detected != null)
                                    {
                                        Detected();
                                    }
                                    break;
                                }
                            }
                            //Console.WriteLine($"Average Distance: {distance}mm");
                            //if (distance < 100)
                            //{
                            //    slow = true;
                            //}
                        }
                        else
                        {
                            Console.WriteLine("Checksum not correct");
                        }
                    }
                }
                catch (Exception e) {
                    Console.WriteLine($"Unexpected Exception: {e.Message}");
                }
                Thread.Sleep(50);
            }
            closePort();
        }
        private void closePort()
        {
            myPort.Close();
        }
        private void openPort()
        {
            const string uart = "/dev/ttyAMA0";
            myPort = new SerialPort(uart, 9600);
            myPort.Open();
        }
        public int OneMeasure()
        {
            /*return 0 if nothing is detected
             * return 1 if wrong measure
             * else returns distance*/
            openPort();
            Thread.Sleep(100);

            byte[] data_unsorted2 = new byte[4];
            byte[] data_sorted2 = new byte[4];
            int bytesRead2 = 0;
            int distance2 = 0;


            bytesRead2 = myPort.Read(data_unsorted2, 0, 4);

            int index2 = bytesRead2;
            if (bytesRead2 >= 4)
            {
                index2 = (bytesRead2 - 4);
            }

            for (; index2 >= 0; index2--)
            {
                data_sorted2[0] = data_unsorted2[index2];
                if (data_sorted2[0] == 0xFF)
                {
                    break;
                }
            }
            if (data_sorted2[0] == 0xFF)
            {
                data_sorted2[1] = data_unsorted2[index2 + 1];
                data_sorted2[2] = data_unsorted2[index2 + 2];
                data_sorted2[3] = data_unsorted2[index2 + 3];

                int sum2;

                sum2 = data_sorted2[0] + data_sorted2[1] + data_sorted2[2] & 0x00ff;

                if (sum2 == data_sorted2[3])
                {
                    distance2 = (data_sorted2[1] << 8) + data_sorted2[2];
                    closePort();
                    return distance2;
                }
                else
                {
                    Console.WriteLine("Checksum not correct");
                    closePort();
                    return 1;
                }
            }
            else {
                closePort();
                return 1; }
        }
        public static UartMessung Subsonic { get; } = new UartMessung();
    }
}

