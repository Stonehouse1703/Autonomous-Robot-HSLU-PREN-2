using System.Device.Gpio;
using System.Diagnostics;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using Detection_Yolo;
using Init_Gpio;
using PREN_Roboter.Graph;
using PREN_Roboter.Util;


namespace PREN_Roboter;

public static class Program
{
    public static async Task Main(string[] args)
    {
        EnumDirection direction;
        EnumEndPoint endPoint;

        Button button = new Button();
        InitGPIO inititGPIO = new InitGPIO();
        Yolo yolo = new Yolo();
        Light light = new Light();

        /*
        #region Initialization
            inititGPIO.Initialize();

            EnumLine result = await yolo.AnalyzeLiveImage();
            Console.WriteLine($"Ergebnis der Analyse: {result}");
        # endregion Initialization

        #region Buttons
            direction = button.Direction();
            light.LightForSecond(1);
            endPoint = button.EndPoint();
            light.LightForSecond(1);
        #endregion Buttons
        */
        //ToDo: DriveToNextPoint()

        #region Algorithm

        /*
            Algo algo = new Algo(EnumDirection.left, EnumEndPoint.a);
            algo.init(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);
            algo.goToNextPoint(0, 90, 180, 270, null);

            Console.WriteLine(algo.ToString());
        */

        #endregion

        Algo algo = new Algo(EnumDirection.left, EnumEndPoint.empty);

        // Alle Nodes erstellen
        Node node0 = new Node();
        Node node1 = new Node();
        Node node2 = new Node();
        Node node3 = new Node();
        Node node4 = new Node();
        Node node5 = new Node();
        Node node6 = new Node();
        Node node7 = new Node();

        // Linien-Objekte vorab erstellen
        Line line0_1 = new Line(EnumLine.EmptyLine, node0.getId(), node1.getId());
        Line line0_2 = new Line(EnumLine.EmptyLine, node0.getId(), node2.getId());
        Line line0_3 = new Line(EnumLine.EmptyLine, node0.getId(), node3.getId());
        Line line1_0 = new Line(EnumLine.EmptyLine, node1.getId(), node0.getId());
        Line line1_2 = new Line(EnumLine.EmptyLine, node1.getId(), node2.getId());
        Line line1_4 = new Line(EnumLine.EmptyLine, node1.getId(), node4.getId());
        Line line1_5 = new Line(EnumLine.EmptyLine, node1.getId(), node5.getId());
        Line line2_0 = new Line(EnumLine.EmptyLine, node2.getId(), node0.getId());
        Line line2_1 = new Line(EnumLine.EmptyLine, node2.getId(), node1.getId());
        Line line2_3 = new Line(EnumLine.EmptyLine, node2.getId(), node3.getId());
        Line line2_4 = new Line(EnumLine.EmptyLine, node2.getId(), node4.getId());
        Line line2_7 = new Line(EnumLine.EmptyLine, node2.getId(), node7.getId());
        Line line3_0 = new Line(EnumLine.EmptyLine, node3.getId(), node0.getId());
        Line line3_2 = new Line(EnumLine.EmptyLine, node3.getId(), node2.getId());
        Line line3_7 = new Line(EnumLine.EmptyLine, node3.getId(), node7.getId());
        Line line4_1 = new Line(EnumLine.EmptyLine, node4.getId(), node1.getId());
        Line line4_2 = new Line(EnumLine.EmptyLine, node4.getId(), node2.getId());
        Line line4_5 = new Line(EnumLine.EmptyLine, node4.getId(), node5.getId());
        Line line4_6 = new Line(EnumLine.EmptyLine, node4.getId(), node6.getId());
        Line line4_7 = new Line(EnumLine.EmptyLine, node4.getId(), node7.getId());
        Line line5_1 = new Line(EnumLine.EmptyLine, node5.getId(), node1.getId());
        Line line5_4 = new Line(EnumLine.EmptyLine, node5.getId(), node4.getId());
        Line line5_6 = new Line(EnumLine.EmptyLine, node6.getId(), node4.getId());
        Line line6_7 = new Line(EnumLine.EmptyLine, node6.getId(), node7.getId());
        Line line6_4 = new Line(EnumLine.EmptyLine, node6.getId(), node4.getId());
        Line line6_5 = new Line(EnumLine.EmptyLine, node6.getId(), node5.getId());
        Line line7_2 = new Line(EnumLine.EmptyLine, node7.getId(), node2.getId());
        Line line7_3 = new Line(EnumLine.EmptyLine, node7.getId(), node3.getId());
        Line line7_4 = new Line(EnumLine.EmptyLine, node7.getId(), node4.getId());
        Line line7_6 = new Line(EnumLine.EmptyLine, node7.getId(), node6.getId());

        // Verbindungen für Node 0
        node0.addLine(293, line0_1);
        node0.addLine(34, line0_2);
        node0.addLine(67, line0_3);

        // Verbindungen für Node 1
        node1.addLine(113, line1_0);
        node1.addLine(86, line1_2);
        node1.addLine(56, line1_4);
        node1.addLine(0, line1_5);

        // Verbindungen für Node 2
        node2.addLine(214, line2_0);
        node2.addLine(267, line2_1);
        node2.addLine(330, line2_4);
        node2.addLine(28, line2_7);
        node2.addLine(97, line2_3);

        // Verbindungen für Node 3
        node3.addLine(247, line3_0);
        node3.addLine(278, line3_2);
        node3.addLine(0, line3_7);

        // Verbindungen für Node 4
        node4.addLine(240, line4_1);
        node4.addLine(302, line4_5);
        node4.addLine(56, line4_7);
        node4.addLine(150, line4_2);
        node4.addLine(0, line4_6);

        // Verbindungen für Node 5
        node5.addLine(180, line5_1);
        node5.addLine(123, line5_4);
        node5.addLine(68, line5_6);

        // Verbindungen für Node 6
        node6.addLine(112, line6_7);
        node6.addLine(180, line6_4);
        node6.addLine(248, line6_5);

        // Verbindungen für Node 7
        node7.addLine(208, line7_2);
        node7.addLine(236, line7_4);
        node7.addLine(292, line7_6);
        node7.addLine(180, line7_3);

        node7.setEndPoint(EnumEndPoint.a);
        node6.setEndPoint(EnumEndPoint.b);
        node5.setEndPoint(EnumEndPoint.c);

        // Nodes zum Algorithmus hinzufügen
        algo.addNode(node0);
        algo.addNode(node1);
        algo.addNode(node2);
        algo.addNode(node3);
        algo.addNode(node4);
        algo.addNode(node5);
        algo.addNode(node6);
        algo.addNode(node7);

        algo.setCurrentNode(node0.getId());

        
        algo.setDirection(EnumDirection.right);

        List<Node> nodes = algo.getNodes();
            
        //Wege sperren
        //Wege sperren
        nodes[1].getAllLines()[0].setKind(EnumLine.Pylon);
        nodes[1].getAllLines()[86].setKind(EnumLine.Pylon);
        nodes[1].getAllLines()[56].setKind(EnumLine.Pylon);
            
        nodes[2].getAllLines()[267].setKind(EnumLine.Pylon);
        nodes[2].getAllLines()[97].setKind(EnumLine.Pylon);
        nodes[2].getAllLines()[28].setKind(EnumLine.Pylon);
            
        nodes[3].getAllLines()[278].setKind(EnumLine.Pylon);
            
        nodes[4].getAllLines()[240].setKind(EnumLine.Pylon);
        nodes[4].getAllLines()[302].setKind(EnumLine.Pylon);
        nodes[4].getAllLines()[56].setKind(EnumLine.Pylon);
        nodes[4].getAllLines()[0].setKind(EnumLine.Pylon);
            
        nodes[5].getAllLines()[180].setKind(EnumLine.Pylon);
        nodes[5].getAllLines()[123].setKind(EnumLine.Pylon);
            
        nodes[6].getAllLines()[180].setKind(EnumLine.Pylon);
            
        nodes[7].getAllLines()[208].setKind(EnumLine.Pylon);
        nodes[7].getAllLines()[236].setKind(EnumLine.Pylon);
            
        string actualPath = algo.getCurrentNode().getId().ToString();


        while (true)
        {
            Console.WriteLine(algo.getCurrentNode().getId());

            algo.moveToNextPoint();

            if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                break;
        }
        Console.WriteLine(algo.getCurrentNode().getId());

    }
}