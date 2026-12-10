using System;
using UnityEngine;

namespace WayGuide.Navigation
{
    public enum SelectionMode { None, Origin, Destination }
    public enum CalculationStatus { Idle, Calculating, Success, Failed }
    /// <summary>An arbitrary walkable point or a known room whose exits are resolved during calculation.</summary>
    public sealed class NavigationEndpoint
    {
        public readonly FloorNavigation Floor;
        public readonly Vector3 Local;
        public readonly RoomLocation Room;
        public NavigationEndpoint(FloorNavigation floor, Vector3 local, RoomLocation room = null) { Floor = floor; Local = local; Room = room; }
        public string Description => Room != null ? Room.DisplayName + " (room entrance)" : "Walkable position";
    }
    /// <summary>Owns confirmed/pending endpoints and invalidation. Confirmation never implicitly calculates a route.</summary>
    public sealed class NavigationSession
    {
        public event Action Changed;
        public NavigationEndpoint Origin { get; private set; }
        public NavigationEndpoint Destination { get; private set; }
        public NavigationEndpoint Pending { get; private set; }
        public SelectionMode Mode { get; private set; }
        public ConnectorKind Preference { get; private set; }
        public NavigationRoute Route { get; private set; }
        public CalculationStatus Status { get; private set; }
        public string Error { get; private set; }
        public bool CanNavigate => Mode == SelectionMode.None && Origin != null && Destination != null && Status != CalculationStatus.Calculating;
        public int Revision { get; private set; }
        public void Begin(SelectionMode mode) { Invalidate(); Mode = mode; Pending = null; Changed?.Invoke(); }
        public void SetPending(NavigationEndpoint value) { if (Mode == SelectionMode.None) return; Invalidate(); Pending = value; Changed?.Invoke(); }
        public bool Confirm()
        {
            if (Pending == null || Mode == SelectionMode.None) return false;
            if (Mode == SelectionMode.Origin) Origin = Pending; else Destination = Pending;
            Mode = SelectionMode.None; Pending = null; Invalidate(); Changed?.Invoke(); return true;
        }
        public void Cancel() { Mode = SelectionMode.None; Pending = null; Invalidate(); Changed?.Invoke(); }
        public void SetPreference(ConnectorKind value) { if (Preference == value) return; Preference = value; Invalidate(); Changed?.Invoke(); }
        public bool BeginCalculation() { if (!CanNavigate) return false; Route = null; Error = null; Status = CalculationStatus.Calculating; Changed?.Invoke(); return true; }
        public void Finish(NavigationRoute route, string error)
        { Route = route; Error = error; Status = route == null ? CalculationStatus.Failed : CalculationStatus.Success; Changed?.Invoke(); }
        public void Clear() { Origin = Destination = Pending = null; Mode = SelectionMode.None; Invalidate(); Changed?.Invoke(); }
        private void Invalidate() { Route = null; Status = CalculationStatus.Idle; Error = null; Revision++; }
    }
}
