using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using WayGuide.Buildings;
using WayGuide.Camera;
using WayGuide.Campus;
using WayGuide.Core;
using WayGuide.Data;
using WayGuide.UI;
using Object = UnityEngine.Object;

namespace WayGuide.Editor
{
    /// <summary>Explicit M1 authoring pass over the existing M0 scenes; refuses repeat application.</summary>
    public static class ExplorationSetup
    {
        private const string Root = "Assets/WayGuide/";
        private static TMP_FontAsset font;
        private static Material ground, wall, room, accent, alternate;
        private static int selectionLayer;
        private static readonly Color Burgundy = new Color32(134, 31, 65, 255);
        private static readonly Color Ink = new Color32(32, 33, 36, 255);

        public static void ImportAndCreate()
        {
            double deadline = EditorApplication.timeSinceStartup + 120;
            EditorApplication.CallbackFunction poll = null;
            poll = () =>
            {
                if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset") == null)
                {
                    if (EditorApplication.timeSinceStartup < deadline) return;
                    EditorApplication.update -= poll; Debug.LogError("TMP resource import timed out."); EditorApplication.Exit(1); return;
                }
                EditorApplication.update -= poll;
                try { Create(); EditorApplication.Exit(0); }
                catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
            };
            EditorApplication.update += poll;
            UnityEditor.AssetPackage.Package.Import(EditorApplication.applicationContentsPath +
                "/Resources/PackageManager/BuiltInPackages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage", false);
        }

