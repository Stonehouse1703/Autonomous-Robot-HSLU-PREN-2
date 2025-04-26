using NUnit.Framework;
using System.Collections.Generic;
using PREN_Roboter.Graph;


namespace PREN
{
    public class TestGraphShortestPath
    {/*
        [Test]
        public void TestPathToNode5()
        { 
            int targetNode = 5;
            
            Algo algo = new Algo();
            var path = algo.SearchGoal(targetNode);

            var expectedPath = new List<int> { 0, 1, 5 };
            
            Assert.AreEqual(expectedPath, path);
        }

        [Test]
        public void TestPathToNode6()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            var path = algo.SearchGoal(targetNode);
            
            var expectedPath = new List<int> { 0, 2, 7, 6 };
            
            Assert.AreEqual(expectedPath, path);
        }

        [Test]
        public void TestPathToNode7()
        {
            int targetNode = 7;
            
            Algo algo = new Algo();
            var path = algo.SearchGoal(targetNode);


            var expectedPath = new List<int> { 0, 2, 7 };
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestFullBlockade()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(0, 1, ConnectionType.Pylon);
            algo.UpdateConnection(0, 2, ConnectionType.Pylon);
            algo.UpdateConnection(0, 3, ConnectionType.Pylon);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0 };
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestDeadEnd()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(7, 6, ConnectionType.Pylon);
            algo.UpdateConnection(7, 4, ConnectionType.Pylon);
            algo.UpdateConnection(7, 3, ConnectionType.Pylon);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0, 2, 7 , 2, 4, 5, 4, 1, 4, 2, 3, 2, 0};
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestBarrier()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(7, 6, ConnectionType.Barrier);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0, 2, 7, 6};
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestPylonAndBarrierr()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(0, 1, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(0, 2, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(0, 3, ConnectionType.PylonAndBarrier);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0};
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestDeadEndAndBlockade()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(0, 1, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(0, 2, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(3, 2, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(3, 7, ConnectionType.PylonAndBarrier);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0, 3, 0};
            
            Assert.AreEqual(expectedPath, path);
        }
        
        [Test]
        public void TestTakeBarrier()
        {
            int targetNode = 6;
            
            Algo algo = new Algo();
            algo.UpdateConnection(0, 1, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(0, 2, ConnectionType.PylonAndBarrier);
            algo.UpdateConnection(0, 3, ConnectionType.Barrier);
            var path = algo.SearchGoal(targetNode);
            

            var expectedPath = new List<int> { 0, 3 , 7, 6};
            
            Assert.AreEqual(expectedPath, path);
        }*/
    }
}
