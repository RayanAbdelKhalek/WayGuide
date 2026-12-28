using System.Linq;
using NUnit.Framework;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using WayGuide.Buildings;
using WayGuide.Editor;
using WayGuide.Navigation;
using static WayGuide.Editor.BuildingAuthoring;

namespace WayGuide.Tests.EditMode
{
    public sealed class QueryBoundsTests
    {
        private GameObject fixture;
        private BuildingNavigation nav;
        private BuildingView view;
        private FloorNavigation floor;
        private int group;

        [SetUp]
        public void Setup()
        {
            Undo.IncrementCurrentGroup();
            group = Undo.GetCurrentGroup();
            fixture = new GameObject("Query bounds fixture");
            view = fixture.AddComponent<BuildingView>();
            nav = fixture.AddComponent<BuildingNavigation>();
            floor = CreateFloor(0);
        }

        private FloorNavigation CreateFloor(int level)
        {
            var item = AddFloor(view, nav, level, "Test floor " + level);
            item.Surface.agentTypeID = NavMesh.GetSettingsByIndex(level).agentTypeID;
            return item;
        }

        [TearDown]
        public void Cleanup()
        {
            Undo.RevertAllDownToGroup(group);
            if (fixture) Object.DestroyImmediate(fixture);
        }

        private static BoxCollider Box(FloorNavigation owner, float x)
        {
            var go = Child(owner.Floor.NavigationRoot, "Corridor", new Vector3(x,0,0));
            go.layer = LayerMask.NameToLayer("Ignore Raycast");
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(4,1,2);
            return box;
        }

        private static Bounds Calculate(FloorNavigation item, Vector3 padding)
        {
            Physics.SyncTransforms();
            Assert.IsTrue(QueryBoundsAuthoring.TryCalculate(item, padding, out var value, out var error), error);
            return value;
        }

        [TestCase(0)]
        [TestCase(37)]
        public void LocalBoxSurvivesRegistrationAndPadding(int yaw)
        {
            floor.Floor.NavigationRoot.SetPositionAndRotation(new Vector3(80,7,-24),Quaternion.Euler(0,yaw,0));
            Box(floor,5).center = Vector3.up;
            var bounds = Calculate(floor,new Vector3(1,2,3));
            Assert.Less(Vector3.Distance(bounds.center,new Vector3(5,1,0)),.001f);
            Assert.Less(Vector3.Distance(bounds.size,new Vector3(6,5,8)),.001f);
        }

        [Test]
        public void OnlyEligibleSourcesContributeToEachFloor()
        {
            Box(floor,-5);
            Box(floor,5);
            Box(floor,100).gameObject.layer = LayerMask.NameToLayer("WayGuideSelection");
            Box(floor,110).isTrigger = true;
            Box(floor,120).enabled = false;
            Box(floor,130).gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            Box(floor,140).transform.SetParent(floor.Floor.PresentationRoot);
            var other = CreateFloor(1);
            Box(other,200);
            Assert.AreEqual(new Bounds(Vector3.zero,new Vector3(14,1,2)),Calculate(floor,Vector3.zero));
            Assert.AreEqual(200,Calculate(other,Vector3.zero).center.x);
        }

        [Test]
        public void EmptyFloorAndInvalidMaskCannotProposeChanges()
        {
            var before = QueryBoundsAuthoring.Read(floor);
            Assert.IsFalse(QueryBoundsAuthoring.TryCalculate(floor,Vector3.one,out _,out _));
            Box(floor,10);
            floor.Surface.layerMask = ~0;
            Assert.IsFalse(QueryBoundsAuthoring.TryCalculate(floor,Vector3.one,out _,out _));
            Assert.AreEqual(before,QueryBoundsAuthoring.Read(floor));
        }

        [Test]
        public void ValidationNamesOnlyOverflowingSourceWithoutWriting()
        {
            Box(floor,0);
            var outside = Box(floor,90);
            Physics.SyncTransforms();
            var before = EditorJsonUtility.ToJson(floor);
            int dirty = EditorUtility.GetDirtyCount(floor);
            var checks = new BuildingChecks();
            checks.Floor(floor,nav);
            var warning = checks.Issues.Single(i => i.message.Contains("outside Local Query Bounds"));
            Assert.AreSame(outside,warning.target);
            StringAssert.Contains(floor.Floor.DisplayName,warning.message);
            Assert.AreEqual(before,EditorJsonUtility.ToJson(floor));
            Assert.AreEqual(dirty,EditorUtility.GetDirtyCount(floor));
        }

        [Test]
        public void ConfirmedBoundsSupportUndoAndRedo()
        {
            Box(floor,55);
            var before = QueryBoundsAuthoring.Read(floor);
            var proposed = Calculate(floor,Vector3.one);
            Assert.AreEqual(before,QueryBoundsAuthoring.Read(floor));
            Undo.IncrementCurrentGroup();
            QueryBoundsAuthoring.Apply(floor,proposed);
            Undo.FlushUndoRecordObjects();
            Undo.PerformUndo();
            Assert.AreEqual(before,QueryBoundsAuthoring.Read(floor));
            Undo.PerformRedo();
            Assert.AreEqual(proposed,QueryBoundsAuthoring.Read(floor));
        }
    }
}