        public static void Create()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run with the project closed in batch mode.");
            if (File.Exists(Root + "Data/Buildings/Prototype.asset")) throw new InvalidOperationException("M1 already authored; edit saved assets directly.");
            AssetDatabase.Refresh();
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (font == null) throw new InvalidOperationException("TMP Essentials font was not imported.");
            UnityEditor.VersionControlSettings.mode = "Visible Meta Files";
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("layers");
            selectionLayer = LayerMask.NameToLayer("WayGuideSelection");
            if (selectionLayer < 0)
            {
                for (int i = 8; i < 32; i++) if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
                { selectionLayer = i; layers.GetArrayElementAtIndex(i).stringValue = "WayGuideSelection"; break; }
                if (selectionLayer < 0) throw new InvalidOperationException("No free selection layer.");
                tags.ApplyModifiedPropertiesWithoutUndo();
            }
            ground = Material("Ground", new Color32(225, 230, 224, 255));
            wall = Material("Walls", new Color32(231, 220, 207, 255));
            room = Material("Rooms", new Color32(215, 224, 232, 255));
            accent = Material("Burgundy", Burgundy);
            alternate = Material("Unsupported", new Color32(139, 158, 169, 255));
            var supported = Definition("Prototype", "egitim-sarayi", "Eğitim Sarayı", true, Root + "Scenes/Building_Prototype.unity");
            var unsupported = Definition("Library", "campus-library", "Library", false, "");
            AuthorBootstrap();
            AuthorCampus(supported, unsupported);
            AuthorBuilding(supported);
            BindDefinitions();
            RefinePresentation();
            EditorSceneManager.OpenScene(Root + "Scenes/Bootstrap.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("WayGuide M1 editable scenes, materials, definitions and selector prefab saved.");
        }
        public static void BindDefinitions()
        {
            var campus = EditorSceneManager.OpenScene(Root + "Scenes/Campus.unity");
            foreach (var building in Object.FindObjectsByType<SelectableBuilding>())
            {
                string path = building.name == "Library" ? "Library" : "Prototype";
                Set(building, "definition", AssetDatabase.LoadAssetAtPath<BuildingDefinition>(Root + "Data/Buildings/" + path + ".asset"));
            }
            EditorSceneManager.MarkSceneDirty(campus); EditorSceneManager.SaveScene(campus);
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Building_Prototype.unity");
            Set(Object.FindAnyObjectByType<BuildingView>(), "definition", AssetDatabase.LoadAssetAtPath<BuildingDefinition>(Root + "Data/Buildings/Prototype.asset"));
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }
        public static void RefinePresentation()
        {
            var campus = EditorSceneManager.OpenScene(Root + "Scenes/Campus.unity");
            foreach (var building in Object.FindObjectsByType<SelectableBuilding>())
            {
                var label = building.GetComponentInChildren<TMP_Text>();
                label.fontSize = 14; label.color = Color.white;
                label.transform.localPosition = new Vector3(0, building.GetComponentInChildren<Collider>().bounds.max.y - building.transform.position.y + 3.5f, 0);
                EditorUtility.SetDirty(label);
            }
            EditorSceneManager.MarkSceneDirty(campus); EditorSceneManager.SaveScene(campus);
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Building_Prototype.unity");
            var view = Object.FindAnyObjectByType<BuildingView>();
            var hint = GameObject.Find("BuildingUI/SafeArea/OverviewHint").GetComponent<TMP_Text>();
            Set(view, "hint", hint);
            var safe = hint.transform.parent;
            if (safe.Find("HintBackground") == null)
            {
                var background = Panel("HintBackground", safe, new Vector2(.5f, 0), new Vector2(0, 65), new Vector2(690, 70), Color.white);
                background.raycastTarget = false; background.transform.SetSiblingIndex(hint.transform.GetSiblingIndex());
            }
            var selector = safe.Find("IndividualFloorControls/FloorSelector") as RectTransform;
            selector.sizeDelta = new Vector2(165, 285); selector.anchoredPosition = new Vector2(-100, 0);
            selector.GetComponentInChildren<VerticalLayoutGroup>(true).childControlWidth = true;
            foreach (var floor in Object.FindObjectsByType<FloorPresentation>())
            {
                var label = floor.LabelAnchor.GetComponent<TMP_Text>(); label.fontSize = 12; EditorUtility.SetDirty(label);
            }
            var prefab = PrefabUtility.LoadPrefabContents(Root + "Prefabs/UI/FloorSelectorEntry.prefab");
            prefab.GetComponentInChildren<TMP_Text>().fontSize = 23;
            PrefabUtility.SaveAsPrefabAsset(prefab, Root + "Prefabs/UI/FloorSelectorEntry.prefab"); PrefabUtility.UnloadPrefabContents(prefab);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
        }
        private static Material Material(string name, Color color)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = name; material.SetColor("_BaseColor", color); material.SetFloat("_Smoothness", .15f);
            AssetDatabase.CreateAsset(material, Root + "Art/Materials/" + name + ".mat"); return material;
        }
        private static BuildingDefinition Definition(string name, string id, string display, bool supported, string path)
        {
            var definition = ScriptableObject.CreateInstance<BuildingDefinition>();
            Set(definition, "stableId", id); Set(definition, "displayName", display); Set(definition, "supported", supported); Set(definition, "scenePath", path);
            AssetDatabase.CreateAsset(definition, Root + "Data/Buildings/" + name + ".asset"); return definition;
        }
        private static void AuthorBootstrap()
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Bootstrap.unity");
            var application = Object.FindAnyObjectByType<ApplicationBootstrap>();
            var flow = application.gameObject.AddComponent<SceneFlow>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvas = Canvas("PersistentUI", 100);
            var overlay = Panel("LoadingScreen", canvas.transform, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, Color.white);
            Stretch(overlay.rectTransform);
            var group = overlay.gameObject.AddComponent<CanvasGroup>(); group.alpha = 0; group.blocksRaycasts = false;
            Text("Brand", overlay.transform, "WayGuide", new Vector2(.5f, .5f), new Vector2(0, 40), new Vector2(500, 70), 48, Burgundy);
            var loading = Text("LoadingIndication", overlay.transform, "Opening building…", new Vector2(.5f, .5f), new Vector2(0, -30), new Vector2(600, 70), 28, Ink);
            var safe = Safe(canvas.transform);
            var error = Panel("TransitionError", safe, new Vector2(.5f, .5f), Vector2.zero, new Vector2(620, 250), Color.white);
            var errorText = Text("Message", error.transform, "Unable to open map", new Vector2(.5f, .5f), new Vector2(0, 30), new Vector2(560, 110), 28, Ink);
            var dismiss = Button("Dismiss", error.transform, "Dismiss", new Vector2(.5f, .5f), new Vector2(0, -75), new Vector2(220, 64));
            UnityEventTools.AddPersistentListener(dismiss.onClick, flow.DismissError); error.gameObject.SetActive(false);
            Set(flow, "loadingScreen", group); Set(flow, "loadingText", loading); Set(flow, "errorPanel", error.gameObject); Set(flow, "errorText", errorText);
            EditorSceneManager.SaveScene(scene);
        }
        private static void AuthorCampus(BuildingDefinition supported, BuildingDefinition unsupported)
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Campus.unity");
            var camera = Object.FindAnyObjectByType<UnityEngine.Camera>();
            var root = new GameObject("CampusExploration");
            var view = root.AddComponent<CampusView>(); var rig = camera.gameObject.AddComponent<MapCamera>();
            Set(rig, "viewCamera", camera); var gestures = root.AddComponent<PointerGestures>();
            Cube("CampusGround", root.transform, new Vector3(0, -.3f, 0), new Vector3(44, .6f, 34), ground);
            Cube("Walkway", root.transform, new Vector3(0, .03f, -8), new Vector3(40, .1f, 3), wall);
            var a = CampusBuilding(root.transform, supported, new Vector3(-10, 0, 2), new Vector3(13, 6, 12), accent, camera);
            var b = CampusBuilding(root.transform, unsupported, new Vector3(11, 0, 4), new Vector3(11, 4, 10), alternate, camera);
            var canvas = Canvas("CampusUI", 1); var safe = Safe(canvas.transform);
            Text("Brand", safe, "WayGuide", new Vector2(0, 1), new Vector2(180, -70), new Vector2(300, 70), 44, Burgundy);
            Text("Subtitle", safe, "CAMPUS EXPLORER", new Vector2(0, 1), new Vector2(195, -125), new Vector2(330, 45), 21, Ink);
            var reset = Button("ResetCamera", safe, "Reset view", new Vector2(1, 0), new Vector2(-140, 85), new Vector2(230, 76));
            UnityEventTools.AddPersistentListener(reset.onClick, view.ResetCamera);
            Text("Hint", safe, "Drag to explore · Scroll to zoom", new Vector2(.5f, 0), new Vector2(0, 170), new Vector2(650, 50), 24, Ink);
            var message = Panel("IndoorMapUnavailable", safe, new Vector2(.5f, 0), new Vector2(0, 320), new Vector2(640, 200), Color.white);
            Text("Message", message.transform, "Indoor map unavailable", new Vector2(.5f, .5f), new Vector2(0, 30), new Vector2(580, 70), 30, Ink);
            var dismiss = Button("Dismiss", message.transform, "Got it", new Vector2(.5f, .5f), new Vector2(0, -55), new Vector2(180, 62));
            UnityEventTools.AddPersistentListener(dismiss.onClick, view.DismissMessage); message.gameObject.SetActive(false);
            ConfigureView(view, rig, gestures, camera, canvas); Set(view, "unavailableMessage", message.gameObject);
            SetArray(view, "buildings", new Object[] { a, b }); Set(view, "selectionLayers", 1 << selectionLayer);
            EditorSceneManager.SaveScene(scene);
        }
        private static SelectableBuilding CampusBuilding(Transform parent, BuildingDefinition definition, Vector3 position, Vector3 size, Material material, UnityEngine.Camera camera)
        {
            var root = new GameObject(definition.DisplayName); root.transform.SetParent(parent); root.transform.position = position;
            var building = root.AddComponent<SelectableBuilding>();
            var body = Cube("Exterior", root.transform, Vector3.up * size.y * .5f, size, material); body.layer = selectionLayer;
            var ring = new GameObject("SelectionOutline"); ring.transform.SetParent(root.transform, false);
            for (int i = 0; i < 4; i++)
            {
                bool horizontal = i < 2;
                var bar = Cube("OutlineEdge", ring.transform,
                    new Vector3(horizontal ? 0 : (i == 2 ? -1 : 1) * (size.x / 2 + .3f), .1f,
                    horizontal ? (i == 0 ? -1 : 1) * (size.z / 2 + .3f) : 0),
                    horizontal ? new Vector3(size.x + 1, .2f, .25f) : new Vector3(.25f, .2f, size.z + 1), accent);
                Object.DestroyImmediate(bar.GetComponent<Collider>());
            }
            ring.SetActive(false);
            var label = WorldLabel("BuildingLabel", root.transform, definition.DisplayName, new Vector3(0, size.y + 2, 0), camera, 13);
            Set(building, "definition", definition); Set(building, "labelAnchor", label.transform); Set(building, "label", label);
            Set(building, "outline", ring); SetArray(building, "selectionColliders", new Object[] { body.GetComponent<Collider>() });
            SetArray(building, "tintedRenderers", new Object[] { body.GetComponent<Renderer>() }); return building;
        }
        private static void AuthorBuilding(BuildingDefinition definition)
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/Building_Prototype.unity");
            var camera = Object.FindAnyObjectByType<UnityEngine.Camera>();
            var root = new GameObject("BuildingExploration"); var view = root.AddComponent<BuildingView>();
            var rig = camera.gameObject.AddComponent<MapCamera>(); Set(rig, "viewCamera", camera);
            Set(rig, "minimumDistance", 6f); Set(rig, "maximumDistance", 120f); Set(rig, "mousePanSensitivity", .85f); Set(rig, "touchPanSensitivity", .85f);
            var gestures = root.AddComponent<PointerGestures>();
            var floors = new List<Object>();
            string[] names = { "Ground floor", "First floor", "Second floor" };
            for (int i = 0; i < 3; i++) floors.Add(Floor(root.transform, names[i], i, 22 - i * 3, 14 + i * 2, camera));
            var canvas = Canvas("BuildingUI", 1); var safe = Safe(canvas.transform);
            var back = Button("BackToCampus", safe, "Campus", new Vector2(0, 1), new Vector2(130, -70), new Vector2(210, 74));
            UnityEventTools.AddPersistentListener(back.onClick, view.BackToCampus);
            var title = Text("Title", safe, definition.DisplayName, new Vector2(.5f, 1), new Vector2(0, -155), new Vector2(680, 65), 32, Ink);
            Text("OverviewHint", safe, "Drag vertically · Tap a floor to explore", new Vector2(.5f, 0), new Vector2(0, 65), new Vector2(670, 50), 23, Ink);
            var controls = new GameObject("IndividualFloorControls", typeof(RectTransform)); controls.transform.SetParent(safe, false); Stretch((RectTransform)controls.transform);
            var all = Button("AllFloors", controls.transform, "All floors", new Vector2(0, 0), new Vector2(145, 145), new Vector2(240, 76));
            UnityEventTools.AddPersistentListener(all.onClick, view.ShowOverview);
            // Only the compact floor selector uses a UI ScrollRect; 3D overview is camera-space scrolling.
            var selector = Panel("FloorSelector", controls.transform, new Vector2(1, .5f), new Vector2(-125, 0), new Vector2(220, 450), new Color(1, 1, 1, .6f));
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D)); viewport.transform.SetParent(selector.transform, false); Stretch((RectTransform)viewport.transform);
            var content = new GameObject("Entries", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false); var contentRect = (RectTransform)content.transform;
            contentRect.anchorMin = new Vector2(0, 1); contentRect.anchorMax = Vector2.one; contentRect.pivot = new Vector2(.5f, 1); contentRect.sizeDelta = Vector2.zero;
            var layout = content.GetComponent<VerticalLayoutGroup>(); layout.spacing = 12; layout.padding = new RectOffset(8, 8, 8, 8); layout.childControlWidth = true; layout.childControlHeight = true; layout.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = selector.gameObject.AddComponent<ScrollRect>(); scroll.viewport = (RectTransform)viewport.transform; scroll.content = contentRect; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped;
            var entryButton = Button("FloorSelectorEntry", null, "Floor", new Vector2(.5f, .5f), Vector2.zero, new Vector2(200, 76));
            var element = entryButton.gameObject.AddComponent<LayoutElement>(); element.preferredHeight = 76;
            var entry = entryButton.gameObject.AddComponent<FloorSelectorEntry>(); Set(entry, "button", entryButton); Set(entry, "label", entryButton.GetComponentInChildren<TMP_Text>());
            var prefab = PrefabUtility.SaveAsPrefabAsset(entry.gameObject, Root + "Prefabs/UI/FloorSelectorEntry.prefab"); Object.DestroyImmediate(entry.gameObject);
            ConfigureView(view, rig, gestures, camera, canvas); Set(view, "definition", definition); SetArray(view, "floors", floors.ToArray());
            Set(view, "selectionLayers", 1 << selectionLayer); Set(view, "title", title); Set(view, "individualControls", controls);
            Set(view, "selectorContent", content.transform); Set(view, "selectorPrefab", prefab.GetComponent<FloorSelectorEntry>());
            controls.SetActive(false); EditorSceneManager.SaveScene(scene);
        }
        private static FloorPresentation Floor(Transform parent, string name, int level, float width, float depth, UnityEngine.Camera camera)
        {
            var floor = new GameObject(name); floor.transform.SetParent(parent, false); var component = floor.AddComponent<FloorPresentation>();
            var navigation = new GameObject("FixedNavigationSpace"); navigation.transform.SetParent(floor.transform, false); navigation.transform.localPosition = Vector3.up * level * 4;
            var presentation = new GameObject("Presentation"); presentation.transform.SetParent(floor.transform, false);
            var model = new GameObject("ReplaceableModel"); model.transform.SetParent(presentation.transform, false);
            var surface = Cube("FloorSurface", model.transform, new Vector3(0, -.15f, 0), new Vector3(width, .3f, depth), wall);
            surface.layer = selectionLayer;
            Cube("Corridor", model.transform, new Vector3(0, .02f, 0), new Vector3(width - 1, .08f, 3), ground);
            for (int side = -1; side <= 1; side += 2)
            {
                Cube("OuterWall", model.transform, new Vector3(0, .7f, side * depth / 2), new Vector3(width, 1.4f, .25f), wall);
                for (int r = 0; r < 3; r++)
                {
                    float x = -width / 2 + (r + .5f) * width / 3;
                    Cube("RoomSurface", model.transform, new Vector3(x, .05f, side * (depth / 4 + .7f)), new Vector3(width / 3 - .5f, .1f, depth / 2 - 2), r == level ? alternate : room);
                    Cube("DoorLeft", model.transform, new Vector3(x - width / 12 - .3f, .7f, side * 1.8f), new Vector3(width / 6 - .8f, 1.4f, .2f), wall);
                    Cube("DoorRight", model.transform, new Vector3(x + width / 12 + .3f, .7f, side * 1.8f), new Vector3(width / 6 - .8f, 1.4f, .2f), wall);
                    if (r > 0) Cube("Partition", model.transform, new Vector3(x - width / 6, .7f, side * (depth / 4 + .8f)), new Vector3(.2f, 1.4f, depth / 2 - 1.6f), wall);
                }
            }
            for (int stair = 0; stair < 5; stair++) Cube("StairPlaceholder", model.transform,
                new Vector3(width / 2 - 1.4f, .15f + stair * .15f, -1 + stair * .45f), new Vector3(1.7f, .3f, .45f), accent);
            var label = WorldLabel("FloorName", presentation.transform, name, new Vector3(0, .4f, -depth / 2 - 1), camera, 12);
            label.gameObject.layer = selectionLayer;
            var labelCollider = label.gameObject.AddComponent<BoxCollider>(); labelCollider.size = new Vector3(12, 1.6f, .3f);
            var colliders = model.GetComponentsInChildren<Collider>(); foreach (var collider in colliders) collider.gameObject.layer = selectionLayer;
            var allColliders = new List<Object>(colliders); allColliders.Add(labelCollider);
            Set(component, "stableId", "prototype-floor-" + level); Set(component, "displayName", name); Set(component, "level", level);
            Set(component, "navigationRoot", navigation.transform); Set(component, "presentationRoot", presentation.transform);
            Set(component, "modelRoot", model.transform); Set(component, "labelAnchor", label.transform); SetArray(component, "selectionColliders", allColliders.ToArray());
            return component;
        }
        private static void ConfigureView(ExplorationView view, MapCamera rig, PointerGestures gestures, UnityEngine.Camera camera, Canvas canvas)
        { Set(view, "cameraRig", rig); Set(view, "gestures", gestures); Set(view, "audioListener", camera.GetComponent<AudioListener>()); Set(view, "interfaceCanvas", canvas); }
        private static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); cube.name = name; cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position; cube.transform.localScale = size; cube.GetComponent<Renderer>().sharedMaterial = material; return cube;
        }
        private static TMP_Text WorldLabel(string name, Transform parent, string text, Vector3 position, UnityEngine.Camera camera, float width)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshPro)); go.transform.SetParent(parent, false); go.transform.localPosition = position;
            var label = go.GetComponent<TextMeshPro>(); label.font = font; label.text = text; label.fontSize = 9; label.color = Ink;
            label.alignment = TextAlignmentOptions.Center; label.rectTransform.sizeDelta = new Vector2(width, 2); label.textWrappingMode = TextWrappingModes.NoWrap;
            var billboard = go.AddComponent<BillboardLabel>(); Set(billboard, "viewCamera", camera); go.transform.rotation = Quaternion.Euler(60, 0, 0); return label;
        }
        private static Canvas Canvas(string name, int order)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = order;
            var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(720, 1280); scaler.matchWidthOrHeight = .5f; return canvas;
        }
        private static Transform Safe(Transform parent)
        { var go = new GameObject("SafeArea", typeof(RectTransform), typeof(WayGuide.UI.SafeArea)); go.transform.SetParent(parent, false); Stretch((RectTransform)go.transform); return go.transform; }
        private static Image Panel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image)); if (parent != null) go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, anchor, position, size); var image = go.GetComponent<Image>(); image.color = color;
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"); image.type = Image.Type.Sliced; return image;
        }
        private static Button Button(string name, Transform parent, string text, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var image = Panel(name, parent, anchor, position, size, Burgundy); var button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            var label = Text("Label", image.transform, text, new Vector2(.5f, .5f), Vector2.zero, size - new Vector2(20, 6), 27, Color.white); Stretch(label.rectTransform);
            return button;
        }
        private static TMP_Text Text(string name, Transform parent, string text, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false); Place((RectTransform)go.transform, anchor, position, size);
            var label = go.GetComponent<TextMeshProUGUI>(); label.font = font; label.text = text; label.fontSize = fontSize; label.color = color;
            label.alignment = TextAlignmentOptions.Center; label.raycastTarget = false; return label;
        }
        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        { rect.anchorMin = rect.anchorMax = anchor; rect.pivot = new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = size; }
        private static void Stretch(RectTransform rect)
        { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static void Set(Object target, string field, object value)
        {
            var serialized = new SerializedObject(target); var property = serialized.FindProperty(field);
            if (property == null) throw new ArgumentException(field + " missing on " + target.GetType().Name);
            if (value is Object obj) property.objectReferenceValue = obj;
            else if (value is string text) property.stringValue = text;
            else if (value is bool boolean) property.boolValue = boolean;
            else if (value is int integer) property.intValue = integer;
            else if (value is float number) property.floatValue = number;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void SetArray(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target); var property = serialized.FindProperty(field); property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
