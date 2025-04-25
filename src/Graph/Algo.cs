namespace PREN_Roboter.Graph
{
    public class Algo
    {
        private FixGraph graph = new FixGraph(8);
        private List<Graph> triedConnections = new List<Graph>();

        public List<int> SearchGoal(int targetNode)
        {
            int currentNode = 0;
            HashSet<int> visited = new HashSet<int>();
            List<int> path = new List<int>();
            Stack<int> backtrackStack = new Stack<int>();

            path.Add(currentNode);
            visited.Add(currentNode);

            while (true)
            {
                if (currentNode == targetNode)
                    break;

                var rawNeighbors = graph.GetRawNeighbors(currentNode);
                List<Graph> allNeighbors = new List<Graph>();

                foreach (var n in rawNeighbors)
                {
                    if (n.Item3 == ConnectionType.Line || n.Item3 == ConnectionType.Barrier)
                    {
                        Graph g = new Graph(n.Item1, NormalizeAngle((int)n.Item2), n.Item3 == ConnectionType.Line ? enumKind.line : enumKind.barrier);
                        if (!visited.Contains(g.Point) && g.Direction != 180)
                        {
                            allNeighbors.Add(g);
                        }
                    }
                }

                if (allNeighbors.Count > 0)
                {
                    int preferredDir = GetPreferredDirection(targetNode);
                    var scoredNeighbors = allNeighbors.Select(neighbor =>
                    {
                        int angleDist = AngleDistance(neighbor.Direction, preferredDir);
                        if (neighbor.Kind == enumKind.barrier)
                        {
                            angleDist += 20; // Penalty für Barrieren
                        }
                        return new { Neighbor = neighbor, Score = angleDist };
                    }).OrderBy(x => x.Score).ToList();

                    Graph next = scoredNeighbors.First().Neighbor;

                    triedConnections.Add(next);
                    backtrackStack.Push(currentNode);
                    currentNode = next.Point;

                    path.Add(currentNode);
                    visited.Add(currentNode);
                }
                else if (backtrackStack.Count > 0)
                {
                    currentNode = backtrackStack.Pop();
                    path.Add(currentNode);
                }
                else
                {
                    break; // Kein Weg gefunden
                }
            }

            return path;
        }

        private int NormalizeAngle(int angle)
        {
            angle = angle % 360;
            if (angle < 0) angle += 360;
            return angle;
        }

        private int GetPreferredDirection(int targetNode)
        {
            switch (targetNode)
            {
                case 5: return 315;
                case 6: return 0;
                case 7: return 45;
                default: return 0;
            }
        }
        
        private int AngleDistance(int a, int b)
        {
            int diff = System.Math.Abs(a - b);
            return System.Math.Min(diff, 360 - diff);
        }

        public void UpdateConnection(int from, int to, ConnectionType newType)
        {
            graph.UpdateConnection(from, to, newType);
        }
        
        public List<Tuple<int, int, int>> FindProbablySameObservedPointsTrigonometric(List<int> path, double positionTolerance)
        {
            var results = new List<Tuple<int, int, int>>(); // fromA, fromB, common neighbor

            for (int i = 0; i < path.Count; i++)
            {
                int fromA = path[i];
                var neighborsA = graph.GetRawNeighbors(fromA);

                for (int j = i + 1; j < path.Count; j++)
                {
                    int fromB = path[j];
                    var neighborsB = graph.GetRawNeighbors(fromB);

                    foreach (var nA in neighborsA)
                    {
                        foreach (var nB in neighborsB)
                        {
                            if (nA.Item1 == nB.Item1)
                            {
                                var connA = graph.GetConnection(fromA, nA.Item1);
                                var connB = graph.GetConnection(fromB, nB.Item1);
                                var posA = ComputeRelativePosition(fromA, nA.Item2, connA.Length);
                                var posB = ComputeRelativePosition(fromB, nB.Item2, connB.Length);

                                double dx = posA.Item1 - posB.Item1;
                                double dy = posA.Item2 - posB.Item2;
                                double dist = Math.Sqrt(dx * dx + dy * dy);

                                //Console.WriteLine($"Vergleiche: von {fromA} und {fromB} auf gemeinsamen Punkt {nA.Item1}");
                                //Console.WriteLine($"  posA: ({posA.Item1:F2}, {posA.Item2:F2})  |  posB: ({posB.Item1:F2}, {posB.Item2:F2})  -> Distanz: {dist:F2}");

                                if (dist <= positionTolerance)
                                {
                                    results.Add(Tuple.Create(fromA, fromB, nA.Item1));
                                }
                            }
                        }
                    }
                }
            }

            return results;
        }

        private Tuple<double, double> ComputeRelativePosition(int fromNode, double angleDeg, double length)
        {
            // Trigonometrisch x/y bestimmen
            double angleRad = angleDeg * Math.PI / 180.0;
            double x = Math.Cos(angleRad) * length;
            double y = Math.Sin(angleRad) * length;

            // Das ist relative Position zum Startpunkt fromNode (wir setzen den Ursprung auf 0,0, weil wir nur Distanzen vergleichen)
            return Tuple.Create(x, y);
        }

    }
}