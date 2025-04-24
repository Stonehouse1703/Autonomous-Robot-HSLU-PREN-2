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

                // 1. Nachbarn holen
                var rawNeighbors = graph.GetRawNeighbors(currentNode);
                
                // 2. Nachbarn filtern und sortieren
                List<Graph> lineNeighbors = new List<Graph>();
                List<Graph> barrierNeighbors = new List<Graph>();

                foreach (var n in rawNeighbors)
                {
                    if (n.Item3 == ConnectionType.Line)
                    {
                        Graph g = new Graph(n.Item1, NormalizeAngle((int)n.Item2), enumKind.line);
                        if (!visited.Contains(g.Point) && g.Direction != 180)
                            lineNeighbors.Add(g);
                    }
                    else if (n.Item3 == ConnectionType.Barrier)
                    {
                        Graph g = new Graph(n.Item1, NormalizeAngle((int)n.Item2), enumKind.barrier);
                        if (!visited.Contains(g.Point) && g.Direction != 180)
                            barrierNeighbors.Add(g);
                    }
                }

                List<Graph> availableNeighbors = new List<Graph>();
                if (lineNeighbors.Count > 0)
                    availableNeighbors = lineNeighbors;
                else
                    availableNeighbors = barrierNeighbors;

                if (availableNeighbors.Count > 0)
                {
                    // Besten Nachbar finden
                    int preferredDir = GetPreferredDirection(targetNode);
                    Graph next = null;
                    int smallestDistance = 360;

                    foreach (Graph neighbor in availableNeighbors)
                    {
                        int distance = AngleDistance(neighbor.Direction, preferredDir);
                        if (distance < smallestDistance)
                        {
                            smallestDistance = distance;
                            next = neighbor;
                        }
                    }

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

    }
}