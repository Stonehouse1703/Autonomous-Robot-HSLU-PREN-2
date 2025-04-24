using System;
using System.Collections.Generic;

public enum ConnectionType
{
    Line,
    Barrier,
    Pylon,
    PylonAndBarrier
}

public class EdgeInfo
{
    public ConnectionType Type { get; set; }
    public double Angle { get; set; } // Winkel in Grad
}

public class FixGraph
{
    private EdgeInfo[,] adjMatrix;
    private int size;

    public FixGraph(int size)
    {
        this.size = size;
        adjMatrix = new EdgeInfo[size, size];
        InitializeMatrix();
    }

    private void InitializeMatrix()
    {
        // Initialisiere alle Kanten mit Pylon als Default
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                adjMatrix[i, j] = new EdgeInfo { Type = ConnectionType.Pylon, Angle = 0 };
            }
        }

        // Knoten 0
        SetConnection(0, 1, ConnectionType.Line, 293);
        SetConnection(0, 2, ConnectionType.Line, 34);
        SetConnection(0, 3, ConnectionType.Line, 67.7);

        // Knoten 1
        SetConnection(1, 0, ConnectionType.Line, 124);
        SetConnection(1, 2, ConnectionType.Line, 86.3);
        SetConnection(1, 4, ConnectionType.Line, 56.6);
        SetConnection(1, 5, ConnectionType.Line, 0);

        // Knoten 2
        SetConnection(2, 0, ConnectionType.Line, -146);
        SetConnection(2, 1, ConnectionType.Line, -93.7);
        SetConnection(2, 4, ConnectionType.Line, -30.5);
        SetConnection(2, 7, ConnectionType.Line, 28);
        SetConnection(2, 3, ConnectionType.Line, 97);

        // Knoten 3
        SetConnection(3, 0, ConnectionType.Line, 214);
        SetConnection(3, 2, ConnectionType.Line, 278);
        SetConnection(3, 7, ConnectionType.Line, 0);

        // Knoten 4
        SetConnection(4, 1, ConnectionType.Line, 240);
        SetConnection(4, 5, ConnectionType.Line, 302);
        SetConnection(4, 7, ConnectionType.Line, 56);
        SetConnection(4, 2, ConnectionType.Line, 150);

        // Knoten 5
        SetConnection(5, 1, ConnectionType.Line, 180);
        SetConnection(5, 6, ConnectionType.Line, 67);
        SetConnection(5, 4, ConnectionType.Line, 123);

        // Knoten 6
        SetConnection(6, 5, ConnectionType.Line, 248);
        SetConnection(6, 7, ConnectionType.Line, 112);

        // Knoten 7
        SetConnection(7, 2, ConnectionType.Line, 208);
        SetConnection(7, 4, ConnectionType.Line, 236);
        SetConnection(7, 6, ConnectionType.Line, 292);
        SetConnection(7, 3, ConnectionType.Line, 180);
    }

    private void SetConnection(int from, int to, ConnectionType type, double angle)
    {
        adjMatrix[from, to].Type = type;
        adjMatrix[from, to].Angle = angle;
    }

    // Gibt alle erreichbaren Nachbarn und deren Winkel zurück
    public List<Tuple<int, double>> GetNeighbors(int node)
    {
        List<Tuple<int, double>> neighbors = new List<Tuple<int, double>>();
        for (int j = 0; j < size; j++)
        {
            if (adjMatrix[node, j].Type == ConnectionType.Line)
            {
                neighbors.Add(Tuple.Create(j, adjMatrix[node, j].Angle));
            }
        }
        return neighbors;
    }
    
    // Liefert alle erreichbaren Nachbarn inkl. Verbindungstyp
    public List<Tuple<int, double, ConnectionType>> GetRawNeighbors(int node)
    {
        var result = new List<Tuple<int, double, ConnectionType>>();
        for (int j = 0; j < size; j++)
        {
            var conn = adjMatrix[node, j];
            if (conn.Type != ConnectionType.Pylon && conn.Type != ConnectionType.PylonAndBarrier)
            {
                result.Add(Tuple.Create(j, conn.Angle, conn.Type));
            }
        }
        return result;
    }
    
    public void UpdateConnection(int from, int to, ConnectionType newType)
    {
        // Sicherheitsprüfung der Indizes
        if (from < 0 || from >= size || to < 0 || to >= size)
            throw new ArgumentException("Invalid node indices");

        // Aktualisiere nur den Verbindungstyp, behalte den Winkel bei
        adjMatrix[from, to].Type = newType;
    }

}