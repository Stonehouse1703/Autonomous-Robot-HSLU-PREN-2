using NUnit.Framework;
using System.Collections.Generic;
using PREN_Roboter.Graph;

namespace PREN;

public class TestShortestWay
{
    private Algo algo;
    private Dictionary<int, EnumLine> originalLineStates = new Dictionary<int, EnumLine>();

    [SetUp]
    public void SetUp()
    {
        // Zurücksetzen der Node-ID-Zählung
        ResetNodeIds();
        
        // Algo initialisieren
        algo = new Algo(EnumDirection.left, EnumEndPoint.empty);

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
        InitializeOriginalLineStates();
    }

    private void ResetNodeIds()
    {
        var nodeType = typeof(Node);
        var field = nodeType.GetField("nextId", 
                   System.Reflection.BindingFlags.Static | 
                   System.Reflection.BindingFlags.NonPublic);
        
        field?.SetValue(null, 0);
    }
    
    private void InitializeOriginalLineStates()
    {
        originalLineStates.Clear();
        foreach (var node in algo.getNodes())
        {
            foreach (var lineEntry in node.getAllLines())
            {
                originalLineStates[lineEntry.Value.getId()] = lineEntry.Value.getKind();
            }
        }
    }

    private void ResetNodesAndLines()
    {
        foreach (var node in algo.getNodes())
        {
            foreach (var lineEntry in node.getAllLines())
            {
                if (originalLineStates.TryGetValue(lineEntry.Value.getId(), out var originalKind))
                {
                    lineEntry.Value.setKind(originalKind);
                }
            }
        }
    }
    
    [Test]
    public void TestShortestWayA()
    {
        
        algo.setDirection(EnumDirection.left);
    
        string actualPath = algo.getCurrentNode().getId().ToString();
    
        while(true)
        {
            algo.moveToNextPoint();
            actualPath += " -> " + algo.getCurrentNode().getId();
           
        
            if(algo.getCurrentNode().getEndPoint() == EnumEndPoint.a)
                break;
        }

        // 3. Assert korrigiert (vergleiche expected mit actual)
        Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7"));
    }
    
    [Test]
    public void TestShortestWayB()
    {
        
        algo.setDirection(EnumDirection.middle);
    
        string actualPath = algo.getCurrentNode().getId().ToString();
 
    
        while(true)
        {
            algo.moveToNextPoint();
            actualPath += " -> " + algo.getCurrentNode().getId();
        
            if(algo.getCurrentNode().getEndPoint() == EnumEndPoint.b)
                break;
        }

        // 3. Assert korrigiert (vergleiche expected mit actual)
        Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7 -> 6"));
    }
    
