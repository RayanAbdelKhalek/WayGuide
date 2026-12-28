using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;

namespace WayGuide.Navigation
{
    /// <summary>Builds native-path weighted graphs, caches fixed connector edges, then resolves all endpoint candidates.</summary>
    public sealed class RoutePlanner
    {
        private const int QueriesPerFrame = 8;
        private readonly FloorNavigation[] floors;
        private readonly NavigationConnector[] connectors;
        private readonly List<RouteNode> fixedNodes = new List<RouteNode>();
        private readonly List<RouteEdge> fixedEdges = new List<RouteEdge>();
        private int cachedSignature;
        private bool cached;
        public int PathQueries { get; private set; }
        public string ConfigurationError { get; private set; }
        public RoutePlanner(FloorNavigation[] floors, NavigationConnector[] connectors) { this.floors = floors; this.connectors = connectors; }
        public void Invalidate() => cached = false;
        public bool HasElevator { get { if (connectors != null) foreach (var c in connectors) if (c != null && c.Available && c.Kind == ConnectorKind.Elevator) return true; return false; } }
        // Presentation matrices are deliberately absent: exploding floors must not invalidate fixed navigation paths.
        private int Signature()
        {
            var hash = new HashCode();
            foreach (var floor in floors) { hash.Add(floor.Surface.navMeshData); hash.Add(floor.Ready); hash.Add(floor.Surface.agentTypeID); hash.Add(floor.Floor.NavigationRoot.localToWorldMatrix); hash.Add(floor.SnappingTolerance); }
            foreach (var c in connectors)
            {
                if (c == null) continue;
                hash.Add(c.Id); hash.Add(c.Available); hash.Add(c.Kind);
                if (c.Stops != null) foreach (var stop in c.Stops) { hash.Add(stop?.floor); if (stop?.approach != null) hash.Add(stop.approach.position); }
                if (c.StairConnections != null) foreach (var link in c.StairConnections) if (link != null) { hash.Add(link.fromStop); hash.Add(link.toStop); hash.Add(link.walkingLength); }
            }
            return hash.ToHashCode();
        }
        public string Validate() => Validate(null, out _);

