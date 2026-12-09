using System;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WayGuide.Buildings;
using WayGuide.Camera;
using WayGuide.Data;

namespace WayGuide.Tests.EditMode
{
    public sealed class ExplorationMathTests
    {
        [TestCase(.45f, 1)] [TestCase(.45f, 3)] [TestCase(.45f, 7)]
        [TestCase(.5625f, 1)] [TestCase(.5625f, 3)] [TestCase(.5625f, 7)]
        [TestCase(.75f, 1)] [TestCase(.75f, 3)] [TestCase(.75f, 7)]
        public void PerspectiveLayoutSeparatesUnequalFloorsAcrossEntireScroll(float aspect, int count)
        {
            var bounds = new Bounds[count];
            for (int i = 0; i < count; i++) bounds[i] = new Bounds(new Vector3(i, 2, -i), new Vector3(14 + i * 2, 3, 10 + i * 3));
            var layout = OverviewLayout.Calculate(bounds, Quaternion.Euler(60, 0, 0), aspect, 45, .08f);
            Assert.That(layout.MaxScroll, Is.GreaterThanOrEqualTo(layout.MinScroll));
            for (int sample = 0; sample <= 10; sample++)
                for (int i = 1; i < count; i++)
                {
                    float scroll = Mathf.Lerp(layout.MinScroll, layout.MaxScroll, sample / 10f);
                    Assert.That(layout.Project(i, scroll).yMin - layout.Project(i - 1, scroll).yMax, Is.GreaterThanOrEqualTo(.079f));
                }
            Assert.That(layout.Project(0, layout.MinScroll).yMin, Is.GreaterThanOrEqualTo(.159f));
            Assert.That(layout.Project(count - 1, layout.MaxScroll).yMax, Is.LessThanOrEqualTo(.781f));
        }
        [Test]
        public void EmptyOverviewIsRejected() => Assert.Throws<ArgumentException>(() => OverviewLayout.Calculate(Array.Empty<Bounds>(), Quaternion.identity, .5f, 45, .1f));
        [Test]
        public void FocusClampsToRectangularBounds()
        { Assert.That(MapCamera.ClampFocus(new Vector3(100, 4, -100), new Rect(-10, -20, 20, 40)), Is.EqualTo(new Vector3(10, 4, -20))); }
        [Test]
        public void TapTravelTimePinchAndUiAreDistinguished()
        {
            var gesture = new GestureClassifier();
            gesture.Begin(Vector2.zero, 0, false); gesture.Move(Vector2.one * .002f, .01f); Assert.That(gesture.IsTap(.2f, .5f), Is.True);
            gesture.Move(Vector2.one * .02f, .01f); Assert.That(gesture.IsTap(.3f, .5f), Is.False);
            gesture.Begin(Vector2.zero, 0, false); gesture.Suppress(); Assert.That(gesture.IsTap(.2f, .5f), Is.False);
            gesture.Begin(Vector2.zero, 0, true); Assert.That(gesture.IsTap(.2f, .5f), Is.False);
            gesture.Begin(Vector2.zero, 0, false); Assert.That(gesture.IsTap(1, .5f), Is.False);
        }
        [Test]
        public void AuthoredBuildingDefinitionsAndFloorCoordinatesAreValid()
        {
            var supported = AssetDatabase.LoadAssetAtPath<BuildingDefinition>("Assets/WayGuide/Data/Buildings/Prototype.asset");
            var unsupported = AssetDatabase.LoadAssetAtPath<BuildingDefinition>("Assets/WayGuide/Data/Buildings/Library.asset");
            Assert.That(supported.IsValid && supported.Supported, Is.True);
            Assert.That(unsupported.IsValid && !unsupported.Supported, Is.True);
            Assert.That(supported.Id, Is.Not.EqualTo(unsupported.Id));
            var campus = EditorSceneManager.OpenPreviewScene("Assets/WayGuide/Scenes/Campus.unity");
            try
            {
                foreach (var root in campus.GetRootGameObjects()) foreach (var building in root.GetComponentsInChildren<WayGuide.Campus.SelectableBuilding>())
                    Assert.That(building.Definition != null && building.Definition.IsValid, Is.True, "Saved building definition reference");
            }
            finally { EditorSceneManager.ClosePreviewScene(campus); }
            var scene = EditorSceneManager.OpenPreviewScene("Assets/WayGuide/Scenes/Building_Prototype.unity");
            try
            {
                var ids = new System.Collections.Generic.HashSet<string>();
                int count = 0;
                foreach (var root in scene.GetRootGameObjects()) foreach (var floor in root.GetComponentsInChildren<FloorPresentation>())
                {
                    Assert.That(floor.IsValid, Is.True); Assert.That(ids.Add(floor.Id), Is.True); count++;
                    floor.Initialize(); var navigationPosition = floor.NavigationRoot.position;
                    var local = new Vector3(2, 0, 3);
                    var before = floor.VisualToNavigation(floor.PresentationRoot.TransformPoint(local));
                    floor.PresentationRoot.position += new Vector3(0, 100, -30);
                    Assert.That(floor.VisualToNavigation(floor.PresentationRoot.TransformPoint(local)), Is.EqualTo(before));
                    Assert.That(floor.NavigationRoot.position, Is.EqualTo(navigationPosition));
                }
                Assert.That(count, Is.EqualTo(3));
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
