using System;
using System.Collections.Generic;
using UnityEngine;

namespace WayGuide.Navigation
{
    /// <summary>A floor-local graph vertex; its fixed world position comes from FloorNavigation.</summary>
    public sealed class RouteNode
    {
        public readonly FloorNavigation Floor;
        public readonly Vector3 Local;
        public RouteNode(FloorNavigation floor, Vector3 local) { Floor = floor; Local = local; }
    }
    /// <summary>Horizontal edges own native corners; vertical edges own a logical connector, never a visual bridge.</summary>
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
    /// <summary>Calculated data independent of camera, renderer and exploded-floor placement.</summary>
    public sealed class NavigationRoute
    {
        public readonly List<RouteEdge> Edges;
        public readonly List<RouteNode> Nodes;
        public readonly bool StairFallback;
        public readonly float Cost;
        public NavigationRoute(List<RouteNode> nodes, List<RouteEdge> edges, bool fallback)
        { Nodes = nodes; Edges = edges; StairFallback = fallback; foreach (var edge in edges) Cost += edge.Cost; }
    }
    /// <summary>Multi-source shortest path for non-negative costs. The small graph favors a clear linear frontier scan.</summary>
    public static class Dijkstra
    {
        // Stable insertion order resolves exact ties. No decrease on equality; zero-cost edges cannot create parent cycles.
        public static List<RouteEdge> Solve(int count, IReadOnlyList<RouteEdge> edges, IReadOnlyList<int> starts, IReadOnlyList<int> goals, Func<RouteEdge, bool> allowed = null)
        {
            var distance = new float[count];
            var visited = new bool[count];
            var previous = new RouteEdge[count];
            for (int i = 0; i < count; i++) distance[i] = float.PositiveInfinity;
            // Every valid origin exit starts at zero: no fictional route through an ordinary room interior.
            foreach (int start in starts) distance[start] = 0;
            for (int step = 0; step < count; step++)
            {
                int current = FindNearestUnvisited(distance, visited);
                if (current < 0) break;
                visited[current] = true;
                // The first settled destination entrance is globally optimal across all exits/entrances.
                foreach (int goal in goals)
                    if (current == goal) return Reconstruct(previous, current);

                foreach (var edge in edges)
                {
                    if (edge.From != current || visited[edge.To] || (allowed != null && !allowed(edge))) continue;
                    float candidateDistance = distance[current] + edge.Cost;
                    if (candidateDistance >= distance[edge.To]) continue;
                    distance[edge.To] = candidateDistance;
                    previous[edge.To] = edge;
                }
            }
            return null;
        }
        private static int FindNearestUnvisited(float[] distance, bool[] visited)
        {
            int nearest = -1;
            for (int node = 0; node < distance.Length; node++)
            {
                if (visited[node] || float.IsPositiveInfinity(distance[node])) continue;
                if (nearest < 0 || distance[node] < distance[nearest]) nearest = node;
            }
            return nearest;
        }
        private static List<RouteEdge> Reconstruct(RouteEdge[] previous, int destination)
        {
            var result = new List<RouteEdge>();
            while (previous[destination] != null)
            {
                var edge = previous[destination];
                result.Add(edge);
                destination = edge.From;
            }
            result.Reverse();
            return result;
        }
    }
}
