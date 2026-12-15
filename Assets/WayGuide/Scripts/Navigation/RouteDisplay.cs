using System.Collections.Generic;
using UnityEngine;

namespace WayGuide.Navigation
{
    public enum RouteStyle { Solid, Dashed, Arrows }
    /// <summary>Projects route data into pooled local-space renderers/markers; presentation motion requires no graph work.</summary>
    public sealed class RouteDisplay : MonoBehaviour
    {
        [Header("Shared material and marker prefabs")]
        [SerializeField] private Material routeMaterial;
        [SerializeField] private GameObject originMarkerPrefab;
        [SerializeField] private GameObject destinationMarkerPrefab;
        [SerializeField] private GameObject connectorMarkerPrefab;
        [Header("Route appearance")]
        [SerializeField, Min(.01f), Tooltip("Line width in model metres.")] private float width = .28f;
        [SerializeField, Min(0)] private float heightOffset = .16f;
        [SerializeField] private Color routeColor = new Color(.05f, .4f, .9f);
        [Header("Directional pattern")]
        [SerializeField, Min(.1f), Tooltip("Length of one dash/arrow repeat in model metres.")] private float patternLength = 1.3f;
        [SerializeField] private float animationSpeed = .6f;
        private readonly List<LineRenderer> lines = new List<LineRenderer>();
        private MaterialPropertyBlock properties;
        private GameObject originMarker, destinationMarker;
        private readonly List<GameObject> connectorMarkers = new List<GameObject>();
        private RoomLocation highlighted;
        public GameObject OriginMarker => originMarker;
        public IReadOnlyList<LineRenderer> Lines => lines;
        public RouteStyle Style { get; private set; }
        public bool Animated { get; private set; }
        private void Awake()
        { properties = new MaterialPropertyBlock(); ReadSettings(); }
        private void OnEnable() { if (Core.AppSettings.Current) Core.AppSettings.Current.Changed += ReadSettings; }
        private void OnDisable() { if (Core.AppSettings.Current) Core.AppSettings.Current.Changed -= ReadSettings; }
        public void SetStyle(RouteStyle style, bool animated) => Core.AppSettings.Current.Route(style, animated);
        private void ReadSettings()
        {
            var settings = Core.AppSettings.Current;
            if (!settings) return;
            Style = settings.Style;
            Animated = settings.Motion;
            ApplyStyle();
        }
        private void ApplyStyle()
        {
            properties.SetColor("_RouteColor", routeColor); properties.SetFloat("_Style", (int)Style);
            properties.SetFloat("_PatternLength", patternLength); properties.SetFloat("_Speed", Animated ? animationSpeed : 0);
            foreach (var line in lines) line.SetPropertyBlock(properties);
        }
        public void Refresh(NavigationSession session)
        {
            foreach (var line in lines) line.gameObject.SetActive(false);
            foreach (var marker in connectorMarkers) marker.SetActive(false);
            var origin = session.Mode == SelectionMode.Origin ? session.Pending : session.Origin;
            var destination = session.Mode == SelectionMode.Destination ? session.Pending : session.Destination;
            PlaceMarker(ref originMarker, originMarkerPrefab, origin);
            PlaceMarker(ref destinationMarker, destinationMarkerPrefab, destination);
            if (highlighted != null) highlighted.Highlight(false);
            highlighted = destination?.Room; if (highlighted != null) highlighted.Highlight(true);
            var route = session.Route; if (route == null) return;
            int index = 0;
            var markedNodes = new HashSet<int>();
            foreach (var edge in route.Edges)
            {
                if (edge.Connector != null && connectorMarkerPrefab != null)
                {
                    MarkConnector(route, edge.From, markedNodes); MarkConnector(route, edge.To, markedNodes);
                }
                if (edge.Connector != null || edge.Corners == null || edge.Corners.Length < 2) continue;
                if (index >= lines.Count)
                {
                    var go = new GameObject("CalculatedRouteSegment"); var line = go.AddComponent<LineRenderer>();
                    line.useWorldSpace = false; line.sharedMaterial = routeMaterial; line.textureMode = LineTextureMode.Tile;
                    line.alignment = LineAlignment.TransformZ; line.numCornerVertices = 2; line.numCapVertices = 2; lines.Add(line);
                }
                var renderer = lines[index++]; renderer.transform.SetParent(route.Nodes[edge.From].Floor.Floor.PresentationRoot, false);
                // TransformZ lays the ribbon on the floor. Invert that rotation for points so stored floor-local paths stay unchanged.
                renderer.transform.localPosition = Vector3.up * heightOffset; renderer.transform.localRotation = Quaternion.Euler(90, 0, 0);
                renderer.widthMultiplier = width; renderer.positionCount = edge.Corners.Length;
                for (int i = 0; i < edge.Corners.Length; i++) renderer.SetPosition(i, Quaternion.Inverse(renderer.transform.localRotation) * edge.Corners[i]);
                renderer.gameObject.SetActive(true);
            }
            if (route.Edges.Count > 0)
            {
                var first = route.Nodes[route.Edges[0].From]; var last = route.Nodes[route.Edges[route.Edges.Count - 1].To];
                PlaceMarker(ref originMarker, originMarkerPrefab, new NavigationEndpoint(first.Floor, first.Local));
                PlaceMarker(ref destinationMarker, destinationMarkerPrefab, new NavigationEndpoint(last.Floor, last.Local));
            }
            ApplyStyle();
        }
        private void MarkConnector(NavigationRoute route, int nodeIndex, HashSet<int> marked)
        {
            if (!marked.Add(nodeIndex)) return;
            int index = marked.Count - 1;
            if (connectorMarkers.Count <= index) connectorMarkers.Add(Instantiate(connectorMarkerPrefab));
            var marker = connectorMarkers[index]; var node = route.Nodes[nodeIndex];
            marker.transform.SetParent(node.Floor.Floor.PresentationRoot, false);
            marker.transform.localPosition = node.Local + Vector3.up * heightOffset; marker.SetActive(true);
        }
        private void PlaceMarker(ref GameObject marker, GameObject prefab, NavigationEndpoint endpoint)
        {
            if (endpoint == null) { if (marker != null) marker.SetActive(false); return; }
            if (marker == null) marker = Instantiate(prefab);
            marker.transform.SetParent(endpoint.Floor.Floor.PresentationRoot, false);
            marker.transform.localPosition = endpoint.Local + Vector3.up * heightOffset;
            marker.SetActive(true);
        }
    }
}
