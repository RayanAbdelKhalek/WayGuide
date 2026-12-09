using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using WayGuide.Navigation;

namespace WayGuide.Tests.EditMode
{
    public sealed class NavigationLogicTests
    {
        [Test]
        public void FullCostBeatsNearestStairAndAllowsIntermediateFloors()
        {
            var edges = new List<RouteEdge> { new RouteEdge(0, 1, 1), new RouteEdge(1, 4, 90), new RouteEdge(0, 2, 6), new RouteEdge(2, 3, 8), new RouteEdge(3, 4, 4) };
            var route = Dijkstra.Solve(5, edges, new[] { 0 }, new[] { 4 });
            Assert.That(route.ConvertAll(e => e.To), Is.EqualTo(new[] { 2, 3, 4 }));
        }
        [Test]
        public void MultipleExitsAndEntrancesUseCompleteCosts()
        {
            var edges = new List<RouteEdge> { new RouteEdge(0, 2, 30), new RouteEdge(0, 3, 20), new RouteEdge(1, 2, 9), new RouteEdge(1, 3, 4) };
            var route = Dijkstra.Solve(4, edges, new[] { 0, 1 }, new[] { 2, 3 });
            Assert.That(route[0].From, Is.EqualTo(1)); Assert.That(route[0].To, Is.EqualTo(3));
        }
        [Test]
        public void EqualCostRoutesHaveStableTieBreakingIncludingZeroCostEdges()
        {
            var edges = new List<RouteEdge> { new RouteEdge(0, 1, 0), new RouteEdge(1, 0, 0), new RouteEdge(0, 2, 0), new RouteEdge(1, 3, 5), new RouteEdge(2, 3, 5) };
            for (int i = 0; i < 10; i++) Assert.That(Dijkstra.Solve(4, edges, new[] { 0 }, new[] { 3 })[0].To, Is.EqualTo(1));
        }
        [Test]
        public void DisconnectedGraphReturnsNoRoute()
        { Assert.That(Dijkstra.Solve(3, new[] { new RouteEdge(0, 1, 2) }, new[] { 0 }, new[] { 2 }), Is.Null); }
        [TestCase(-1f)] [TestCase(float.NaN)] [TestCase(float.PositiveInfinity)]
        public void InvalidCostsAreRejected(float cost)
        { Assert.Throws<ArgumentOutOfRangeException>(() => new RouteEdge(0, 1, cost)); }
        [Test]
        public void EdgeFilteringHonorsPreferenceAndCanFallback()
        {
            var edges = new[] { new RouteEdge(0, 1, 2), new RouteEdge(1, 2, 2), new RouteEdge(0, 2, 10) };
            Assert.That(Dijkstra.Solve(3, edges, new[] { 0 }, new[] { 2 }, e => e.Cost == 10)[0].Cost, Is.EqualTo(10));
            Assert.That(Dijkstra.Solve(3, edges, new[] { 0 }, new[] { 2 }, e => false), Is.Null);
            Assert.That(Dijkstra.Solve(3, edges, new[] { 0 }, new[] { 2 }).Count, Is.EqualTo(2));
        }
        [Test]
        public void SessionRequiresConfirmAndSeparateNavigateAndInvalidatesChanges()
        {
            var session = new NavigationSession();
            Assert.That(session.BeginCalculation(), Is.False);
            var start = new NavigationEndpoint(null, Vector3.zero); var end = new NavigationEndpoint(null, Vector3.one);
            session.Begin(SelectionMode.Origin); session.SetPending(start); Assert.That(session.Origin, Is.Null); session.Confirm();
            session.Begin(SelectionMode.Destination); session.SetPending(end); Assert.That(session.CanNavigate, Is.False); session.Confirm();
            Assert.That(session.Status, Is.EqualTo(CalculationStatus.Idle)); Assert.That(session.BeginCalculation(), Is.True);
            session.Finish(new NavigationRoute(new List<RouteNode>(), new List<RouteEdge>(), false), null);
            session.Begin(SelectionMode.Destination); Assert.That(session.Route, Is.Null); Assert.That(session.Origin, Is.SameAs(start));
            session.Cancel(); session.SetPreference(ConnectorKind.Elevator); Assert.That(session.Status, Is.EqualTo(CalculationStatus.Idle));
            session.BeginCalculation(); session.Finish(null, "Unreachable"); Assert.That(session.Route, Is.Null); Assert.That(session.Error, Is.EqualTo("Unreachable"));
            session.Clear(); Assert.That(session.Origin, Is.Null); Assert.That(session.Destination, Is.Null);
        }
        [Test]
        public void FloorCoordinatesSupportIndependentAlignmentAndMovingPresentation()
        {
            var root=new GameObject("AlignedFloor");
            try
            {
                var floor=root.AddComponent<WayGuide.Buildings.FloorPresentation>();
                var fixedRoot=new GameObject("Fixed").transform; fixedRoot.SetParent(root.transform);
                var visual=new GameObject("Visual").transform; visual.SetParent(root.transform);
                fixedRoot.SetPositionAndRotation(new Vector3(10,8,-12),Quaternion.Euler(0,37,0));
                visual.SetPositionAndRotation(new Vector3(-20,5,14),Quaternion.Euler(0,-24,0));
                var serialized=new UnityEditor.SerializedObject(floor);
                serialized.FindProperty("navigationRoot").objectReferenceValue=fixedRoot;
                serialized.FindProperty("presentationRoot").objectReferenceValue=visual; serialized.ApplyModifiedPropertiesWithoutUndo();
                var local=new Vector3(3,.1f,-4); var expected=fixedRoot.TransformPoint(local);
                Assert.That(Vector3.Distance(floor.VisualToNavigation(visual.TransformPoint(local)),expected),Is.LessThan(.0001f));
                visual.position+=new Vector3(100,50,20);visual.Rotate(Vector3.up,60);
                Assert.That(Vector3.Distance(floor.VisualToNavigation(visual.TransformPoint(local)),expected),Is.LessThan(.0001f));
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        [Test]
        public void MissingConnectorConfigurationIsRejected()
        {
            var go = new GameObject("Invalid connector");
            try { Assert.That(go.AddComponent<NavigationConnector>().Validate(), Is.Not.Null); }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
    }
}
