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
        private string query = "", newName = "New room";
        private bool currentOnly, invalidOnly;
        private int visibility;
        private PoiCategory category;
        private Collider existing;
        private Mesh mesh;
        private Vector3 local;
        private Renderer boundsSource;

        private void RoomsTab()
        {
            query = EditorGUILayout.TextField("Name, code or professor", query);
            category = Pick("Category", category, false);
            currentOnly = EditorGUILayout.Toggle("Current floor only", currentOnly);
            invalidOnly = EditorGUILayout.Toggle("Flagged in last validation", invalidOnly);
            visibility = EditorGUILayout.Popup("Search status", visibility, new[] { "All", "Searchable", "Hidden or pending" });
            if (Button("Refresh validation flags")) RunChecks(0);
            foreach (var p in Directory.entries)
            {
                if (p == null || (category && category != p.category) || (currentOnly && (!floor || p.floorId != floor.Floor.Id))) continue;
                if (visibility != 0 && (p.searchable && !p.awaitingPlacement) != (visibility == 1)) continue;
                if (invalidOnly && checks?.Issues.Any(i => i.message.Contains(p.stableId)) != true) continue;
                if (query.Length > 0 && DestinationSearch.Normalize(JsonUtility.ToJson(p)).IndexOf(DestinationSearch.Normalize(query),StringComparison.Ordinal) < 0) continue;
                if (Button($"{p.floorName} · {p.code} {p.displayName}" + (p.awaitingPlacement ? " [pending]" : ""), p.stableId))
                {
                    CancelPlacement();
                    poiId = p.stableId;
                    if (Room) floor = Room.Floor;
                }
            }
            local = EditorGUILayout.Vector3Field("Floor-local position", local);
            newName = EditorGUILayout.TextField("New POI name",newName);
            if (floor && Button("Create POI · click in Scene")) BeginPlacement(Placement.Room);
            if (floor && Button("Create POI at local position")) CreateRoom(local);
            var entry = Entry;
            if (entry == null) { Help("Choose a unique entry. Inspect the directory for ambiguous IDs."); return; }
            int index = Array.IndexOf(Directory.entries,entry);
            var data = new SerializedObject(Directory);
            var item = data.FindProperty("entries").GetArrayElementAtIndex(index);
            EditorGUILayout.SelectableLabel(entry.stableId,GUILayout.Height(20));
            foreach (var field in new[]{"displayName","english","turkish","code","category","aliases","description","searchable"})
                EditorGUILayout.PropertyField(item.FindPropertyRelative(field),true);
            data.ApplyModifiedProperties();
            if (Button("Locate directory asset")) Locate(Directory);
            var room = Room;
            if (!room) { Help("Missing or duplicate physical binding. Resolve IDs before editing."); return; }
            if (Button("Frame physical binding")) Locate(room);
            Repair(room,"stableId",room.Id);
            if (floor && room.Floor != floor && Button("Move binding to current floor") &&
                Confirm("Reparent binding and mark pending. Review external colliders, label and entrances before activation."))
            {
                var oldLocal = room.transform.localPosition;
                Undo.SetTransformParent(room.transform,floor.Floor.PresentationRoot,"Move POI");
                Undo.RecordObject(room.transform,"Restore local position");
                room.transform.localPosition = oldLocal;
                Set(room,"floor",floor);
                Undo.RecordObject(Directory,"Move metadata");
                entry.floorId = floor.Floor.Id;
                entry.floorName = floor.Floor.DisplayName;
                entry.awaitingPlacement = true;
                EditorUtility.SetDirty(Directory);
            }
            Fields(room,"publiclyTraversable","labelAnchor","highlight");
            if (Button("Validate POI")) Validate(2);
            if (entry.awaitingPlacement && Button("Activate after validation"))
            {
                RunChecks(2);
                if (checks.Errors != 0 || nav.Resolve(entry.stableId) != room) { tab = 6; return; }
                if (Confirm("Confirm the physical position, collider ownership and entrances are correct."))
                {
                    Undo.RecordObject(Directory,"Activate POI");
                    entry.awaitingPlacement = false;
                    EditorUtility.SetDirty(Directory);
                    Undo.RecordObject(room.gameObject,"Name POI");
                    room.name = entry.displayName + " Binding";
                }
            }
            EditorGUILayout.LabelField("Entrances",EditorStyles.boldLabel);
            if (room.Entrances != null)
                for (int i = 0; i < room.Entrances.Length; i++)
                {
                    var point = room.Entrances[i];
                    if (point)
                    {
                        Fields(point.gameObject,"m_Name");
                        Fields(point,"m_LocalPosition");
                        if (Button("Frame entrance " + (i+1))) Locate(point);
                    }
                    if (Button("Remove entrance reference " + (i+1)) && Confirm("Detach reference and keep the transform?"))
                    { Remove(room,"entrances",i); GUIUtility.ExitGUI(); }
                }
            if (floor == room.Floor && floor)
            {
                if (Button("Place entrance in Scene")) BeginPlacement(Placement.Entrance);
                if (Button("Add entrance at floor-local position")) Locate(Entrance(room,floor.Floor.PresentationRoot.TransformPoint(local)));
                if (Button("Move binding to floor-local position") && Confirm("Move this binding and its child objects? Review external selection geometry and entrances."))
                {
                    Undo.RecordObject(room.transform,"Move room");
                    room.transform.position = floor.Floor.PresentationRoot.TransformPoint(local);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(room.transform);
                }
            }
            EditorGUILayout.LabelField("Selection geometry",EditorStyles.boldLabel);
            var colliders = BuildingChecks.Colliders(room);
            for (int i=0; i<colliders.Length; i++)
            {
                var c = colliders[i];
                if (c && Button("Frame " + c.name)) Locate(c);
                if (c is BoxCollider) Fields(c,"m_Center","m_Size");
                if (Button("Detach collider " + (i+1)) && Confirm("Keep geometry and remove this reference?"))
                { Remove(room,"selectionColliders",i); GUIUtility.ExitGUI(); }
            }
            existing = Pick("Existing collider", existing);
            if (existing && Button("Assign collider")) Append(room,"selectionColliders",existing);
            if (Button("Create box")) Locate(AddBox(room,room.transform,Vector3.one));
            boundsSource = Pick("Room renderer",boundsSource);
            if (boundsSource && Button("Fit box to renderer bounds","Conservative envelope only. Do not select a whole building mesh."))
            {
                var box = AddBox(room,room.transform,Vector3.one);
                var bounds = new Bounds(box.transform.InverseTransformPoint(boundsSource.bounds.center), Vector3.zero);
                for (int i=0;i<8;i++) bounds.Encapsulate(box.transform.InverseTransformPoint(Camera.MapCamera.BoundsCorner(boundsSource.bounds,i)));
                box.center = bounds.center;
                box.size = bounds.size;
                Locate(box);
            }
            mesh = Pick("Selection mesh",mesh,false);
            if (mesh && Button("Create mesh collider"))
            {
                var go = Child(room.transform,"Mesh selection");
                go.layer = LayerMask.NameToLayer("WayGuideSelection");
                var collider = Undo.AddComponent<MeshCollider>(go);
                collider.sharedMesh = mesh;
                Append(room,"selectionColliders",collider);
                Locate(go);
            }
            if (Button("Delete POI") && Confirm("Remove " + entry.stableId + " and its professor assignments? Disable and preserve the physical hierarchy and all external references."))
            {
                Undo.RecordObject(Directory,"Remove POI");
                Directory.entries = Directory.entries.Where(p => p != entry).ToArray();
                EditorUtility.SetDirty(Directory);
                Remove(nav,"rooms",Array.IndexOf(nav.Rooms,room));
                Undo.RecordObject(room.gameObject,"Archive POI");
                room.gameObject.SetActive(false);
                Refresh();
                GUIUtility.ExitGUI();
            }
        }

        private void CreateRoom(Vector3 position)
        {
            var p = new Poi { stableId = Id("poi"), floorId = floor.Floor.Id, floorName = floor.Floor.DisplayName,
                displayName = newName, category = category, aliases = Array.Empty<string>(), professors = Array.Empty<Professor>() };
            var room = AddRoom(view,nav,floor,p,position);
            poiId = p.stableId;
            Locate(room);
        }

        private void ConnectorsTab()
        {
            foreach (var c in nav.Connectors.Where(c => c))
                if (Button(c.name + " · " + c.Kind)) { CancelPlacement(); connector = c; Locate(c); }
            if (Button("New staircase")) connector = Connector(nav,ConnectorKind.Stairs);
            if (Button("New elevator")) connector = Connector(nav,ConnectorKind.Elevator);
            if (!connector) return;
            Fields(connector.gameObject,"m_Name");
            Fields(connector,"kind","available");
            Repair(connector,"stableId",connector.Id);
            Help("Stairs use explicit bidirectional links and measured walking metres. Elevators use absolute elevation differences between all stops.");
            local = EditorGUILayout.Vector3Field("Floor-local approach",local);
            if (floor && Button("Add current floor stop")) Stop(connector,floor,local);
            if (floor && Button("Place stop in Scene")) BeginPlacement(Placement.Stop);
            var data = new SerializedObject(connector);
            var stops = data.FindProperty("stops");
            for (int i = 0; i < stops.arraySize; i++)
            {
                EditorGUILayout.PropertyField(stops.GetArrayElementAtIndex(i),new GUIContent("Stop " + i),true);
                var point = connector.Stops[i]?.approach;
                if (point && Button("Frame stop " + i)) Locate(point);
                if (Button("Remove stop " + i) && Confirm("Detach stop, retain its transform and remove incident links?"))
                {
                    var links = data.FindProperty("stairConnections");
                    for (int j = links.arraySize-1;j>=0;j--)
                    {
                        var link = links.GetArrayElementAtIndex(j);
                        var a = link.FindPropertyRelative("fromStop");
                        var b = link.FindPropertyRelative("toStop");
                        if (a.intValue == i || b.intValue == i) { links.DeleteArrayElementAtIndex(j); continue; }
                        if (a.intValue > i) a.intValue--;
                        if (b.intValue > i) b.intValue--;
                    }
                    stops.DeleteArrayElementAtIndex(i);
                    data.ApplyModifiedProperties();
                    GUIUtility.ExitGUI();
                }
            }
            if (connector.Kind == ConnectorKind.Stairs)
            {
                var links = data.FindProperty("stairConnections");
                for (int i = 0;i<links.arraySize;i++)
                {
                    EditorGUILayout.PropertyField(links.GetArrayElementAtIndex(i),true);
                    if (Button("Remove link " + i) && Confirm("Remove this bidirectional connection?")) links.DeleteArrayElementAtIndex(i);
                }
                if (Button("Add stair link · enter measured length"))
                {
                    var link = links.GetArrayElementAtIndex(links.arraySize++);
                    link.FindPropertyRelative("fromStop").intValue = 0;
                    link.FindPropertyRelative("toStop").intValue = 1;
                    link.FindPropertyRelative("walkingLength").floatValue = 0;
                    link.isExpanded = true;
                }
            }
            data.ApplyModifiedProperties();
            if (Button("Validate network")) Validate(0);
            if (Button("Unregister connector") && Confirm("Keep connector and approaches but remove graph registration?"))
            { Remove(nav,"connectors",Array.IndexOf(nav.Connectors,connector)); Refresh(); }
        }
    }
}
