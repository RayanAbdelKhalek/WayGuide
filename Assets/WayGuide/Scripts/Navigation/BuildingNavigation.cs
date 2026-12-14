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
        [SerializeField] private Button confirm, cancel, navigate, preference;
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
            return SelectRoom(room) && Session.Confirm();
        }
        private void OnEnable()
        {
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
            Session.Clear(); Session.Changed -= Refresh;
        }
        private void ModeChanged()
        {
            draggingMarker = false;
            foreach (var room in rooms)
                if (room) room.ShowLabel(!view.IsOverview);
            Refresh();
        }
        public void SetOrigin() { Session.Begin(SelectionMode.Origin); }
        public void SetDestination() { Session.Begin(SelectionMode.Destination); }
        public void Confirm() { Session.Confirm(); }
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
            { if (Session.Revision == revision) Session.Finish(route, error); });
            calculation = null;
        }
        public bool SelectPosition(FloorNavigation floor, Vector3 visualWorld)
        {
            if (view.IsOverview || Session.Mode != SelectionMode.Origin || floor.Floor != view.SelectedFloor) return false;
            if (!floor.TrySample(floor.VisualToLocal(visualWorld), out var local)) { status.text = "Choose a walkable corridor or public space."; return false; }
            Session.SetPending(new NavigationEndpoint(floor, local)); return true;
        }
        public bool SelectRoom(RoomLocation room)
        {
            if (room && room.Metadata?.awaitingPlacement == true) return false;
            if (view.IsOverview || room == null || room.Floor == null || room.Floor.Floor != view.SelectedFloor || Session.Mode == SelectionMode.None) return false;
            if (room.Entrances == null) { status.text = "This room has no valid entrance."; return false; }
            for (int i = 0; i < room.Entrances.Length; i++) if (room.Entrances[i] != null && room.Floor.TrySample(room.EntranceLocal(i), out var local))
            { Session.SetPending(new NavigationEndpoint(room.Floor, local, room)); return true; }
            status.text = "This room has no valid entrance."; return false;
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
            confirm.interactable = Session.Pending != null; cancel.interactable = Session.Mode != SelectionMode.None;
            navigate.interactable = Session.CanNavigate;
            preference.gameObject.SetActive(Planner.HasElevator && Session.Origin != null && Session.Destination != null && Session.Origin.Floor != Session.Destination.Floor);
            preferenceLabel.text = Session.Preference == ConnectorKind.Stairs ? "Use stairs" : "Use elevator";
            styleLabel.text = "Route: " + display.Style; animationLabel.text = display.Animated ? "Motion: on" : "Motion: off";
            RefreshStatus();
        }
        // Keep message precedence separate from button/marker updates: errors outrank pending instructions.
        private void RefreshStatus()
        {
            if (Session.Status == CalculationStatus.Calculating) status.text = "Calculating route…";
            else if (Session.Error != null) status.text = Session.Error;
            else if (Session.Route != null) status.text = Session.Route.StairFallback ? "Route ready · Elevator route unavailable; stairs required." : "Route ready · Switch floors or view All floors.";
            else if (Session.Mode != SelectionMode.None)
                status.text = Session.Pending != null ? Session.Pending.Description + " · " + Session.Pending.Floor.Floor.DisplayName +
                    (Session.Pending.Room != null ? " · " + Session.Pending.Room.Category : " · Drag marker to adjust") + "\nPress Confirm." :
                    view.IsOverview ? "Choose a floor first." : Session.Mode == SelectionMode.Origin ? "Tap a corridor or known room to set your start." : "Tap a destination room.";
            else status.text = Session.Origin == null ? "Set your starting location." : Session.Destination == null ? "Start confirmed. Choose a destination room." : "Endpoints confirmed. Press Navigate.";
        }
    }
}
