using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Unity.AI.Navigation;
using WayGuide.Buildings;
using WayGuide.Navigation;
using Object = UnityEngine.Object;

namespace WayGuide.Editor
{
    /// <summary>One-time saved prototype authoring plus focused rebake/validation menus; never a runtime geometry generator.</summary>
    public static class NavigationSetup
    {
        private const string Root = "Assets/WayGuide/";
        private static TMP_FontAsset font;
        private static Material roomMaterial, highlightMaterial;
        [MenuItem("WayGuide/Navigation/Author M2 prototype once")]
        public static void Create()
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Building_Prototype.unity");
            if (Object.FindAnyObjectByType<BuildingNavigation>() != null) throw new InvalidOperationException("M2 exists; edit the saved scene or use rebake.");
            Directory.CreateDirectory(Root + "Data/Navigation"); Directory.CreateDirectory(Root + "Prefabs/Navigation"); AssetDatabase.Refresh();
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            roomMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Art/Materials/Rooms.mat");
            highlightMaterial = Material("DestinationHighlight", new Color(.95f, .65f, .08f));
            var route = new Material(Shader.Find("WayGuide/Route")); AssetDatabase.CreateAsset(route, Root + "Art/Materials/Route.mat");
            var origin = Marker("OriginMarker", Material("Origin", new Color(.02f, .65f, .36f)), PrimitiveType.Cylinder);
            var destination = Marker("DestinationMarker", Material("Destination", new Color(.95f, .55f, .05f)), PrimitiveType.Cube);
            var view = Object.FindAnyObjectByType<BuildingView>();
            var controller = view.gameObject.AddComponent<BuildingNavigation>(); var display = view.gameObject.AddComponent<RouteDisplay>();
            Set(display, "routeMaterial", route); Set(display, "originMarkerPrefab", origin); Set(display, "destinationMarkerPrefab", destination);
            var floors = view.Floors.OrderBy(f => f.Level).Select(AuthorFloor).ToArray();
            var rooms = floors.SelectMany(f => f.Floor.PresentationRoot.GetComponentsInChildren<RoomLocation>(true)).ToArray();
            var connectors = new NavigationConnector[3];
            for (int c = 0; c < 3; c++)
            {
                var go = new GameObject(c == 2 ? "Elevator" : "Staircase" + (c + 1)); go.transform.SetParent(view.transform, false);
                var connector = go.AddComponent<NavigationConnector>(); connectors[c] = connector;
                Set(connector, "stableId", "prototype-connector-" + c); Set(connector, "kind", c == 2 ? 1 : 0);
                var serialized = new SerializedObject(connector); var stops = serialized.FindProperty("stops"); stops.arraySize = floors.Length;
                for (int f = 0; f < floors.Length; f++)
                {
                    float width = 22 - floors[f].Floor.Level * 3;
                    var point = new GameObject(go.name + "Approach").transform; point.SetParent(floors[f].Floor.NavigationRoot, false);
                    point.localPosition = new Vector3(c == 2 ? 0 : (c == 0 ? -1 : 1) * (width / 2 - 3), .05f, 0);
                    var stop = stops.GetArrayElementAtIndex(f); stop.FindPropertyRelative("floor").objectReferenceValue = floors[f]; stop.FindPropertyRelative("approach").objectReferenceValue = point;
                    Label(go.name, floors[f].Floor.PresentationRoot, c == 2 ? "LIFT" : c == 0 ? "STAIRS A" : "STAIRS B", point.localPosition + new Vector3(0, .35f, .65f), view.CameraRig.Camera, 3, 5);
                }
                var links = serialized.FindProperty("stairConnections"); links.arraySize = c == 2 ? 0 : floors.Length - 1;
                for (int i = 0; i < links.arraySize; i++)
                { var link = links.GetArrayElementAtIndex(i); link.FindPropertyRelative("fromStop").intValue = i; link.FindPropertyRelative("toStop").intValue = i + 1; link.FindPropertyRelative("walkingLength").floatValue = c == 0 ? 8 : 10; }
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            Set(controller, "view", view); Set(controller, "display", display); Set(controller, "selectionLayers", 1 << LayerMask.NameToLayer("WayGuideSelection"));
            Array(controller, "floors", floors); Array(controller, "rooms", rooms); Array(controller, "connectors", connectors); Set(view, "navigation", controller);
            AuthorUI(controller);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            Debug.Log("M2 navigation prototype authored: three isolated baked floors, fifteen rooms, two stairs and one elevator.");
        }
        private static FloorNavigation AuthorFloor(FloorPresentation floor)
        {
            float width = 22 - floor.Level * 3, depth = 14 + floor.Level * 2;
            var nav = floor.gameObject.AddComponent<FloorNavigation>(); var surface = floor.NavigationRoot.gameObject.AddComponent<NavMeshSurface>();
            var settings = NavMesh.CreateSettings(); settings.agentRadius = .25f; settings.agentHeight = 1.8f; settings.agentClimb = .2f; settings.agentSlope = 40;
            // Agent geometry lives in project settings; use the serialized editor representation to persist configurable values.
            var project = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
            var agents = project.FindProperty("m_Settings");
            for (int i = 0; i < agents.arraySize; i++)
            {
                var agent = agents.GetArrayElementAtIndex(i); if (agent.FindPropertyRelative("agentTypeID").intValue != settings.agentTypeID) continue;
                project.FindProperty("m_SettingNames").GetArrayElementAtIndex(i).stringValue = "WayGuide " + floor.Id;
                agent.FindPropertyRelative("agentRadius").floatValue = settings.agentRadius; agent.FindPropertyRelative("agentHeight").floatValue = settings.agentHeight;
                agent.FindPropertyRelative("agentClimb").floatValue = settings.agentClimb; agent.FindPropertyRelative("agentSlope").floatValue = settings.agentSlope;
            }
            project.ApplyModifiedPropertiesWithoutUndo();
            surface.agentTypeID = settings.agentTypeID; surface.collectObjects = CollectObjects.Children; surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1 << 2; surface.overrideVoxelSize = true; surface.voxelSize = .05f;
            var geometry = new GameObject("EditableNavigationGeometry").transform; geometry.SetParent(floor.NavigationRoot, false);
            NavBox("PublicCorridor", geometry, new Vector3(0, -.1f, 0), new Vector3(width - 1, .2f, 3));
            // Lower-right room is a public hall; its doorway and interior intentionally participate in baking.
            float hallX = width / 3;
            NavBox("PublicHallDoor", geometry, new Vector3(hallX, -.1f, -1.9f), new Vector3(1.25f, .2f, 1.6f));
            NavBox("PublicHall", geometry, new Vector3(hallX, -.1f, -(depth / 4 + .7f)), new Vector3(width / 3 - .6f, .2f, depth / 2 - 2));
            Set(nav, "floor", floor); Set(nav, "surface", surface);
            surface.BuildNavMesh(); AssetDatabase.CreateAsset(surface.navMeshData, Root + "Data/Navigation/" + floor.Id + ".asset");
            var model = floor.PresentationRoot.Find("ReplaceableModel");
            var visibleRooms = model.GetComponentsInChildren<Transform>().Where(t => t.name == "RoomSurface").ToArray();
            string[] names = { "Classroom", "Office", "Public hall", "Laboratory", "Restroom" };
            for (int i = 0; i < 5; i++)
            {
                var visual = visibleRooms[i]; var binding = new GameObject(names[i] + "Binding").transform; binding.SetParent(floor.PresentationRoot, false);
                var room = binding.gameObject.AddComponent<RoomLocation>();
                Set(room, "stableId", floor.Id + "-room-" + i); Set(room, "displayName", names[i] + " " + floor.Level + (i + 1)); Set(room, "category", names[i]); Set(room, "floor", nav); Set(room, "publiclyTraversable", i == 2);
                Array(room, "selectionColliders", new Object[] { visual.GetComponent<Collider>() });
                // Room zero has two real door openings; replace only its corridor wall pieces.
                float x = visual.localPosition.x, side = Mathf.Sign(visual.localPosition.z);
                var entrances = new Transform[i == 0 ? 2 : 1];
                if (i == 0)
                {
                    foreach (var t in model.GetComponentsInChildren<Transform>().Where(t => (t.name == "DoorLeft" || t.name == "DoorRight") && Mathf.Abs(t.localPosition.z - side * 1.8f) < .1f && Mathf.Abs(t.localPosition.x - x) < width / 6).ToArray()) Object.DestroyImmediate(t.gameObject);
                    float edge = width / 6 - .15f;
                    Cube("TwoDoorOuterLeft", model, new Vector3(x - (edge + 1.75f) / 2, .7f, side * 1.8f), new Vector3(edge - 1.75f, 1.4f, .2f), roomMaterial);
                    Cube("TwoDoorMiddle", model, new Vector3(x, .7f, side * 1.8f), new Vector3(1.3f, 1.4f, .2f), roomMaterial);
                    Cube("TwoDoorOuterRight", model, new Vector3(x + (edge + 1.75f) / 2, .7f, side * 1.8f), new Vector3(edge - 1.75f, 1.4f, .2f), roomMaterial);
                }
                for (int e = 0; e < entrances.Length; e++)
                { entrances[e] = new GameObject("Entrance" + (e + 1)).transform; entrances[e].SetParent(binding, false); entrances[e].localPosition = new Vector3(x + (i == 0 ? (e == 0 ? -1.2f : 1.2f) : 0), .05f, side * 1.15f); }
                Array(room, "entrances", entrances);
                var label = Label("RoomLabel", binding, names[i] + " " + floor.Level + (i + 1), visual.localPosition + new Vector3(0, .22f, 0), Object.FindAnyObjectByType<BuildingView>().CameraRig.Camera, width / 3 - .7f, 6);
                Set(room, "labelAnchor", label.transform);
                var highlight = Cube("DestinationHighlight", binding, visual.localPosition + Vector3.up * .09f, new Vector3(visual.localScale.x, .04f, visual.localScale.z), highlightMaterial);
                Object.DestroyImmediate(highlight.GetComponent<Collider>()); highlight.SetActive(false); Set(room, "highlight", highlight);
            }
            return nav;
        }
        [MenuItem("WayGuide/Navigation/Rebake configured floors in open scene")]
        public static void Rebake()
        {
            // Update the existing asset's contents rather than replacing its GUID and breaking scene references.
            foreach (var floor in Object.FindObjectsByType<FloorNavigation>())
            {
                var old = floor.Surface.navMeshData; string path = AssetDatabase.GetAssetPath(old);
                floor.Surface.BuildNavMesh(); var fresh = floor.Surface.navMeshData;
                if (old != null && !string.IsNullOrEmpty(path)) { EditorUtility.CopySerialized(fresh, old); floor.Surface.RemoveData(); floor.Surface.navMeshData = old; floor.Surface.AddData(); Object.DestroyImmediate(fresh); EditorUtility.SetDirty(old); }
                else AssetDatabase.CreateAsset(fresh, AssetDatabase.GenerateUniqueAssetPath(Root + "Data/Navigation/" + floor.Floor.Id + ".asset"));
                EditorUtility.SetDirty(floor.Surface);
            }
            AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        }
        public static void Refine()
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Building_Prototype.unity");
            var material = AssetDatabase.LoadAssetAtPath<Material>(Root + "Art/Materials/Connector.mat");
            if (material == null) material = Material("Connector", new Color(.05f, .4f, .9f));
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/Navigation/ConnectorMarker.prefab");
            if (prefab == null) prefab = Marker("ConnectorMarker", material, PrimitiveType.Cylinder);
            Set(Object.FindAnyObjectByType<RouteDisplay>(), "connectorMarkerPrefab", prefab);
            var selector = GameObject.Find("BuildingUI/SafeArea/IndividualFloorControls/FloorSelector").GetComponent<RectTransform>();
            selector.anchorMin = selector.anchorMax = Vector2.one; selector.anchoredPosition = new Vector2(-100, -335);
            foreach (var floor in Object.FindObjectsByType<FloorPresentation>())
            {
                var colliders = floor.PresentationRoot.Find("ReplaceableModel").GetComponentsInChildren<Collider>().Cast<Object>().ToList();
                colliders.Add(floor.LabelAnchor.GetComponent<Collider>()); Array(floor, "selectionColliders", colliders.ToArray());
            }
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            var panel = GameObject.Find("BuildingUI/SafeArea/NavigationPanel").transform;
            if (panel.Find("MarkerLegend") == null) Text("MarkerLegend", panel, "<color=#009955>● Start</color>  <color=#D67B00>■ End</color>\nBlue: connector", new Vector2(226, -100), new Vector2(210, 56), 17);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        [MenuItem("WayGuide/Navigation/Validate open building")]
        public static void ValidateOpenBuilding()
        {
            var building = Object.FindAnyObjectByType<BuildingNavigation>();
            if (building == null) throw new InvalidOperationException("Open a configured building scene first.");
            string error = new RoutePlanner(building.Floors, building.Connectors).Validate();
            if (error != null) throw new InvalidOperationException(error);
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (var room in building.Rooms)
            {
                if (room == null || string.IsNullOrWhiteSpace(room.Id) || !ids.Add(room.Id) || room.Floor == null || !building.Floors.Contains(room.Floor) || room.Entrances == null || room.Entrances.Length == 0)
                    throw new InvalidOperationException("Missing room/floor/entrance or duplicate room ID.");
                foreach (var entrance in room.Entrances)
                    if (entrance == null || !room.Floor.TrySample(room.Floor.VisualToLocal(entrance.position), out _)) throw new InvalidOperationException("Invalid entrance on " + room.Id);
            }
            Debug.Log("Navigation validation passed for " + building.Floors.Length + " floors, " + building.Rooms.Length + " rooms and " + building.Connectors.Length + " connector systems.");
        }
        private static void AuthorUI(BuildingNavigation controller)
        {
            var safe = GameObject.Find("BuildingUI/SafeArea").transform;
            var panel = Rect("NavigationPanel", safe, new Vector2(.5f, 0), new Vector2(0, 170), new Vector2(690, 300));
            var background = panel.gameObject.AddComponent<Image>(); background.color = new Color(.97f, .97f, .98f, .97f);
            var status = Text("Status", panel, "Set your starting location.", new Vector2(0, 105), new Vector2(660, 75), 23); Set(controller, "status", status);
            Button("SetOrigin", panel, "Set start", new Vector2(-226, 35), controller.SetOrigin);
            Button("SetDestination", panel, "Destination", new Vector2(0, 35), controller.SetDestination);
            var confirm = Button("Confirm", panel, "Confirm", new Vector2(226, 35), controller.Confirm); Set(controller, "confirm", confirm);
            var cancel = Button("Cancel", panel, "Cancel", new Vector2(-226, -30), controller.Cancel); Set(controller, "cancel", cancel);
            var preference = Button("Preference", panel, "Use stairs", new Vector2(0, -30), controller.TogglePreference); Set(controller, "preference", preference); Set(controller, "preferenceLabel", preference.GetComponentInChildren<TMP_Text>());
            var navigate = Button("Navigate", panel, "Navigate", new Vector2(226, -30), controller.Navigate); Set(controller, "navigate", navigate);
            var style = Button("Style", panel, "Route: Solid", new Vector2(-226, -100), controller.NextStyle); Set(controller, "styleLabel", style.GetComponentInChildren<TMP_Text>());
            var animation = Button("Animation", panel, "Motion: off", new Vector2(0, -100), controller.ToggleAnimation); Set(controller, "animationLabel", animation.GetComponentInChildren<TMP_Text>());
            var all = safe.Find("IndividualFloorControls/AllFloors") as RectTransform; all.anchoredPosition = new Vector2(145, 370);
            safe.Find("HintBackground").gameObject.SetActive(false); safe.Find("OverviewHint").gameObject.SetActive(false);
            var selector = safe.Find("IndividualFloorControls/FloorSelector") as RectTransform; selector.anchoredPosition = new Vector2(-100, 60);
        }
        private static void NavBox(string name, Transform parent, Vector3 position, Vector3 size)
        { var go = new GameObject(name, typeof(BoxCollider)); go.layer = 2; go.transform.SetParent(parent, false); go.transform.localPosition = position; go.GetComponent<BoxCollider>().size = size; }
        private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 size, Material material)
        { var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = size; go.GetComponent<Renderer>().sharedMaterial = material; go.layer = LayerMask.NameToLayer("WayGuideSelection"); return go; }
        private static Material Material(string name, Color color)
        { var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetColor("_BaseColor", color); AssetDatabase.CreateAsset(mat, Root + "Art/Materials/" + name + ".mat"); return mat; }
        private static GameObject Marker(string name, Material material, PrimitiveType type)
        { var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.localScale = new Vector3(.65f, .16f, .65f); go.GetComponent<Renderer>().sharedMaterial = material; Object.DestroyImmediate(go.GetComponent<Collider>()); var prefab = PrefabUtility.SaveAsPrefabAsset(go, Root + "Prefabs/Navigation/" + name + ".prefab"); Object.DestroyImmediate(go); return prefab; }
        private static TMP_Text Label(string name, Transform parent, string value, Vector3 position, UnityEngine.Camera camera, float width, float size)
        { var go = new GameObject(name, typeof(TextMeshPro)); go.transform.SetParent(parent, false); go.transform.localPosition = position; var text = go.GetComponent<TextMeshPro>(); text.font = font; text.text = value; text.fontSize = size; text.color = new Color(.12f, .12f, .16f); text.alignment = TextAlignmentOptions.Center; text.rectTransform.sizeDelta = new Vector2(width, 1); text.textWrappingMode = TextWrappingModes.NoWrap; Set(go.AddComponent<WayGuide.UI.BillboardLabel>(), "viewCamera", camera); return text; }
        private static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        { var go = new GameObject(name, typeof(RectTransform)); var rect = (RectTransform)go.transform; rect.SetParent(parent, false); rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = pos; rect.sizeDelta = size; return rect; }
        private static TMP_Text Text(string name, Transform parent, string value, Vector2 pos, Vector2 size, float fontSize)
        { var rect = Rect(name, parent, new Vector2(.5f, .5f), pos, size); var text = rect.gameObject.AddComponent<TextMeshProUGUI>(); text.font = font; text.fontSize = fontSize; text.text = value; text.color = new Color(.12f, .12f, .13f); text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false; return text; }
        private static Button Button(string name, Transform parent, string value, Vector2 pos, UnityEngine.Events.UnityAction action)
        { var rect = Rect(name, parent, new Vector2(.5f, .5f), pos, new Vector2(210, 56)); var image = rect.gameObject.AddComponent<Image>(); image.color = new Color32(134, 31, 65, 255); var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image; var text = Text("Label", rect, value, Vector2.zero, new Vector2(204, 50), 22); text.color = Color.white; UnityEventTools.AddPersistentListener(button.onClick, action); return button; }
        private static void Set(Object target, string field, object value)
        { var so = new SerializedObject(target); var p = so.FindProperty(field); if (p == null) throw new ArgumentException(field); if (value is Object obj) p.objectReferenceValue = obj; else if (value is string s) p.stringValue = s; else if (value is int i) p.intValue = i; else if (value is bool b) p.boolValue = b; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Array(Object target, string field, Object[] values)
        { var so = new SerializedObject(target); var p = so.FindProperty(field); p.arraySize = values.Length; for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i]; so.ApplyModifiedPropertiesWithoutUndo(); }
    }
}
