using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using WayGuide.Buildings;
using WayGuide.Data;
using WayGuide.Navigation;
using Object = UnityEngine.Object;

namespace WayGuide.Editor
{
    /// <summary>Read-only checks run on request. Warnings describe unfinished work, errors prevent safe publication.</summary>
    public sealed class BuildingChecks
    {
        public readonly List<(MessageType severity, Object target, string message)> Issues = new();
        public void Error(Object target, string message) => Issues.Add((MessageType.Error, target, message));
        public void Warn(Object target, string message) => Issues.Add((MessageType.Warning, target, message));
        public int Errors => Issues.Count(i => i.severity == MessageType.Error);
        public int Warnings => Issues.Count(i => i.severity == MessageType.Warning);

        public void Definition(BuildingDefinition b, BuildingDefinition[] all)
        {
            if (!b || !b.IsValid || all.Count(x => x && x.Id == b.Id) != 1)
                Error(b, "Supply a unique building ID, name and supported scene path.");
            if (!b || !b.Supported) return;
            if (!b.directory) Error(b, "Assign a directory.");
            else
            {
                string problem = b.directory.ValidateMetadata();
                if (problem != null) Error(b.directory, problem);
                if (all.Any(x => x && x != b && x.directory == b.directory)) Error(b, "Directory is shared by buildings. Assign a separate asset.");
            }
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(b.ScenePath) ||
                !EditorBuildSettings.scenes.Any(s => s.enabled && s.path == b.ScenePath)) Error(b, "Add the building scene to enabled Build Profiles scenes.");
        }

        public static string BakeProblem(FloorNavigation f, BuildingNavigation nav)
        {
            if (!f || !f.Floor || !f.Surface || !f.Floor.NavigationRoot || !f.Floor.PresentationRoot ||
                f.Surface.transform != f.Floor.NavigationRoot || f.Floor.NavigationRoot.IsChildOf(f.Floor.PresentationRoot) ||
                f.Floor.PresentationRoot.IsChildOf(f.Floor.NavigationRoot)) return "Separate the fixed surface root from Presentation.";
            var surface = f.Surface;
            // Unity generates signed IDs. Negative values other than the invalid sentinel are legitimate.
            if (surface.agentTypeID == -1 || NavMesh.GetSettingsByID(surface.agentTypeID).agentTypeID != surface.agentTypeID)
                return "Assign a valid agent type.";
            if (nav.Floors.Any(other => other && other != f && other.Surface && other.Surface.agentTypeID == surface.agentTypeID) ||
                NavMeshSurface.activeSurfaces.Any(s => s != surface && s.agentTypeID == surface.agentTypeID))
                return "Duplicate agent type. Assign a unique floor agent.";
            if (surface.collectObjects != CollectObjects.Children || surface.useGeometry != NavMeshCollectGeometry.PhysicsColliders ||
                surface.layerMask.value != (1 << 2)) return "Collect child Physics Colliders on Ignore Raycast only.";
            if (!surface.GetComponentsInChildren<Collider>().Any(c => c.enabled && !c.isTrigger && c.gameObject.layer == 2))
                return "Add enabled navigation colliders under the fixed root.";
            return null;
        }

        public void Floor(FloorNavigation f, BuildingNavigation nav)
        {
            if (!f || !f.Floor) { Error(nav, "Missing floor registration."); return; }
            var floor = f.Floor;
            if (nav.Floors.Count(x => x && x.Floor && x.Floor.Id == floor.Id) != 1 || string.IsNullOrWhiteSpace(floor.Id))
                Error(f, "Assign a unique floor ID.");
            if (nav.Floors.Count(x => x && x.Floor && x.Floor.Level == floor.Level) != 1) Error(f, "Choose a unique Level.");
            var data = new SerializedObject(floor);
            var model = data.FindProperty("modelRoot").objectReferenceValue as Transform;
            if (!model || !model.GetComponentInChildren<Renderer>(true) || !floor.IsValid || !floor.LabelAnchor)
                Error(floor, "Check model, label, selection and separate roots.");
            var bounds = data.FindProperty("framingBounds").boundsValue;
            if (bounds.size.x <= 0 || bounds.size.z <= 0 || !float.IsFinite(bounds.size.sqrMagnitude)) Error(floor, "Correct framing bounds.");
            string issue = BakeProblem(f, nav);
            if (issue != null) { Error(f, issue); return; }
            QueryBoundsAuthoring.TryCalculate(f, Vector3.zero, out _, out _, this);
            if (!f.Ready)
            { Error(f, "Bake the active surface with its assigned agent."); return; }
            // Sample actual source geometry using the runtime floor filter, including floors without rooms.
            bool usable = f.Surface.GetComponentsInChildren<Collider>().Any(c => c.enabled && c.gameObject.layer == 2 &&
                f.TrySample(f.ToLocal(new Vector3(c.bounds.center.x, c.bounds.max.y, c.bounds.center.z)), out _));
            if (!usable) Error(f, "No walkable source centre sampled. Check geometry, agent clearance and query bounds, then rebake.");
        }

        public static Collider[] Colliders(RoomLocation room)
        {
            var list = new SerializedObject(room).FindProperty("selectionColliders");
            return Enumerable.Range(0, list.arraySize).Select(i => list.GetArrayElementAtIndex(i).objectReferenceValue as Collider).ToArray();
        }

