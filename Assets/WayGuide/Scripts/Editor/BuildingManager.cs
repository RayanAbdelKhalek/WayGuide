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
        private static readonly string[] Tabs = { "Building", "Floors", "Rooms & POIs", "Connectors", "Categories & Professors", "Import / Export", "Validation" };
        [SerializeField] private BuildingDefinition building;
        [SerializeField] private FloorNavigation floor;
        [SerializeField] private int tab;
        [SerializeField] private string poiId;
        private BuildingDefinition[] definitions;
        private PoiCategory[] categories;
        private CampusView campus;
        private BuildingView view;
        private BuildingNavigation nav;
        private NavigationConnector connector;
        private Vector2 scroll;
        private BuildingChecks checks;
        private string notice, issueFilter = "";
        private SelectableBuilding representation;
        private GameObject model;
        private string floorName = "New floor";
        private int level;
        private BuildingDirectory Directory => building ? building.directory : null;
        private Poi Entry => Directory ? Directory.Find(poiId) : null;
        private RoomLocation Room => nav && nav.Rooms.Count(r => r && r.Id == poiId) == 1 ? nav.Rooms.First(r => r && r.Id == poiId) : null;

        [MenuItem("Tools/WayGuide/Building Manager")]
        public static void Open() => GetWindow<BuildingManager>("Building Manager");

        private void OnEnable()
        {
            minSize = new Vector2(365, 320);
            Refresh();
            SceneView.duringSceneGui += SceneTools;
            Undo.undoRedoPerformed += Refresh;
            EditorSceneManager.sceneOpened += Opened;
            Selection.selectionChanged += CancelPlacement;
        }
        private void OnDisable()
        {
            SceneView.duringSceneGui -= SceneTools;
            Undo.undoRedoPerformed -= Refresh;
            EditorSceneManager.sceneOpened -= Opened;
            Selection.selectionChanged -= CancelPlacement;
            CancelPlacement();
        }
        private void Opened(Scene scene, OpenSceneMode mode) => Refresh();

        private static T[] Assets<T>() where T : Object => AssetDatabase.FindAssets("t:" + typeof(T).Name)
            .Select(g => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).Where(x => x).ToArray();

        private void Refresh()
        {
            notice = "";
            repairValue = "";
            CancelPlacement();
            plan = null;
            checks = null;
            definitions = Assets<BuildingDefinition>();
            categories = Assets<PoiCategory>();
            if (!building) building = definitions.FirstOrDefault(b => b.Supported) ?? definitions.FirstOrDefault();
            campus = Object.FindAnyObjectByType<CampusView>();
            view = Object.FindObjectsByType<BuildingView>().FirstOrDefault(v => v.Definition == building && building && v.gameObject.scene.path == building.ScenePath);
            nav = view ? view.GetComponent<BuildingNavigation>() : null;
            if (!nav || !nav.Floors.Contains(floor)) floor = nav ? nav.Floors.FirstOrDefault() : null;
            if (!nav || !nav.Connectors.Contains(connector)) connector = nav ? nav.Connectors.FirstOrDefault() : null;
            if (!Directory || Entry == null) poiId = Directory?.entries.FirstOrDefault()?.stableId;
            Repaint();
        }

        private static bool Button(string title, string tip = "") => GUILayout.Button(new GUIContent(title, tip), GUILayout.MinHeight(22));
        private static bool Confirm(string message) => EditorUtility.DisplayDialog("WayGuide", message, "Continue", "Cancel");
        private static void Help(string message) => EditorGUILayout.HelpBox(message, MessageType.Info);
        private static void Locate(Object target)
        {
            if (!target) return;
            Selection.activeObject = target is Component c ? c.gameObject : target;
            EditorGUIUtility.PingObject(target);
            if (!EditorUtility.IsPersistent(target)) SceneView.lastActiveSceneView?.FrameSelected();
        }
        private static void Fields(Object target, params string[] names)
        {
            if (!target) return;
            var data = new SerializedObject(target);
            foreach (string field in names) EditorGUILayout.PropertyField(data.FindProperty(field), true);
            data.ApplyModifiedProperties();
        }
        private static T Pick<T>(string label, T value, bool scene = true) where T : Object =>
            EditorGUILayout.ObjectField(label, value, typeof(T), scene) as T;

        private void OnGUI()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            { CancelPlacement(); Help("Authoring is available in Edit Mode after compilation."); return; }
            try
            {
                EditorGUILayout.BeginHorizontal();
                var choice = Pick("Building", building, false);
                if (Button("Refresh") || choice != building) { building = choice; Refresh(); }
                if (Button("Guide")) EditorUtility.OpenWithDefaultApp(System.IO.Path.GetFullPath("Docs/BuildingManagerGuide.md"));
                EditorGUILayout.EndHorizontal();
                if (nav && (view.Definition != building || view.gameObject.scene.path != building.ScenePath)) Refresh();
                if (nav)
                {
                    var next = Pick("Current floor", floor);
                    if (next != floor && nav.Floors.Contains(next)) { CancelPlacement(); floor = next; }
                }
                int selected = GUILayout.SelectionGrid(tab, Tabs, Mathf.Clamp((int)(position.width / 185),1,7));
                if (selected != tab) { tab = selected; scroll = Vector2.zero; CancelPlacement(); }
                if (placement != Placement.None && Button("Cancel placement · Esc")) CancelPlacement();
                if (!string.IsNullOrEmpty(notice)) EditorGUILayout.HelpBox(notice, MessageType.Warning);
                using var area = new EditorGUILayout.ScrollViewScope(scroll);
                scroll = area.scrollPosition;
                if (tab == 0) BuildingTab();
                else if (tab == 4) PeopleTab();
                else if (tab == 6) ValidationTab();
                else if (!nav || !Directory) Help("Assign a directory and open the matching building scene from Building. Refresh after changing bindings.");
                else if (tab == 1) FloorsTab();
                else if (tab == 2) RoomsTab();
                else if (tab == 3) ConnectorsTab();
                else CsvTab();
                if (nav) Visualization();
            }
            catch (ExitGUIException) { throw; }
            catch (Exception ex) { notice = ex.Message; GUIUtility.ExitGUI(); }
        }

        private T CreateAsset<T>(string name) where T : ScriptableObject
        {
            string path = EditorUtility.SaveFilePanelInProject("Create " + name, name, "asset", "Choose a new asset path.");
            if (string.IsNullOrEmpty(path)) return null;
            if (System.IO.File.Exists(path)) throw new InvalidOperationException("Choose a new file. Existing assets cannot be overwritten.");
            var asset = CreateInstance<T>();
            if (asset is BuildingDefinition b) { Set(b,"stableId",Id("building")); Set(b,"displayName",name); }
            if (asset is PoiCategory category) { category.stableId = Id("category"); category.displayName = name; }
            AssetDatabase.CreateAsset(asset,path);
            return asset;
        }

        private void BuildingTab()
        {
            foreach (var b in definitions)
                if (Button(b.DisplayName + " · " + b.Id)) { building = b; Refresh(); }
            if (Button("Create definition"))
            {
                var created = CreateAsset<BuildingDefinition>("Building");
                if (created) { building = created; Refresh(); }
            }
            if (!building) return;
            if (Button("Locate definition")) Locate(building);
            Fields(building,"displayName","english","turkish","aliases","supported","scenePath","directory");
            if (!Directory && Button("Create associated directory"))
            {
                var created = CreateAsset<BuildingDirectory>("Directory");
                if (created) Set(building,"directory",created);
            }
            if (Directory && Button("Locate directory")) Locate(Directory);
            if (building && !string.IsNullOrEmpty(building.ScenePath))
            {
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(building.ScenePath);
                var assigned = Pick("Scene asset",sceneAsset,false);
                if (assigned && assigned != sceneAsset) { Set(building,"scenePath",AssetDatabase.GetAssetPath(assigned)); Refresh(); }
            }
            if (Directory && string.IsNullOrEmpty(building.ScenePath) && Button("Create empty scene from approved shell"))
                CreateShell();
            if (Button("Open building additively")) OpenScene(building.ScenePath);
            if (Button("Open Campus additively")) OpenScene("Assets/WayGuide/Scenes/Campus.unity");
            if (campus)
            {
                foreach (var item in (campus.Buildings ?? Array.Empty<SelectableBuilding>()).Where(x => x && x.Definition == building))
                    if (Button("Frame campus representation")) Locate(item);
                representation = Pick("Campus binding", representation);
                if (representation && Button("Register binding")) Register(campus,representation,building);
            }
            if (Button("Validate building")) Validate(0);
            Repair(building,"stableId",building.Id);
        }

        private void CreateShell()
        {
            const string template = "Assets/WayGuide/Scenes/Building_Prototype.unity";
            string path = EditorUtility.SaveFilePanelInProject("New building scene","Building","unity","Choose a new scene file.");
            if (string.IsNullOrEmpty(path)) return;
            if (System.IO.File.Exists(path) || Directory.entries.Length != 0)
                throw new InvalidOperationException("Use an unused scene path and empty directory.");
            if (!Confirm("Copy the saved prototype UI, camera and services to a new scene? Remove all copied floors and connectors from that copy only. Save only the new scene.")) return;
            if (!AssetDatabase.CopyAsset(template,path)) throw new InvalidOperationException("Could not copy the template.");
            var scene = EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var shell = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<BuildingView>(true)).Single();
            var controller = shell.GetComponent<BuildingNavigation>();
            // Only strip children of this newly copied scene, never assets or the loaded source.
            var copies = shell.Floors.Cast<Component>().Concat(controller.Connectors).ToArray();
            if (copies.Any(c => !c || c.transform.parent != shell.transform || c.gameObject.scene != scene))
                throw new InvalidOperationException("Unexpected template layout. Inspect the new copy before proceeding.");
            foreach (var copy in copies) Object.DestroyImmediate(copy.gameObject);
            foreach (var target in new Component[]{shell,controller})
            {
                var data = new SerializedObject(target);
                foreach (string field in new[]{"floors","rooms","connectors"}) data.FindProperty(field)?.ClearArray();
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            Set(shell,"definition",building);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Save the new scene manually.");
            Set(building,"scenePath",path);
            Set(building,"supported",true);
            Refresh();
            GUIUtility.ExitGUI();
        }

        private void OpenScene(string path)
        {
            if (!SceneManager.GetSceneByPath(path).isLoaded) EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            Refresh();
            GUIUtility.ExitGUI();
        }

        private void FloorsTab()
        {
            Fields(view,"floorGap","scrollSensitivity","scrollInertia");
            foreach (var f in nav.Floors.Where(f => f && f.Floor).OrderByDescending(f => f.Floor.Level))
                if (Button(f.Floor.Level + " · " + f.Floor.DisplayName)) { floor = f; Locate(f); }
            floorName = EditorGUILayout.TextField("New floor name",floorName);
            level = EditorGUILayout.IntField("New level",level);
            if (Button("Add floor"))
            {
                floor = AddFloor(view,nav,level,floorName);
                Locate(floor);
                GUIUtility.ExitGUI();
            }
            if (!floor || !floor.Floor) return;
            var fdata = floor.Floor;
            EditorGUILayout.SelectableLabel(fdata.Id,GUILayout.Height(20));
            Fields(fdata,"displayName","level","presentationRoot","navigationRoot","modelRoot","labelAnchor","selectionColliders","calculateModelBounds","framingBounds");
            if (Button("Sync floor captions and labels") && Confirm("Update cached room captions and floor labels from all registered floors?")) SyncCaptions(view);
            Repair(fdata,"stableId",fdata.Id);
            model = Pick("New visual asset",model,false);
            if (model && Button("Assign FBX / prefab") && Confirm("Keep old geometry for alignment. Review bounds, colliders, entrances, connector stops and navigation geometry before rebaking."))
                Locate(ReplaceModel(fdata,model));
            if (Button("Frame model")) Locate(new SerializedObject(fdata).FindProperty("modelRoot").objectReferenceValue);
            if (Button("Inspect fixed root and surface")) Locate(fdata.NavigationRoot);
            Fields(floor,"surface","snappingTolerance","localQueryBounds");
            if (floor.Surface)
            {
                var surface = floor.Surface;
                int count = UnityEngine.AI.NavMesh.GetSettingsCount();
                var agents = Enumerable.Range(0,count).Select(i => UnityEngine.AI.NavMesh.GetSettingsByIndex(i)).ToArray();
                int oldIndex = Array.FindIndex(agents,a => a.agentTypeID == surface.agentTypeID);
                int agent = EditorGUILayout.Popup("Floor agent",oldIndex,agents.Select(a => UnityEngine.AI.NavMesh.GetSettingsNameFromID(a.agentTypeID)).ToArray());
                if (agent >= 0 && agent != oldIndex && Confirm("Change this floor agent? Rebake before use."))
                {
                    Undo.RecordObject(surface,"Assign floor agent");
                    surface.agentTypeID = agents[agent].agentTypeID;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(surface);
                }
                if (oldIndex >= 0)
                {
                    var a = agents[oldIndex];
                    Help($"Radius {a.agentRadius} m · height {a.agentHeight} m · step {a.agentClimb} m · slope {a.agentSlope}°");
                }
                Fields(surface,"m_CollectObjects","m_LayerMask","m_UseGeometry","m_OverrideVoxelSize","m_VoxelSize");
                Help("Set Agent Type and geometry on the surface. Window → AI → Navigation → Agents edits global radius, height, step and slope. Assign a unique type per floor.");
                if (Button("Open global agent settings")) EditorApplication.ExecuteMenuItem("Window/AI/Navigation");
                if (Button("Bake selected floor")) Bake(new[]{floor});
                if (Button("Bake all building floors")) Bake(nav.Floors);
            }
            if (Button("Validate floor")) Validate(1);
            if (Button("Unregister floor (keep objects)"))
            {
                if (Directory.entries.Any(p => p.floorId == fdata.Id) || nav.Rooms.Any(r => r && r.Floor == floor) ||
                    nav.Connectors.Any(c => c && c.Stops.Any(s => s.floor == floor))) throw new InvalidOperationException("Move dependent rooms and connector stops first.");
                if (Confirm("Remove both registrations and disable the floor? All objects and assets are retained."))
                {
                    Remove(view,"floors",Array.IndexOf(view.Floors,fdata));
                    Remove(nav,"floors",Array.IndexOf(nav.Floors,floor));
                    Undo.RecordObject(fdata.gameObject,"Disable floor");
                    fdata.gameObject.SetActive(false);
                    Refresh();
                    GUIUtility.ExitGUI();
                }
            }
        }

        private void Bake(FloorNavigation[] targets)
        {
            foreach (var f in targets)
            {
                string error = BuildingChecks.BakeProblem(f,nav);
                if (error != null) throw new InvalidOperationException(error);
            }
            if (!Confirm("Bake " + targets.Length + " floors? Creates new NavMesh assets and replaces surface references. Old bakes remain. Baking cannot reliably be undone.")) return;
            foreach (var f in targets)
            {
                var surface = f.Surface;
                var previous = surface.navMeshData;
                surface.BuildNavMesh();
                if (!surface.navMeshData || surface.navMeshData == previous)
                    throw new InvalidOperationException("Bake failed for " + f.name);
                AssetDatabase.CreateAsset(surface.navMeshData,AssetDatabase.GenerateUniqueAssetPath("Assets/WayGuide/Data/Navigation/FloorBake.asset"));
                EditorUtility.SetDirty(surface);
                EditorSceneManager.MarkSceneDirty(f.gameObject.scene);
            }
            Validate(0);
        }
    }
}