        // Only a request confined to one registered floor can omit unfinished levels.
        // A complete building still considers connector detours in the shortest path.
        private string Validate(FloorNavigation requestedFloor, out bool localOnly)
        {
            localOnly = false;
            if (floors == null || floors.Length == 0 || connectors == null) return "Missing building navigation configuration.";
            var ids = new HashSet<string>(); var types = new HashSet<int>();
            foreach (var floor in floors)
            {
                if (!floor || !floor.Floor || string.IsNullOrWhiteSpace(floor.Floor.Id))
                    return "Missing floor registration or identity.";
                if (!ids.Add(floor.Floor.Id)) return $"Duplicate floor ID: {floor.Floor.Id}.";
                if (!floor.Ready)
                {
                    if (!requestedFloor || floor == requestedFloor)
                        return $"Navigation is not ready on {floor.Floor.DisplayName} ({floor.Floor.Id}).";
                    localOnly = true;
                    // Even an unbaked surface can conflict with a loaded floor's agent.
                    if (!floor.Surface || !floor.Surface.isActiveAndEnabled || floor.Surface.agentTypeID == -1) continue;
                }
                if (!types.Add(floor.Surface.agentTypeID)) return $"Duplicate query agent on {floor.Floor.Id}.";
                foreach (var surface in NavMeshSurface.activeSurfaces)
                    if (surface != floor.Surface && surface.agentTypeID == floor.Surface.agentTypeID) return "Another loaded surface shares this floor's query agent type.";
            }
            if (localOnly) return null;
            ids.Clear();
            foreach (var c in connectors)
            {
                if (c == null || !ids.Add(c.Id)) return "Missing connector or duplicate connector ID.";
                if (!c.Available) continue;
                var error = c.Validate(); if (error != null) return error;
                foreach (var stop in c.Stops) if (Array.IndexOf(floors, stop.floor) < 0) return "Connector references a floor outside this building.";
            }
            return null;
        }
        private void AddPair(List<RouteEdge> edges, int a, int b, float cost, Vector3[] corners = null, NavigationConnector connector = null)
        {
            edges.Add(new RouteEdge(a, b, cost, corners, connector));
            Vector3[] reverse = null;
            if (corners != null) { reverse = (Vector3[])corners.Clone(); Array.Reverse(reverse); }
            edges.Add(new RouteEdge(b, a, cost, reverse, connector));
        }
        private bool Horizontal(List<RouteNode> nodes, List<RouteEdge> edges, int a, int b)
        {
            if (nodes[a].Floor != nodes[b].Floor) return false;
            PathQueries++;
            if (nodes[a].Floor.TryPath(nodes[a].Local, nodes[b].Local, out var corners, out float cost)) AddPair(edges, a, b, cost, corners);
            return true;
        }
        // Main-thread coroutine yields after a bounded number of native queries; no Unity API runs on a worker.
        public IEnumerator Calculate(NavigationEndpoint origin, NavigationEndpoint destination, ConnectorKind preference, Action<NavigationRoute, string> completed)
        {
            bool registered = floors != null && origin?.Floor && destination?.Floor &&
                Array.IndexOf(floors, origin.Floor) >= 0 && Array.IndexOf(floors, destination.Floor) >= 0;
            bool localOnly = false;
            ConfigurationError = registered
                ? Validate(origin.Floor == destination.Floor ? origin.Floor : null, out localOnly)
                : "Missing or unregistered route endpoint floor.";
            if (ConfigurationError != null) { completed(null, ConfigurationError); yield break; }
            int signature = localOnly ? 0 : Signature(), work = 0;
            if (!localOnly && (!cached || signature != cachedSignature))
            {
                // First create stable connector nodes and physical vertical costs, then native horizontal edges.
                cached = false;
                fixedNodes.Clear(); fixedEdges.Clear();
                foreach (var c in connectors)
                {
                    if (!c.Available) continue;
                    int start = fixedNodes.Count;
                    foreach (var stop in c.Stops) { stop.floor.TrySample(stop.Local, out var local); fixedNodes.Add(new RouteNode(stop.floor, local)); }
                    if (c.Kind == ConnectorKind.Stairs)
                        foreach (var link in c.StairConnections) AddPair(fixedEdges, start + link.fromStop, start + link.toStop, link.walkingLength, null, c);
                    else for (int i = 0; i < c.Stops.Length; i++) for (int j = i + 1; j < c.Stops.Length; j++)
                        AddPair(fixedEdges, start + i, start + j, Mathf.Abs(c.Stops[i].approach.position.y - c.Stops[j].approach.position.y), null, c);
                }
                for (int i = 0; i < fixedNodes.Count; i++) for (int j = i + 1; j < fixedNodes.Count; j++)
                    if (Horizontal(fixedNodes, fixedEdges, i, j) && ++work % QueriesPerFrame == 0) yield return null;
                cachedSignature = signature; cached = true;
            }
            // Dynamic exits/entrances belong only to this request; never pollute the reusable fixed graph.
            // Never reuse connector nodes from a previously complete building for a local request.
            var nodes = localOnly ? new List<RouteNode>() : new List<RouteNode>(fixedNodes);
            var edges = localOnly ? new List<RouteEdge>() : new List<RouteEdge>(fixedEdges);
            int endpointStart = nodes.Count;
            var starts = Resolve(origin, nodes); var goals = Resolve(destination, nodes);
            if (starts.Count == 0 || goals.Count == 0) { completed(null, "No valid entrance or starting position is available."); yield break; }
            for (int i = endpointStart; i < nodes.Count; i++) for (int j = 0; j < i; j++)
                if (Horizontal(nodes, edges, i, j) && ++work % QueriesPerFrame == 0) yield return null;
            bool Allowed(RouteEdge e) => e.Connector == null || e.Connector.Kind == preference;
            var route = Dijkstra.Solve(nodes.Count, edges, starts, goals, Allowed);
            bool fallback = false;
            if (route == null && preference == ConnectorKind.Elevator)
            // A second complete search permits stairs; the result carries a visible fallback flag.
            { route = Dijkstra.Solve(nodes.Count, edges, starts, goals); fallback = route != null; }
            completed(route == null ? null : new NavigationRoute(nodes, route, fallback), route == null ? "No complete route connects these locations. Try another location or connector preference." : null);
        }
        private static List<int> Resolve(NavigationEndpoint endpoint, List<RouteNode> nodes)
        {
            var result = new List<int>();
            if (endpoint?.Floor == null) return result;
            if (endpoint.Room != null && endpoint.Room.Entrances == null) return result;
            int count = endpoint.Room == null ? 1 : endpoint.Room.Entrances.Length;
            for (int i = 0; i < count; i++)
            {
                if (endpoint.Room != null && endpoint.Room.Entrances[i] == null) continue;
                Vector3 local = endpoint.Room == null ? endpoint.Local : endpoint.Room.EntranceLocal(i);
                if (endpoint.Floor.TrySample(local, out var sampled)) { result.Add(nodes.Count); nodes.Add(new RouteNode(endpoint.Floor, sampled)); }
            }
            return result;
        }
    }
}
