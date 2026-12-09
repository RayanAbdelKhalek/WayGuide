using System;
using System.Collections.Generic;
using UnityEngine;

namespace WayGuide.Navigation
{
    public sealed class RouteNode
    {
        public readonly FloorNavigation Floor;
        public readonly Vector3 Local;
        public RouteNode(FloorNavigation floor, Vector3 local) { Floor = floor; Local = local; }
    }
    public sealed class RouteEdge
    {
        public readonly int From, To;
        public readonly float Cost;
        public readonly Vector3[] Corners;
        public readonly NavigationConnector Connector;
        public RouteEdge(int from, int to, float cost, Vector3[] corners = null, NavigationConnector connector = null)
        {
            if (!float.IsFinite(cost) || cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            From = from; To = to; Cost = cost; Corners = corners; Connector = connector;
        }
    }
    public sealed class NavigationRoute
    {
        public readonly List<RouteEdge> Edges;
        public readonly List<RouteNode> Nodes;
        public readonly bool StairFallback;
        public readonly float Cost;
        public NavigationRoute(List<RouteNode> nodes, List<RouteEdge> edges, bool fallback)
        { Nodes = nodes; Edges = edges; StairFallback = fallback; foreach (var edge in edges) Cost += edge.Cost; }
    }
    public static class Dijkstra
    {
        // Stable insertion order resolves exact ties. No decrease on equality; zero-cost edges cannot create parent cycles.
        public static List<RouteEdge> Solve(int count, IReadOnlyList<RouteEdge> edges, IReadOnlyList<int> starts, IReadOnlyList<int> goals, Func<RouteEdge, bool> allowed = null)
        {
            var distance = new float[count]; var visited = new bool[count]; var previous = new RouteEdge[count];
            for (int i = 0; i < count; i++) distance[i] = float.PositiveInfinity;
            foreach (int start in starts) distance[start] = 0;
            for (int step = 0; step < count; step++)
            {
                int current = -1;
                for (int i = 0; i < count; i++) if (!visited[i] && !float.IsPositiveInfinity(distance[i]) && (current < 0 || distance[i] < distance[current])) current = i;
                if (current < 0) break;
                visited[current] = true;
                foreach (int goal in goals) if (current == goal)
                {
                    var result = new List<RouteEdge>();
                    while (previous[current] != null) { var edge = previous[current]; result.Add(edge); current = edge.From; }
                    result.Reverse(); return result;
                }
                foreach (var edge in edges)
                    if (edge.From == current && !visited[edge.To] && (allowed == null || allowed(edge)) && distance[current] + edge.Cost < distance[edge.To])
                    { distance[edge.To] = distance[current] + edge.Cost; previous[edge.To] = edge; }
            }
            return null;
        }
    }
}
