using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using TMPro;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Data;
using WayGuide.Navigation;
using Object = UnityEngine.Object;

namespace WayGuide.Editor
{
    /// <summary>Undo-aware edits to the same serialized references used by the player.</summary>
    public static class BuildingAuthoring
    {
        public static string Id(string kind) => kind + "-" + Guid.NewGuid().ToString("N");

        public static void Set(Object owner, string field, object value)
        {
            var data = new SerializedObject(owner);
            var p = data.FindProperty(field);
            if (value is string text) p.stringValue = text;
            else if (value is bool flag) p.boolValue = flag;
            else if (value is int number) p.intValue = number;
            else p.objectReferenceValue = (Object)value;
            data.ApplyModifiedProperties();
        }

        public static void Append(Object owner, string field, Object item)
        {
            var data = new SerializedObject(owner);
            var list = data.FindProperty(field);
            int index = list.arraySize++;
            list.GetArrayElementAtIndex(index).objectReferenceValue = item;
            data.ApplyModifiedProperties();
        }

        public static void Remove(Object owner, string field, int index)
        {
            var data = new SerializedObject(owner);
            var list = data.FindProperty(field);
            var item = list.GetArrayElementAtIndex(index);
            if (item.propertyType == SerializedPropertyType.ObjectReference) item.objectReferenceValue = null;
            list.DeleteArrayElementAtIndex(index);
            data.ApplyModifiedProperties();
        }

        public static GameObject Child(Transform parent, string name, Vector3 local = default)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, parent.gameObject.scene);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        public static void Register(CampusView campus, SelectableBuilding representation, BuildingDefinition building)
        {
            if (!representation || !campus || !building || representation.gameObject.scene != campus.gameObject.scene ||
                (representation.Definition && representation.Definition != building) ||
                campus.Buildings?.Any(b => b && (b == representation || b.Definition == building || (b.Definition && b.Definition.Id == building.Id))) == true)
                throw new InvalidOperationException("Choose an unused campus representation and unique building.");
            Set(representation, "definition", building);
            Append(campus, "buildings", representation);
        }

        private static Transform Label(Transform parent, BuildingView view, string text)
        {
            var go = Child(parent, "Label");
            var label = Undo.AddComponent<TextMeshPro>(go);
            label.text = text;
            label.fontSize = 5;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.black;
            label.rectTransform.sizeDelta = new Vector2(5, 1);
            if (view.CameraRig) Set(Undo.AddComponent<UI.BillboardLabel>(go), "viewCamera", view.CameraRig.Camera);
            return go.transform;
        }

        public static FloorNavigation AddFloor(BuildingView view, BuildingNavigation nav, int level, string name)
        {
            var go = Child(view.transform, name);
            var floor = Undo.AddComponent<FloorPresentation>(go);
            var physical = Undo.AddComponent<FloorNavigation>(go);
            var visual = Child(go.transform, "Presentation").transform;
            var fixedRoot = Child(go.transform, "FixedNavigationSpace").transform;
            Child(fixedRoot, "EditableNavigationGeometry");
            var surface = Undo.AddComponent<NavMeshSurface>(fixedRoot.gameObject);
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1 << 2;
            surface.agentTypeID = -1; // Explicit choice required before baking.
            Set(floor, "stableId", Id("floor"));
            Set(floor, "displayName", name);
            Set(floor, "level", level);
            Set(floor, "presentationRoot", visual);
            Set(floor, "navigationRoot", fixedRoot);
            var anchor = Label(visual, view, name);
            Set(floor, "labelAnchor", anchor);
            AddBox(floor, anchor, new Vector3(5, 1, .1f));
            Set(physical, "floor", floor);
            Set(physical, "surface", surface);
            Append(view, "floors", floor);
            Append(nav, "floors", physical);
            return physical;
        }

