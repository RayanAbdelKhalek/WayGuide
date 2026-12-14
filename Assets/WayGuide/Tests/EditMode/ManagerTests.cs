using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Data;
using WayGuide.Editor;
using WayGuide.Navigation;
using Object = UnityEngine.Object;
using static WayGuide.Editor.BuildingAuthoring;

namespace WayGuide.Tests.EditMode
{
    public sealed class ManagerTests
    {
        private GameObject fixture;
        private BuildingView view;
        private BuildingNavigation nav;
        private BuildingDefinition definition;
        private BuildingDirectory directory;
        private PoiCategory[] categories;
        private int group;

        [SetUp]
        public void SetUp()
        {
            Undo.IncrementCurrentGroup();
            group = Undo.GetCurrentGroup();
            // The test runner owns an untitled scene. Keep every temporary object below one disposable root.
            var go = fixture = new GameObject("M4-" + Guid.NewGuid().ToString("N"));
            view = go.AddComponent<BuildingView>();
            nav = go.AddComponent<BuildingNavigation>();
            definition = ScriptableObject.CreateInstance<BuildingDefinition>();
            directory = ScriptableObject.CreateInstance<BuildingDirectory>();
            definition.directory = directory;
            Set(definition,"stableId","fixture");
            Set(definition,"displayName","Fixture");
            Set(view,"definition",definition);
            Set(nav,"view",view);
            categories = new[]{AssetDatabase.LoadAssetAtPath<PoiCategory>("Assets/WayGuide/Data/Categories/Classroom.asset")};
            foreach (string field in new[]{"rooms","connectors","floors"}) Empty(nav,field);
            Empty(view,"floors");
        }

