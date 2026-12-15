using WayGuide.Core;
using static WayGuide.Core.AppSettings;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using WayGuide.Buildings;

namespace WayGuide.Navigation
{
    /// <summary>Binds saved navigation UI and world selection to one building-owned session; never changes camera orientation.</summary>
    public sealed class BuildingNavigation : MonoBehaviour
    {
        [Header("Building configuration")]
        [SerializeField] private BuildingView view;
        [SerializeField] private FloorNavigation[] floors;
        [SerializeField] private NavigationConnector[] connectors;
        [SerializeField] private RoomLocation[] rooms;
        [SerializeField] private RouteDisplay display;
        [Header("Saved Canvas bindings")]
        [SerializeField] private TMP_Text status, preferenceLabel, styleLabel, animationLabel;
        [SerializeField] private Button originButton, destinationButton, clearButton, confirm, cancel, navigate, preference;
        [Header("Navigation panel in Canvas units")]
        [SerializeField, Min(170)] private float singleRowHeight = 198;
        [SerializeField, Min(240)] private float expandedHeight = 272;
        [SerializeField, Min(0)] private float bottomMargin = 17;
        [Header("World selection")]
        [SerializeField] private LayerMask selectionLayers;
        [SerializeField, Min(1)] private float markerGrabPixels = 32;
        private bool draggingMarker;
        private Coroutine calculation;
        public NavigationSession Session { get; } = new NavigationSession();
        public RoutePlanner Planner { get; private set; }
        public FloorNavigation[] Floors => floors;
        public RoomLocation[] Rooms => rooms;
        public NavigationConnector[] Connectors => connectors;
        public RouteDisplay Display => display;
        public bool CapturesPointer => draggingMarker;
        private void Awake()
        {
            Planner = new RoutePlanner(floors, connectors);
            foreach (var room in rooms)
                if (room && view.Definition.directory) room.Bind(view.Definition.directory.Find(room.Id));
        }

        public string ValidateDirectory()
        {
            var directory = view.Definition.directory;
            if (!directory) return "Missing building directory.";
            string error = directory.ValidateMetadata();
            if (error != null) return error;
            foreach (var room in rooms)
                if (!room || directory.Find(room.Id) == null) return "Missing metadata for " + room?.Id;
            foreach (var entry in directory.entries)
                if (!Resolve(entry.stableId)) return "Invalid or missing room binding: " + entry.stableId;
            return null;
        }

        // Never pick the first of several bindings or substitute a room on another floor.
        public RoomLocation Resolve(string id)
        {
            var entry = view.Definition.directory?.Find(id);
            if (entry == null) return null;
            RoomLocation found = null;
            foreach (var room in rooms)
            {
                if (!room || room.Id != id) continue;
                if (found || !room.Selectable || !room.Floor || !room.Floor.Floor ||
                    room.Floor.Floor.Id != entry.floorId || System.Array.IndexOf(floors, room.Floor) < 0 ||
                    System.Array.IndexOf(view.Floors, room.Floor.Floor) < 0) return null;
                found = room;
            }
            if (!found || found.Entrances == null) return null;
            for (int i = 0; i < found.Entrances.Length; i++)
                if (found.Entrances[i] && found.Floor.TrySample(found.EntranceLocal(i), out _)) return found;
            return null;
        }

