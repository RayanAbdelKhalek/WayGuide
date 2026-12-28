using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Data;
using WayGuide.Navigation;
using Object = UnityEngine.Object;
using static WayGuide.Editor.BuildingAuthoring;

namespace WayGuide.Editor
{
    public sealed partial class BuildingManager : EditorWindow
    {
        private enum Placement { None, Room, Entrance, Stop }
        private Placement placement;
        private Collider[] surfaces;
        private bool overlay, labels = true, anchors, entrances = true, boxes, stops, roots, bounds;
        private int scope = 1;

        private void BeginPlacement(Placement mode)
        {
            if (!floor || !floor.Floor || !floor.Floor.PresentationRoot) throw new InvalidOperationException("Set up the floor first.");
            surfaces = floor.Floor.PresentationRoot.GetComponentsInChildren<Collider>();
            if (surfaces.Length == 0) throw new InvalidOperationException("No visual colliders. Use floor-local coordinates or add a temporary model collider.");
            placement = mode;
            notice = "";
            SceneView.RepaintAll();
        }

        private void CancelPlacement()
        {
            placement = Placement.None;
            surfaces = null;
            SceneView.RepaintAll();
        }

        private void Visualization()
        {
            overlay = EditorGUILayout.Toggle("Scene overlays",overlay);
            if (!overlay) return;
            scope = EditorGUILayout.Popup("Scope",scope,new[]{"Building","Floor","POI"});
            labels = EditorGUILayout.Toggle("IDs, names, category tint",labels);
            anchors = EditorGUILayout.Toggle("Label anchors",anchors);
            entrances = EditorGUILayout.Toggle("Entrance validity",entrances);
            boxes = EditorGUILayout.Toggle("Collider bounds",boxes);
            stops = EditorGUILayout.Toggle("Connector approaches",stops);
            roots = EditorGUILayout.Toggle("Fixed and visual roots",roots);
            bounds = EditorGUILayout.Toggle("Floor bounds",bounds);
            if (GUI.changed) SceneView.RepaintAll();
        }

        private void SceneTools(SceneView scene)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !nav || !Directory || !view || view.Definition != building)
            { if (placement != Placement.None) CancelPlacement(); return; }
            if (Event.current.type == EventType.Repaint) DrawQueryBounds();
            if (overlay && Event.current.type == EventType.Repaint) DrawOverlay();
            if (placement == Placement.None) return;
            if (!floor || !floor.Floor || !floor.Floor.PresentationRoot) { CancelPlacement(); return; }
            Handles.BeginGUI();
            GUI.Box(new Rect(12,12,350,48), placement + " · " + floor.Floor.DisplayName + "\nClick a visual collider · Esc cancels");
            Handles.EndGUI();
            var e = Event.current;
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) { CancelPlacement(); e.Use(); Repaint(); return; }
            if (e.alt) return;
            if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            if (e.type != EventType.MouseDown || e.button != 0) return;
            e.Use();
            var visual = floor.Floor.PresentationRoot;
            var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            float nearest = float.PositiveInfinity;
            Vector3 point = default;
            // Direct collider tests bypass overlapping floors. Never use a global nearest hit.
            foreach (var c in surfaces)
                if (c && c.enabled && c.transform.IsChildOf(visual) && c.Raycast(ray,out var hit,nearest))
                { point = hit.point; nearest = hit.distance; }
            if (float.IsInfinity(nearest)) { scene.ShowNotification(new GUIContent("Missed selected floor")); return; }
            var mode = placement;
            CancelPlacement();
            try
            {
                var location = visual.InverseTransformPoint(point);
                if (mode == Placement.Room) CreateRoom(location);
                else if (mode == Placement.Entrance && Room && Room.Floor == floor) Locate(Entrance(Room,point));
                else if (mode == Placement.Stop && connector) Stop(connector,floor,location);
            }
            catch (Exception ex) { notice = ex.Message; }
            Repaint();
        }

        private void DrawOverlay()
        {
            using var state = new Handles.DrawingScope(Color.cyan);
            foreach (var f in nav.Floors)
            {
                if (!f || !f.Floor || !f.Floor.PresentationRoot || !f.Floor.NavigationRoot ||
                    (scope == 1 && f != floor) || (scope == 2 && (!Room || Room.Floor != f))) continue;
                var visual = f.Floor.PresentationRoot;
                if (roots)
                {
                    Handles.Label(visual.position,"Presentation · " + f.Floor.Id);
                    Handles.Label(f.Floor.NavigationRoot.position,"Fixed · " + f.Floor.Id);
                }
                if (bounds) Handles.DrawWireCube(f.Floor.WorldBounds.center,f.Floor.WorldBounds.size);
                foreach (var r in nav.Rooms)
                {
                    if (!r || r.Floor != f || (scope == 2 && r.Id != poiId)) continue;
                    var entry = Directory.Find(r.Id);
                    var anchor = new SerializedObject(r).FindProperty("labelAnchor").objectReferenceValue as Transform;
                    Vector3 centre = anchor ? anchor.position : r.transform.position;
                    Handles.color = entry?.category ? entry.category.color : Color.gray;
                    if (labels)
                    {
                        Handles.DrawSolidDisc(centre,Vector3.up,.18f);
                        Handles.Label(centre,entry?.code + " " + entry?.displayName + "\n" + r.Id);
                    }
                    if (anchors && anchor) Handles.DrawWireDisc(centre, Vector3.up,.4f);
                    if (boxes) foreach (var c in BuildingChecks.Colliders(r)) if (c) Handles.DrawWireCube(c.bounds.center,c.bounds.size);
                    if (entrances && r.Entrances != null) foreach (var t in r.Entrances)
                    {
                        if (!t) continue;
                        Handles.color = f.TrySample(f.VisualToLocal(t.position),out _) ? Color.green : Color.red;
                        Handles.DrawSolidDisc(t.position,Vector3.up,.15f);
                    }
                }
                if (stops) foreach (var c in nav.Connectors)
                    if (c && c.Stops != null) foreach (var stop in c.Stops)
                        if (stop?.floor == f && stop.approach) Handles.Label(visual.TransformPoint(stop.Local),c.name);
            }
        }
    }
}