        private static void Empty(Object target,string field)
        {
            var data = new SerializedObject(target);
            data.FindProperty(field).ClearArray();
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void Cleanup()
        {
            Undo.RevertAllDownToGroup(group);
            if (fixture) Object.DestroyImmediate(fixture);
            Object.DestroyImmediate(directory);
            Object.DestroyImmediate(definition);
        }

        [Test]
        public void CampusRegistrationAndUnsupportedMetadata()
        {
            var campus = Child(fixture.transform,"Campus").AddComponent<CampusView>();
            Empty(campus,"buildings");
            var binding = Child(fixture.transform,"Representation").AddComponent<SelectableBuilding>();
            Register(campus,binding,definition);
            Assert.That(campus.Buildings.Single().Definition.directory,Is.SameAs(directory));
            Assert.Throws<InvalidOperationException>(() => Register(campus,binding,definition));
            var checks = new BuildingChecks();
            definition.directory = null;
            checks.Definition(definition,new[]{definition});
            Assert.That(checks.Errors,Is.Zero);
            checks.Definition(definition,new[]{definition,definition});
            Assert.That(checks.Errors,Is.Positive);
        }

        private FloorNavigation Floor(int level = 0) => AddFloor(view,nav,level,"Level " + level);
        private Poi Entry(FloorNavigation f) => new Poi { stableId = Id("poi"), floorId = f.Floor.Id, floorName = f.Floor.DisplayName,
            displayName = "Demo", category = categories[0], professors = Array.Empty<Professor>(), aliases = Array.Empty<string>() };

        [Test]
        public void FourRealIsolatedSurfacesAndStairsOnly()
        {
            Assert.That(NavMesh.GetSettingsCount(),Is.GreaterThanOrEqualTo(4));
            var stairs = Connector(nav,ConnectorKind.Stairs);
            try
            {
                for (int i=0;i<4;i++)
                {
                    var f = Floor(i);
                    f.Floor.NavigationRoot.localPosition = Vector3.up * (4*i);
                    var box = Child(f.Floor.NavigationRoot,"Walk").AddComponent<BoxCollider>();
                    box.gameObject.layer = 2;
                    box.size = new Vector3(12,.2f,6);
                    box.center = Vector3.down * .1f;
                    f.Surface.agentTypeID = NavMesh.GetSettingsByIndex(i).agentTypeID;
                    Physics.SyncTransforms();
                    f.Surface.BuildNavMesh();
                    Assert.That(f.TryPath(Vector3.left,Vector3.right,out _,out _),Is.True);
                    Stop(stairs,f,Vector3.zero);
                }
                Assert.That(view.Floors.Select(f => f.Level),Is.EqualTo(new[]{0,1,2,3}));
                Assert.That(view.Floors.Select(f => f.Id).Distinct().Count(),Is.EqualTo(4));
                var so = new SerializedObject(stairs);
                var links = so.FindProperty("stairConnections");
                links.arraySize = 3;
                for (int i=0;i<3;i++)
                {
                    var link = links.GetArrayElementAtIndex(i);
                    link.FindPropertyRelative("fromStop").intValue = i;
                    link.FindPropertyRelative("toStop").intValue = i+1;
                    link.FindPropertyRelative("walkingLength").floatValue = 8;
                }
                so.ApplyModifiedProperties();
                var checks = new BuildingChecks();
                checks.Network(nav);
                Assert.That(checks.Errors,Is.Zero,string.Join(",",checks.Issues.Select(i => i.message)));
                var planner = new RoutePlanner(nav.Floors,nav.Connectors);
                Assert.That(planner.HasElevator,Is.False);
                NavigationRoute result = null;
                var work = planner.Calculate(new NavigationEndpoint(nav.Floors[0],Vector3.left),
                    new NavigationEndpoint(nav.Floors[3],Vector3.right),ConnectorKind.Stairs,(route,error) => result = route);
                while (work.MoveNext()) { }
                Assert.That(result.Edges.Count(e => e.Connector != null),Is.EqualTo(3));
                stairs.StairConnections[1].walkingLength = -1;
                Assert.That(stairs.Validate(),Is.Not.Null);
                nav.Floors[1].Surface.agentTypeID = nav.Floors[0].Surface.agentTypeID;
                Assert.That(BuildingChecks.BakeProblem(nav.Floors[1],nav),Does.Contain("Duplicate"));
            }
            finally
            {
                foreach (var f in nav.Floors)
                {
                    var bake = f.Surface.navMeshData;
                    f.Surface.RemoveData();
                    f.Surface.navMeshData = null;
                    if (bake && !EditorUtility.IsPersistent(bake)) Object.DestroyImmediate(bake);
                }
            }
        }

        [Test]
        public void DisconnectedAndMissingElevatorStop()
        {
            var first = Floor();
            Floor(1);
            var lift = Connector(nav,ConnectorKind.Elevator);
            Stop(lift,first,Vector3.zero);
            lift.Stops[0].approach = null;
            var checks = new BuildingChecks();
            checks.Network(nav);
            Assert.That(checks.Errors,Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void PhysicalEditsKeepIdentityAndRejectDuplicates()
        {
            var f = Floor();
            var p = Entry(f);
            var room = AddRoom(view,nav,f,p,Vector3.right);
            var key = room.Id;
            Entrance(room,Vector3.left);
            Entrance(room,Vector3.right);
            AddBox(room,room.transform,Vector3.one);
            AddBox(room,room.transform,Vector3.one);
            p.code = "Renamed";
            p.displayName = "New name";
            p.searchable = false;
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/WayGuide/Prefabs/Navigation/OriginMarker.prefab");
            ReplaceModel(f.Floor,asset);
            Assert.That(directory.Find(key),Is.SameAs(p));
            Assert.That(room.Entrances.Length,Is.EqualTo(2));
            Assert.That(BuildingChecks.Colliders(room).Length,Is.EqualTo(2));
            Assert.Throws<ArgumentException>(() => AddRoom(view,nav,f,p,Vector3.zero));
            Set(f.Floor,"displayName","Updated");
            SyncCaptions(view);
            Assert.That(p.floorName,Is.EqualTo("Updated"));
            p.floorId = "bad";
            var before = JsonUtility.ToJson(directory);
            var checks = new BuildingChecks();
            checks.Room(p,nav,directory);
            Assert.That(checks.Warnings,Is.Positive);
            Assert.That(checks.Errors,Is.Positive);
            Assert.That(JsonUtility.ToJson(directory),Is.EqualTo(before));
        }

        [Test]
        public void QuotedMultilineAndMalformedInput()
        {
            var fields = DirectoryCsv.Parse("\uFEFF\"Öğrenci, \"\"Şule\"\"\nİkinci\",,end\r\n").Single();
            Assert.That(fields,Is.EqualTo(new[]{"Öğrenci, \"Şule\"\nİkinci","","end"}));
            Assert.Throws<FormatException>(() => DirectoryCsv.Parse("\"unfinished").ToArray());
        }

        private string Csv(string floor,string id = "NEW") => DirectoryCsv.Header + "\nfixture," + id + "," + floor +
            ",A1,Derslik,,,classroom,one|two,abc~Çağla~Dr.~Ç|S,,true,false";

        [Test]
        public void PreviewApplyRoundTripAndPreserveUnmentioned()
        {
            var f = Floor();
            var retained = AddRoom(view,nav,f,Entry(f),Vector3.zero);
            var plan = DirectoryCsv.Preview(Csv(f.Floor.Id),view,nav,categories);
            Assert.That(plan.Valid,Is.True,string.Join(",",plan.Errors));
            Assert.That(nav.Rooms.Length,Is.EqualTo(1));
            DirectoryCsv.Apply(plan,view,nav,categories);
            var p = directory.entries.Last();
            Assert.That(p.awaitingPlacement,Is.True);
            Assert.That(p.professors.Single().displayName,Is.EqualTo("Çağla"));
            Set(definition,"supported",true);
            Set(definition,"scenePath","Example.unity");
            Assert.That(new DestinationSearch(new[]{definition},false).Find("Derslik"),Is.Empty);
            var binding = nav.Rooms.Last();
            p.description = "İstanbul, \"test\"\nnext";
            var export = DirectoryCsv.Export(definition,nav);
            Assert.That(DirectoryCsv.Preview(export,view,nav,categories).Count,Is.Zero);
            var update = DirectoryCsv.Preview(Csv(f.Floor.Id,p.stableId).Replace("Derslik","Changed"),view,nav,categories);
            DirectoryCsv.Apply(update,view,nav,categories);
            Assert.That(nav.Rooms.Last(),Is.SameAs(binding));
            Assert.That(nav.Rooms.First(),Is.SameAs(retained));
            Assert.That(directory.Find(binding.Id).displayName,Is.EqualTo("Changed"));
        }

        [Test]
        public void UndoRedoRestoresPairedImport()
        {
            var f = Floor();
            var plan = DirectoryCsv.Preview(Csv(f.Floor.Id),view,nav,categories);
            DirectoryCsv.Apply(plan,view,nav,categories);
            string key = nav.Rooms.Single().Id;
            Undo.FlushUndoRecordObjects();
            Undo.IncrementCurrentGroup();
            Undo.PerformUndo();
            Assert.That(directory.entries,Is.Empty);
            Assert.That(nav.Rooms,Is.Empty);
            Undo.PerformRedo();
            Assert.That(nav.Rooms.Single().Id,Is.EqualTo(key));
            Assert.That(directory.Find(key).awaitingPlacement,Is.True);
        }

        [TestCase("duplicate")]
        [TestCase("floor")]
        [TestCase("category")]
        [TestCase("building")]
        [TestCase("boolean")]
        public void InvalidBatchIsAtomic(string fault)
        {
            var f = Floor();
            string good = Csv(f.Floor.Id,"one");
            string row = good.Split('\n')[1];
            if (fault != "duplicate") row = row.Replace(",one,",",two,");
            if (fault == "floor") row = row.Replace(f.Floor.Id,"bad");
            if (fault == "category") row = row.Replace("classroom","bad");
            if (fault == "building") row = row.Replace("fixture","bad");
            if (fault == "boolean") row = row.Replace("true","bad");
            var plan = DirectoryCsv.Preview(good + "\n" + row,view,nav,categories);
            Assert.That(plan.Valid,Is.False);
            Assert.Throws<InvalidOperationException>(() => DirectoryCsv.Apply(plan,view,nav,categories));
            Assert.That(directory.entries,Is.Empty);
            Assert.That(nav.Rooms,Is.Empty);
        }
    }
}