        public void Room(Poi p, BuildingNavigation nav, BuildingDirectory directory)
        {
            if (p == null || directory.Find(p.stableId) == null) { Error(directory, "Missing or duplicate POI ID."); return; }
            string prefix = p.stableId + " · ";
            if (!p.category || string.IsNullOrWhiteSpace(p.category.stableId) || string.IsNullOrWhiteSpace(p.category.displayName) ||
                string.IsNullOrWhiteSpace(p.displayName)) Error(directory, prefix + "Assign a category and display name.");
            var matches = nav.Rooms.Where(r => r && r.Id == p.stableId).ToArray();
            if (matches.Length != 1) { Error(directory, prefix + "Provide exactly one physical binding."); return; }
            var room = matches[0];
            if (p.awaitingPlacement) Warn(room, prefix + "Pending placement. Complete and activate.");
            var f = room.Floor;
            if (!f || !nav.Floors.Contains(f) || !f.Floor || f.Floor.Id != p.floorId ||
                !f.Floor.PresentationRoot || !room.transform.IsChildOf(f.Floor.PresentationRoot))
            { Error(room, prefix + "Match directory and physical floor under Presentation."); return; }
            if (f.Floor.DisplayName != p.floorName) Warn(room, prefix + "Sync floor captions.");
            if (!room.gameObject.activeInHierarchy) Error(room, prefix + "Enable the room binding.");
            var colliders = Colliders(room);
            if (colliders.Length == 0) Error(room, prefix + "Add a selection collider.");
            foreach (var c in colliders)
            {
                if (!c || !c.enabled || !c.gameObject.activeInHierarchy || c.gameObject.layer != LayerMask.NameToLayer("WayGuideSelection") ||
                    !c.transform.IsChildOf(f.Floor.PresentationRoot) || c.bounds.size.sqrMagnitude == 0 || (c is MeshCollider mesh && !mesh.sharedMesh))
                    Error(room, prefix + "Assign enabled WayGuideSelection geometry on this floor.");
                else if (nav.Rooms.Any(r => r && r != room && r.Owns(c)) || colliders.Count(x => x == c) > 1)
                    Error(c, prefix + "Remove conflicting collider ownership.");
            }
            if (room.Entrances == null || room.Entrances.Length == 0) Error(room, prefix + "Add an entrance.");
            else foreach (var entrance in room.Entrances)
                if (!entrance || !entrance.IsChildOf(f.Floor.PresentationRoot) || !f.TrySample(f.VisualToLocal(entrance.position), out _))
                    Error(room, prefix + "Place entrance on this floor within snapping tolerance.");
        }

        public void Network(BuildingNavigation nav)
        {
            var floors = nav.Floors.Where(f => f).Distinct().ToArray();
            var reached = new HashSet<FloorNavigation>(floors.Take(1));
            var groups = new List<FloorNavigation[]>();
            var ids = new HashSet<string>();
            foreach (var c in nav.Connectors)
            {
                if (!c || string.IsNullOrWhiteSpace(c.Id) || !ids.Add(c.Id)) { Error(nav, "Missing or duplicate connector ID."); continue; }
                if (!c.Available) { Warn(c, "Disabled connector excluded from routes."); continue; }
                if (c.Stops == null || c.Stops.Any(s => s == null || !s.floor || !s.floor.Floor || !floors.Contains(s.floor) || !s.approach) ||
                    (c.Kind == ConnectorKind.Stairs && c.StairConnections?.Any(l => l == null) == true))
                { Error(c, "Assign all stop floors and approach transforms."); continue; }
                string issue = c.Validate();
                if (issue != null) { Error(c, issue); continue; }
                if (c.Kind == ConnectorKind.Stairs && c.StairConnections.GroupBy(l => (Math.Min(l.fromStop,l.toStop), Math.Max(l.fromStop,l.toStop))).Any(g => g.Count() > 1))
                    Error(c, "Remove duplicate bidirectional stair links.");
                if (c.Kind == ConnectorKind.Elevator && c.Stops.GroupBy(s => s.approach.position.y).Any(g => g.Count() > 1))
                    Error(c, "Elevator stops require distinct physical elevations.");
                groups.Add(c.Stops.Select(s => s.floor).ToArray());
            }
            for (int pass = 0; pass < floors.Length; pass++)
                foreach (var group in groups) if (group.Any(reached.Contains)) reached.UnionWith(group);
            if (reached.Count != floors.Length) Error(nav, "Disconnected floors. Connect reachable stops across all levels.");
        }

        public void Building(BuildingView view, BuildingNavigation nav)
        {
            var directory = view.Definition.directory;
            if (!directory) { Error(view, "Missing directory."); return; }
            if (view.Floors.Length == 0 || view.Floors.Length != nav.Floors.Length ||
                view.Floors.Any(f => !f || nav.Floors.Count(n => n && n.Floor == f) != 1)) Error(view, "Match both floor registration arrays.");
            foreach (var f in nav.Floors) Floor(f, nav);
            foreach (var r in nav.Rooms)
                if (!r || directory.Find(r.Id) == null) Error(nav, "Missing directory record for " + r?.Id);
            var people = new Dictionary<string,string>();
            foreach (var p in directory.entries)
            {
                Room(p, nav, directory);
                var assigned = new HashSet<string>();
                foreach (var person in p?.professors ?? Array.Empty<Professor>())
                {
                    if (person == null || string.IsNullOrWhiteSpace(person.displayName) || string.IsNullOrWhiteSpace(person.personId) || !assigned.Add(person.personId))
                    { Error(directory, "Fix professor name or duplicate/missing ID on " + p.stableId); continue; }
                    string value = JsonUtility.ToJson(person);
                    if (people.TryGetValue(person.personId, out string old) && old != value) Warn(directory, "Synchronize professor " + person.personId);
                    people[person.personId] = value;
                }
            }
            Network(nav);
            Issues.Add((MessageType.Info, view, $"{nav.Floors.Length} floors · {directory.entries.Length} POIs · {nav.Connectors.Length} connectors"));
        }
    }
}