        public static Transform ReplaceModel(FloorPresentation floor, GameObject asset)
        {
            if (!PrefabUtility.IsPartOfPrefabAsset(asset)) throw new ArgumentException("Choose a prefab or imported FBX asset.");
            var model = (GameObject)PrefabUtility.InstantiatePrefab(asset, floor.PresentationRoot);
            Undo.RegisterCreatedObjectUndo(model, "Assign visual model");
            // Leave the previous model available for alignment and collider transfer.
            Set(floor, "modelRoot", model.transform);
            return model.transform;
        }

        public static BoxCollider AddBox(Object owner, Transform parent, Vector3 size)
        {
            var go = Child(parent, "Selection");
            go.layer = LayerMask.NameToLayer("WayGuideSelection");
            var box = Undo.AddComponent<BoxCollider>(go);
            box.size = size;
            Append(owner, "selectionColliders", box);
            return box;
        }

        public static RoomLocation AddRoom(BuildingView view, BuildingNavigation nav, FloorNavigation floor, Poi entry, Vector3 local)
        {
            var directory = view.Definition.directory;
            if (string.IsNullOrWhiteSpace(entry.stableId) || directory.entries.Any(e => e.stableId == entry.stableId) ||
                floor.Floor.Id != entry.floorId || !nav.Floors.Contains(floor)) throw new ArgumentException("Invalid floor or duplicate POI.");
            var go = Child(floor.Floor.PresentationRoot, "Pending " + entry.stableId, local);
            var room = Undo.AddComponent<RoomLocation>(go);
            Set(room, "stableId", entry.stableId);
            Set(room, "floor", floor);
            Set(room, "labelAnchor", Label(go.transform, view, entry.displayName));
            Append(nav, "rooms", room);
            Undo.RecordObject(directory, "Add POI metadata");
            entry.awaitingPlacement = true;
            directory.entries = directory.entries.Append(entry).ToArray();
            EditorUtility.SetDirty(directory);
            return room;
        }

        public static Transform Entrance(RoomLocation room, Vector3 world)
        {
            var point = Child(room.transform, "Entrance", room.transform.InverseTransformPoint(world)).transform;
            Append(room, "entrances", point);
            return point;
        }

        public static NavigationConnector Connector(BuildingNavigation nav, ConnectorKind kind)
        {
            var connector = Undo.AddComponent<NavigationConnector>(Child(nav.transform, kind.ToString()));
            Set(connector, "stableId", Id("connector"));
            Set(connector, "kind", (int)kind);
            Append(nav, "connectors", connector);
            return connector;
        }

        public static void Stop(NavigationConnector connector, FloorNavigation floor, Vector3 local)
        {
            if (connector.Stops?.Any(s => s.floor == floor) == true) throw new ArgumentException("This floor already has a stop.");
            var point = Child(floor.Floor.NavigationRoot, connector.name + " Approach", local);
            var data = new SerializedObject(connector);
            var stops = data.FindProperty("stops");
            var stop = stops.GetArrayElementAtIndex(stops.arraySize++);
            stop.FindPropertyRelative("floor").objectReferenceValue = floor;
            stop.FindPropertyRelative("approach").objectReferenceValue = point.transform;
            data.ApplyModifiedProperties();
        }

        public static void SyncCaptions(BuildingView view)
        {
            var directory = view.Definition.directory;
            var floors = view.Floors.ToDictionary(f => f.Id);
            Undo.RecordObject(directory, "Sync floor captions");
            foreach (var entry in directory.entries)
                if (floors.TryGetValue(entry.floorId, out var floor)) entry.floorName = floor.DisplayName;
            foreach (var floor in floors.Values)
                if (floor.LabelAnchor && floor.LabelAnchor.TryGetComponent<TMP_Text>(out var label))
                {
                    Undo.RecordObject(label, "Sync label");
                    label.text = floor.DisplayName;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(label);
                }
            EditorUtility.SetDirty(directory);
        }
    }
}