        public bool ConfirmSearch(string id, SelectionMode purpose)
        {
            var room = Resolve(id);
            if (!room || room.Metadata?.searchable != true || room.Metadata.awaitingPlacement || purpose == SelectionMode.None) return false;
            view.SelectFloor(room.Floor.Floor);
            if (view.SelectedFloor != room.Floor.Floor) return false;
            Session.Begin(purpose);
            if (!SelectRoom(room) || !Session.Confirm()) return false;
            Feedback.Confirm();
            return true;
        }
        private void OnEnable()
        {
            if (Current) Current.Changed += Preferences;
            Session.Changed += Refresh;
            view.Gestures.Tapped += Tap; view.Gestures.Pressed += Press;
            view.Gestures.PointerEnded += EndPointer; view.Gestures.Dragged += Drag;
            view.ModeChanged += ModeChanged;
        }
        private void Start() => Refresh();
        private void OnDisable()
        {
            view.Gestures.Tapped -= Tap; view.Gestures.Pressed -= Press;
            view.Gestures.PointerEnded -= EndPointer; view.Gestures.Dragged -= Drag; view.ModeChanged -= ModeChanged;
            if (Current) Current.Changed -= Preferences;
            Session.Clear(); Session.Changed -= Refresh;
        }
        private void ModeChanged()
        {
            draggingMarker = false;
            foreach (var room in rooms)
                if (room) room.ShowLabel(!view.IsOverview);
            Refresh();
        }
        private void Preferences()
        {
            foreach (var room in rooms) if (room) room.ShowLabel(!view.IsOverview);
            RefreshControls();
        }
        public void ClearRoute() => Session.Clear();
        public void SetOrigin() { Session.Begin(SelectionMode.Origin); }
        public void SetDestination() { Session.Begin(SelectionMode.Destination); }
        public void Confirm() { if (Session.Confirm()) Feedback.Confirm(); }
        public void Cancel() { draggingMarker = false; Session.Cancel(); }
        public void TogglePreference() { Session.SetPreference(Session.Preference == ConnectorKind.Stairs ? ConnectorKind.Elevator : ConnectorKind.Stairs); }
        public void NextStyle() { display.SetStyle((RouteStyle)(((int)display.Style + 1) % 3), display.Animated); Refresh(); }
        public void ToggleAnimation() { display.SetStyle(display.Style, !display.Animated); Refresh(); }
        public void Navigate()
        {
            if (!Session.BeginCalculation()) return;
            if (calculation != null) StopCoroutine(calculation);
            calculation = StartCoroutine(Calculate());
        }
        private IEnumerator Calculate()
        {
            int revision = Session.Revision;
            // Endpoint edits advance the revision so an obsolete asynchronous result cannot reappear.
            yield return null; // Present the calculating state before native queries.
            yield return Planner.Calculate(Session.Origin, Session.Destination, Session.Preference, (route, error) =>
            { if (Session.Revision == revision) { Session.Finish(route, error); if (route != null) Feedback.Confirm(); } });
            calculation = null;
        }
        public bool SelectPosition(FloorNavigation floor, Vector3 visualWorld)
        {
            if (view.IsOverview || Session.Mode != SelectionMode.Origin || floor.Floor != view.SelectedFloor) return false;
            if (!floor.TrySample(floor.VisualToLocal(visualWorld), out var local)) { status.text = Text("walk"); return false; }
            Session.SetPending(new NavigationEndpoint(floor, local)); return true;
        }
        public bool SelectRoom(RoomLocation room)
        {
            if (room && room.Metadata?.awaitingPlacement == true) return false;
            if (view.IsOverview || room == null || room.Floor == null || room.Floor.Floor != view.SelectedFloor || Session.Mode == SelectionMode.None) return false;
            if (room.Entrances == null) { status.text = Text("entrance"); return false; }
            for (int i = 0; i < room.Entrances.Length; i++) if (room.Entrances[i] != null && room.Floor.TrySample(room.EntranceLocal(i), out var local))
            { Session.SetPending(new NavigationEndpoint(room.Floor, local, room)); return true; }
            status.text = Text("entrance"); return false;
        }
        private void Tap(Vector2 screen)
        {
            if (view.IsOverview || Session.Mode == SelectionMode.None) return;
            if (!Physics.Raycast(view.CameraRig.Camera.ScreenPointToRay(screen), out var hit, 1000, selectionLayers)) return;
            foreach (var room in rooms) if (room.Owns(hit.collider)) { SelectRoom(room); return; }
            if (Session.Mode == SelectionMode.Origin)
                foreach (var floor in floors) if (floor.Floor == view.SelectedFloor) { SelectPosition(floor, hit.point); return; }
        }
        private void Press(Vector2 screen)
        {
            draggingMarker = false;
            if (view.IsOverview || Session.Mode != SelectionMode.Origin || Session.Pending == null || Session.Pending.Room != null || Session.Pending.Floor.Floor != view.SelectedFloor) return;
            var marker = display.OriginMarker;
            draggingMarker = marker != null && Vector2.Distance(screen, view.CameraRig.Camera.WorldToScreenPoint(marker.transform.position)) <= markerGrabPixels;
            if (draggingMarker) view.CameraRig.StopMotion();
        }
        private void EndPointer() => draggingMarker = false;
        private void Drag(Vector2 from, Vector2 to)
        {
            if (!draggingMarker || Session.Pending == null) return;
            var floor = Session.Pending.Floor;
            var plane = new Plane(floor.Floor.PresentationRoot.up, floor.Floor.PresentationRoot.TransformPoint(Session.Pending.Local));
            var ray = view.CameraRig.Camera.ScreenPointToRay(to);
            if (plane.Raycast(ray, out float distance)) SelectPosition(floor, ray.GetPoint(distance));
        }
        private void Refresh()
        {
            display.Refresh(Session);
            RefreshControls();
        }
        private void RefreshControls()
        {
            bool editing = Session.Mode != SelectionMode.None;
            originButton.gameObject.SetActive(!editing);
            destinationButton.gameObject.SetActive(!editing);
            confirm.gameObject.SetActive(editing);
            confirm.interactable = Session.Pending != null;
            cancel.gameObject.SetActive(editing);
            clearButton.gameObject.SetActive(!editing && (Session.Origin != null || Session.Destination != null));
            navigate.gameObject.SetActive(!editing && Session.Origin != null && Session.Destination != null);
            navigate.interactable = Session.CanNavigate;
            preference.gameObject.SetActive(navigate.gameObject.activeSelf && Planner.HasElevator && Session.Origin.Floor != Session.Destination.Floor);
            preferenceLabel.text = Text(Session.Preference == ConnectorKind.Stairs ? "stairs" : "lift");
            // Collapse the second action row until both endpoints are confirmed.
            bool expanded = navigate.gameObject.activeSelf;
            var panel = (RectTransform)status.transform.parent;
            float compactHeight = expanded ? expandedHeight : singleRowHeight;
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,compactHeight);
            panel.anchoredPosition = new Vector2(0, bottomMargin + compactHeight * .5f);
            status.text = Text("summary",Endpoint(Session.Origin),Endpoint(Session.Destination),Instruction());
            if (Current) status.color = Session.Error != null ? Current.theme.error :
                Session.Route != null ? Current.theme.success : Current.theme.ink;
        }

        private static string Endpoint(NavigationEndpoint point)
        {
            if (point == null) return "—";
            return point.Room ? point.Room.Metadata.code : AppSettings.Floor(point.Floor.Floor.DisplayName);
        }

        private string Instruction()
        {
            if (Session.Status == CalculationStatus.Calculating) return Text("calculating");
            if (Session.Error != null) return Text("routeError");
            if (Session.Route != null) return Text(Session.Route.StairFallback ? "fallback" : "ready");
            if (Session.Mode == SelectionMode.None)
                return Text(Session.Origin == null ? "startPrompt" : Session.Destination == null ? "endPrompt" : "goPrompt");
            bool origin = Session.Mode == SelectionMode.Origin;
            if (Session.Pending == null) return Text(view.IsOverview ? "pickFloor" : origin ? "tapStart" : "tapEnd");
            var point = Session.Pending;
            return Text(origin ? "confirmStart" : "confirmEnd",point.Room ?
                Text("room",Endpoint(point),RoomName(point.Room.Metadata)) : Text("drag"),AppSettings.Floor(point.Floor.Floor.DisplayName));
        }
    }
}
