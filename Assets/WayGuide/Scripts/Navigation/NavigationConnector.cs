using System;
using UnityEngine;

namespace WayGuide.Navigation
{
    public enum ConnectorKind { Stairs, Elevator }
    [Serializable]
    public sealed class ConnectorStop
    {
        public FloorNavigation floor;
        [Tooltip("A transform below the fixed navigation root, never the movable presentation.")]
        public Transform approach;
        public Vector3 Local => floor.ToLocal(approach.position);
    }
    [Serializable]
    public sealed class StairConnection
    {
        public int fromStop;
        public int toStop;
        [Min(.01f), Tooltip("Approximate actual walking length along stairs, in model metres.")]
        public float walkingLength = 8;
    }
    /// <summary>Explicit physical stair/elevator links between fixed floor approaches; not a NavMesh bridge.</summary>
    public sealed class NavigationConnector : MonoBehaviour
    {
        [Header("Identity and availability")]
        [SerializeField] private string stableId;
        [SerializeField] private ConnectorKind kind;
        [SerializeField] private bool available = true;
        [Header("Fixed approach points and physical costs")]
        [SerializeField] private ConnectorStop[] stops;
        [SerializeField] private StairConnection[] stairConnections;
        public string Id => stableId;
        public ConnectorKind Kind => kind;
        public bool Available => available && isActiveAndEnabled;
        public ConnectorStop[] Stops => stops;
        public StairConnection[] StairConnections => stairConnections;
        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(stableId) || stops == null || stops.Length < 2) return "Connector needs an ID and at least two stops.";
            var seen = new System.Collections.Generic.HashSet<FloorNavigation>();
            foreach (var stop in stops)
                if (stop == null || stop.floor == null || stop.approach == null || !stop.approach.IsChildOf(stop.floor.Floor.NavigationRoot) ||
                    !seen.Add(stop.floor) || !stop.floor.TrySample(stop.Local, out _)) return "Invalid or unreachable connector stop: " + stableId;
            if (kind == ConnectorKind.Stairs)
            {
                if (stairConnections == null || stairConnections.Length == 0) return "Stair system has no explicit connections: " + stableId;
                var connected = new bool[stops.Length]; connected[0] = true;
                foreach (var link in stairConnections)
                    if (link == null || link.fromStop < 0 || link.toStop < 0 || link.fromStop >= stops.Length || link.toStop >= stops.Length ||
                        link.fromStop == link.toStop || !float.IsFinite(link.walkingLength) || link.walkingLength <= 0) return "Invalid stair traversal cost or stop index: " + stableId;
                for (int i = 0; i < stops.Length; i++) foreach (var link in stairConnections)
                    if (connected[link.fromStop] || connected[link.toStop]) connected[link.fromStop] = connected[link.toStop] = true;
                foreach (bool value in connected) if (!value) return "Disconnected staircase system: " + stableId;
            }
            return null;
        }
        private void OnDrawGizmosSelected()
        {
            if (stops == null) return;
            Gizmos.color = kind == ConnectorKind.Stairs ? Color.yellow : Color.cyan;
            foreach (var stop in stops) if (stop?.approach != null) Gizmos.DrawWireSphere(stop.approach.position, .3f);
            for (int i = 1; i < stops.Length; i++) if (stops[i]?.approach != null && stops[i - 1]?.approach != null) Gizmos.DrawLine(stops[i - 1].approach.position, stops[i].approach.position);
        }
    }
}
