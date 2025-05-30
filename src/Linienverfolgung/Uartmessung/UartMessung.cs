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
        public UartMessung()
        {
            const string uart = "/dev/ttyAMA0";
            myPort = new SerialPort(uart, 9600);
            myPort.Open();
        }

        public void PointDetacted()
        {
            punktErkannt = true;
        }
        public void StarteMessung()
        {
            punktErkannt = false;
            //slow = false;


            byte[] data_unsorted = new byte[4];
            byte[] data_sorted = new byte[4];
            int bytesRead = 0;

            while (!punktErkannt)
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

                    sum = data_sorted[0] + data_sorted[1] + data_sorted[2] & 0x00ff;

                    if (sum == data_sorted[3])
                    {
                        distance = (data_sorted[1] << 8) + data_sorted[2];
                        if (distance == 0)
                        {
                            //Console.WriteLine("Kein Hindernis erkannt oder außerhalb des Messbereichs");
                        }
                        else if (distance < 27)
                        {
                            //Event das ein Hindernis erkannt wurde, wurde ausgelöst
                            if (Detected != null)
                            {
                                Detected();
                            }
                            break;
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
                Thread.Sleep(50);

            }
            myPort.Close();
        }
    }
}