    [Test]
    public void TestShortestWayC()
    {
        
        algo.setDirection(EnumDirection.right);
    
        string actualPath = algo.getCurrentNode().getId().ToString();
 
    
        while(true)
        {
            algo.moveToNextPoint();
            actualPath += " -> " + algo.getCurrentNode().getId();
        
            if(algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                break;
        }

        // 3. Assert korrigiert (vergleiche expected mit actual)
        Assert.That(actualPath, Is.EqualTo("0 -> 1 -> 5"));
    }
    
    [Test]
    public void TestDeadEndWithPylons()
    {
        try
        {
            // Arrange
            List<Node> nodes = algo.getNodes();
            nodes[0].getAllLines()[293].setKind(EnumLine.Pylon);
            nodes[0].getAllLines()[34].setKind(EnumLine.Pylon);
            nodes[0].getAllLines()[67].setKind(EnumLine.Pylon);
        
            algo.setDirection(EnumDirection.left);

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => 
            {
                algo.moveToNextPoint();
            });
        
            Assert.That(ex.Message, Is.EqualTo("No lines available"));
        }
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestShortestWayWithBarriers()
    {
        try
        {
            algo.setDirection(EnumDirection.middle);

            List<Node> nodes = algo.getNodes();
            nodes[7].getAllLines()[292].setKind(EnumLine.Barrier);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.b)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7 -> 6"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromSimulationA()
    {
        try
        {
            algo.setDirection(EnumDirection.left);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[7].getAllLines()[236].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[56].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[248].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[68].setKind(EnumLine.Pylon);
            
            
            // Barrieren setzen
            nodes[1].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[5].getAllLines()[180].setKind(EnumLine.Barrier);
            nodes[1].getAllLines()[86].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[3].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[180].setKind(EnumLine.Barrier);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.a)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromSimulationB()
    {
        try
        {
            algo.setDirection(EnumDirection.middle);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[7].getAllLines()[236].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[56].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[248].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[68].setKind(EnumLine.Pylon);
            
            
            // Barrieren setzen
            nodes[1].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[5].getAllLines()[180].setKind(EnumLine.Barrier);
            nodes[1].getAllLines()[86].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[3].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[180].setKind(EnumLine.Barrier);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.b)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7 -> 6"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromSimulationC()
    {
        try
        {
            algo.setDirection(EnumDirection.right);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[7].getAllLines()[236].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[56].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[6].getAllLines()[248].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[68].setKind(EnumLine.Pylon);
            
            
            // Barrieren setzen
            nodes[1].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[5].getAllLines()[180].setKind(EnumLine.Barrier);
            nodes[1].getAllLines()[86].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[3].getAllLines()[0].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[180].setKind(EnumLine.Barrier);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 1 -> 5"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromTaskA()
    {
        try
        {
            algo.setDirection(EnumDirection.left);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[1].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[330].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[150].setKind(EnumLine.Pylon);
            
            // Barrieren setzen
            nodes[1].getAllLines()[56].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[292].setKind(EnumLine.Barrier);
            nodes[6].getAllLines()[112].setKind(EnumLine.Barrier);
            
            // Pylonen setzen
            nodes[0].getAllLines()[67].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[97].setKind(EnumLine.Pylon);
            nodes[7].getAllLines()[180].setKind(EnumLine.Pylon);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.a)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromTaskB()
    {
        try
        {
            algo.setDirection(EnumDirection.middle);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[1].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[330].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[150].setKind(EnumLine.Pylon);
            
            // Barrieren setzen
            nodes[1].getAllLines()[56].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[292].setKind(EnumLine.Barrier);
            nodes[6].getAllLines()[112].setKind(EnumLine.Barrier);
            
            // Pylonen setzen
            nodes[0].getAllLines()[67].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[97].setKind(EnumLine.Pylon);
            nodes[7].getAllLines()[180].setKind(EnumLine.Pylon);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.b)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 2 -> 7 -> 6"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestGraphFromTaskC()
    {
        try
        {
            algo.setDirection(EnumDirection.right);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[1].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[5].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[330].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[150].setKind(EnumLine.Pylon);
            
            // Barrieren setzen
            nodes[1].getAllLines()[56].setKind(EnumLine.Barrier);
            nodes[2].getAllLines()[267].setKind(EnumLine.Barrier);
            nodes[7].getAllLines()[292].setKind(EnumLine.Barrier);
            nodes[6].getAllLines()[112].setKind(EnumLine.Barrier);
            
            // Pylonen setzen
            nodes[0].getAllLines()[67].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[97].setKind(EnumLine.Pylon);
            nodes[7].getAllLines()[180].setKind(EnumLine.Pylon);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                    break;
            }

            // 3. Assert korrigiert (vergleiche expected mit actual)
            Assert.That(actualPath, Is.EqualTo("0 -> 1 -> 4 -> 5"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestOneDeadEnd()
    {
        try
        {
            algo.setDirection(EnumDirection.right);

            List<Node> nodes = algo.getNodes();
            
            //Wege sperren
            nodes[1].getAllLines()[0].setKind(EnumLine.Pylon);
            nodes[1].getAllLines()[86].setKind(EnumLine.Pylon);
            nodes[1].getAllLines()[56].setKind(EnumLine.Pylon);
            
            nodes[5].getAllLines()[180].setKind(EnumLine.Pylon);
            nodes[4].getAllLines()[240].setKind(EnumLine.Pylon);
            nodes[2].getAllLines()[267].setKind(EnumLine.Pylon);
            
            string actualPath = algo.getCurrentNode().getId().ToString();


            while (true)
            {
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                    break;
            }

            Assert.That(actualPath, Is.EqualTo("0 -> 1 -> 0 -> 2 -> 4 -> 5"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
    
    [Test]
    public void TestTwoDeadEnd()
    {
        try
        {
            algo.setDirection(EnumDirection.right);

            List<Node> nodes = algo.getNodes();
            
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
                algo.moveToNextPoint();
                actualPath += " -> " + algo.getCurrentNode().getId();

                Console.WriteLine(algo.getCurrentNode().getId());
                
                if (algo.getCurrentNode().getEndPoint() == EnumEndPoint.c)
                    break;
            }

            Assert.That(actualPath, Is.EqualTo("0 -> 1 -> 0 -> 2 -> 4 -> 2 -> 0 -> 3 -> 7 -> 6 -> 5"));
        } 
        finally
        {
            ResetNodesAndLines();
        }
    }
}

[TestFixture]
public class TestBestWay
{
    private Algo algo;

    [SetUp]
    public void Setup()
    {

        ResetNodeIds();

        algo = new Algo(EnumDirection.left, EnumEndPoint.empty);

        Node node0 = new Node(); // Startknoten (ID 0)
        Node node1 = new Node(); // Links (ID 1)
        Node node2 = new Node(); // Rechts (ID 2)
        Node node3 = new Node(); // Mitte (ID 3)

        // Verbindungen hinzufügen (wie in deinem Beispiel)
        node0.addLine(45, new Line(EnumLine.EmptyLine, node0.getId(), node1.getId()));
        node0.addLine(315, new Line(EnumLine.EmptyLine, node0.getId(), node2.getId()));
        node0.addLine(0, new Line(EnumLine.EmptyLine, node0.getId(), node3.getId()));

        // Rückwärtsverbindungen (falls benötigt)
        node1.addLine(225, new Line(EnumLine.EmptyLine, node1.getId(), node0.getId()));
        node2.addLine(135, new Line(EnumLine.EmptyLine, node2.getId(), node0.getId()));
        node3.addLine(180, new Line(EnumLine.EmptyLine, node3.getId(), node0.getId()));

        // Nodes zum Algorithmus hinzufügen
        algo.addNode(node0);
        algo.addNode(node1);
        algo.addNode(node2);
        algo.addNode(node3);

        algo.setCurrentNode(node0.getId()); // Startknoten setzen
    }

    private void ResetNodeIds()
    {
        var nodeType = typeof(Node);
        var field = nodeType.GetField("nextId",
            System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.NonPublic);

        field?.SetValue(null, 0);
    }

    [Test]
    public void TestBestWayLeft()
    {
        algo.setDirection(EnumDirection.left);
        algo.moveToNextPoint();
        Assert.That(algo.getCurrentNode().getId(), Is.EqualTo(1));
    }

    [Test]
    public void TestBestWayRight()
    {
        algo.setDirection(EnumDirection.right);
        algo.moveToNextPoint();
        Assert.That(algo.getCurrentNode().getId(), Is.EqualTo(2));
    }

    [Test]
    public void TestBestWayMiddle()
    {
        algo.setDirection(EnumDirection.middle);
        algo.moveToNextPoint();
        Assert.That(algo.getCurrentNode().getId(), Is.EqualTo(3));
    }
}