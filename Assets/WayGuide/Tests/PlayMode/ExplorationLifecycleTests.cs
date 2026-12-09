using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using WayGuide.Buildings;
using WayGuide.Camera;
using WayGuide.Campus;
using WayGuide.Core;

namespace WayGuide.Tests.PlayMode
{
    public sealed class ExplorationLifecycleTests
    {
        private SceneFlow flow;
        private int oldFrameRate;
        private InputDevice simulatedDevice;
        private InputSettings.EditorInputBehaviorInPlayMode oldInputBehavior;
        private InputSettings.BackgroundBehavior oldBackgroundBehavior;
        [UnitySetUp]
        public IEnumerator Start()
        {
            oldFrameRate = Application.targetFrameRate;
            oldInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            oldBackgroundBehavior = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return WaitFor(() => SceneManager.GetActiveScene().name == "Campus");
            flow = Object.FindAnyObjectByType<SceneFlow>();
            yield return null;
        }
        private static IEnumerator WaitFor(System.Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 20;
            while (!condition() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(condition(), Is.True, "Timed out waiting for exploration state.");
        }
        private IEnumerator Enter()
        {
            var campus = (CampusView)flow.Current;
            campus.Select(campus.Buildings[0]); Assert.That(flow.Busy, Is.True);
            Assert.That(flow.Enter(campus.Buildings[0].Definition, Vector3.zero), Is.False, "Duplicate transition must be rejected.");
            yield return WaitFor(() => !flow.Busy);
        }
        [UnityTest]
        public IEnumerator MouseRaycastSelectsUnsupportedBuildingAndUiBlocksWorld()
        {
            var campus = (CampusView)flow.Current;
            var mouse = InputSystem.AddDevice<Mouse>(); simulatedDevice = mouse;
            var position = (Vector2)campus.CameraRig.Camera.WorldToScreenPoint(campus.Buildings[1].Focus + Vector3.up * 2);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }); yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left)); yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }); yield return null;
            Assert.That(campus.MessageVisible, Is.True);
            yield return null; Canvas.ForceUpdateCanvases();
            var dismiss = GameObject.Find("CampusUI/SafeArea/IndoorMapUnavailable/Dismiss").GetComponent<RectTransform>();
            var uiPosition = RectTransformUtility.WorldToScreenPoint(null, dismiss.position);
            Assert.That(campus.Gestures.IsOverUI(uiPosition), Is.True);
            int taps = 0; campus.Gestures.Tapped += _ => taps++;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = uiPosition }.WithButton(MouseButton.Left)); yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = uiPosition }); yield return null;
            Assert.That(taps, Is.Zero); Assert.That(flow.Busy, Is.False);
        }
        [UnityTest]
        public IEnumerator FloorNameRaycastAndSavedButtonsSwitchModes()
        {
            yield return Enter();
            var building = (BuildingView)flow.Current;
            var floor = building.Floors[building.Floors.Length - 1];
            var mouse = InputSystem.AddDevice<Mouse>(); simulatedDevice = mouse;
            var position = (Vector2)building.CameraRig.Camera.WorldToScreenPoint(floor.LabelAnchor.position);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }); yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left)); yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }); yield return null;
            Assert.That(building.SelectedFloor, Is.SameAs(floor));
            var entries = Object.FindObjectsByType<WayGuide.UI.FloorSelectorEntry>();
            Assert.That(entries.Length, Is.EqualTo(building.Floors.Length));
            entries[0].GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return null;
            Assert.That(building.IsOverview, Is.False);
            GameObject.Find("BuildingUI/SafeArea/IndividualFloorControls/AllFloors").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(building.IsOverview, Is.True);
        }
        [UnityTest]
        public IEnumerator InvalidDestinationIsRecoverableWithoutBlocking()
        {
            var invalid = ScriptableObject.CreateInstance<WayGuide.Data.BuildingDefinition>();
            JsonUtility.FromJsonOverwrite("{\"stableId\":\"invalid\",\"displayName\":\"Invalid\",\"supported\":true,\"scenePath\":\"Assets/Missing.unity\"}", invalid);
            Assert.That(flow.Enter(invalid, Vector3.zero), Is.False);
            Assert.That(flow.Busy, Is.False); Assert.That(flow.LastError, Is.Not.Empty);
            Assert.That(flow.Current.Gestures.enabled, Is.True);
            flow.DismissError(); Object.Destroy(invalid); yield return null;
        }
        [UnityTest]
        public IEnumerator SimulatedTouchPinchAndDragNeverProduceTap()
        {
            var touch = InputSystem.AddDevice<Touchscreen>(); simulatedDevice = touch;
            var gestures = flow.Current.Gestures;
            int taps = 0, zooms = 0, drags = 0;
            gestures.Tapped += _ => taps++; gestures.Zoomed += (_, __) => zooms++; gestures.Dragged += (_, __) => drags++;
            Vector2 a = new Vector2(Screen.width * .4f, Screen.height * .5f), b = new Vector2(Screen.width * .6f, Screen.height * .5f);
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Began, position = a }); yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = a + Vector2.up * 60 }); yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 2, phase = UnityEngine.InputSystem.TouchPhase.Began, position = b }); yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 2, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = b + Vector2.right * 60 }); yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 2, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = b + Vector2.right * 60 }); yield return null;
            InputSystem.QueueStateEvent(touch, new TouchState { touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = a + Vector2.up * 60 }); yield return null;
            Assert.That(drags, Is.GreaterThan(0), "One-finger drag"); Assert.That(zooms, Is.GreaterThan(0), "Two-finger pinch"); Assert.That(taps, Is.Zero);
        }
        [UnityTest]
        public IEnumerator ZoomPreservesCursorAnchorAndResetBlocksInput()
        {
            var campus = (CampusView)flow.Current; var rig = campus.CameraRig;
            var screen = new Vector2(Screen.width * .55f, Screen.height * .48f);
            var plane = new Plane(Vector3.up, rig.Capture().focus);
            var ray = rig.Camera.ScreenPointToRay(screen); Assert.That(plane.Raycast(ray, out float distance), Is.True); var before = ray.GetPoint(distance);
            rig.Zoom(screen, .15f);
            ray = rig.Camera.ScreenPointToRay(screen); plane.Raycast(ray, out distance);
            Assert.That(Vector3.Distance(before, ray.GetPoint(distance)), Is.LessThan(.001f));
            campus.ResetCamera(); Assert.That(campus.Gestures.enabled, Is.False);
            yield return WaitFor(() => campus.Gestures.enabled); Assert.That(rig.Animating, Is.False);
        }
        [UnityTest]
        public IEnumerator UnsupportedSelectionStaysOnCampusAndDismisses()
        {
            var campus = (CampusView)flow.Current; campus.Select(campus.Buildings[1]);
            yield return null;
            Assert.That(campus.MessageVisible, Is.True); Assert.That(flow.Busy, Is.False);
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Campus"));
            campus.DismissMessage(); Assert.That(campus.MessageVisible, Is.False);
        }
        [UnityTest]
        public IEnumerator FullExplorationRoundTripPreservesCampusCameraAndServices()
        {
            var initial = new CameraState(new Vector3(3, 4, -2), 42);
            flow.Current.CameraRig.Restore(initial);
            yield return Enter();
            var building = (BuildingView)flow.Current;
            Assert.That(building.IsOverview, Is.True);
            Assert.That(SceneManager.GetSceneByName("Campus").isLoaded, Is.False);
            Assert.That(SceneManager.GetSceneByName("Bootstrap").isLoaded, Is.True);
            for (int i = 1; i < building.Floors.Length; i++) Assert.That(building.Floors[i].Level, Is.GreaterThan(building.Floors[i - 1].Level));
            foreach (var floor in building.Floors)
            {
                building.SelectFloor(floor); yield return null;
                Assert.That(building.SelectedFloor, Is.SameAs(floor)); Assert.That(building.IsOverview, Is.False);
                foreach (var other in building.Floors) Assert.That(other.PresentationRoot.gameObject.activeSelf, Is.EqualTo(other == floor));
            }
            building.ShowOverview(); Assert.That(building.IsOverview, Is.True);
            building.SetScroll(float.NegativeInfinity); Assert.That(building.Scroll, Is.EqualTo(building.Layout.MinScroll));
            building.SetScroll(float.PositiveInfinity); Assert.That(building.Scroll, Is.EqualTo(building.Layout.MaxScroll));
            AssertSingleServices();
            Assert.That(flow.ReturnToCampus(), Is.True); Assert.That(flow.ReturnToCampus(), Is.False);
            yield return WaitFor(() => !flow.Busy);
            var restored = flow.Current.CameraRig.Capture();
            Assert.That(Vector3.Distance(restored.focus, initial.focus), Is.LessThan(.001f));
            Assert.That(restored.distance, Is.EqualTo(initial.distance).Within(.001f));
            AssertSingleServices();
        }
        [UnityTest]
        public IEnumerator PortraitOverviewGeometryDoesNotOverlapAndCapturesActualViews()
        {
            yield return Capture("campus", 720, 1280);
            yield return Enter();
            var building = (BuildingView)flow.Current;
            foreach (float aspect in new[] { .45f, .5625f, .75f })
            {
                building.CameraRig.Camera.aspect = aspect; yield return null;
                for (int step = 0; step < 3; step++)
                {
                    building.SetScroll(Mathf.Lerp(building.Layout.MinScroll, building.Layout.MaxScroll, step / 2f));
                    yield return null;
                    for (int i = 1; i < building.Floors.Length; i++)
                        Assert.That(Projected(building, i).yMin, Is.GreaterThan(Projected(building, i - 1).yMax));
                }
            }
            yield return Capture("overview_phone", 720, 1280);
            yield return Capture("overview_tablet", 900, 1200);
            building.SelectFloor(building.Floors[1]); yield return null;
            yield return Capture("individual_floor", 720, 1280);
        }
        private static Rect Projected(BuildingView building, int index)
        {
            var bounds = building.Floors[index].WorldBounds;
            float min = float.PositiveInfinity, max = float.NegativeInfinity;
            for (int c = 0; c < 8; c++)
            { float y = building.CameraRig.Camera.WorldToViewportPoint(MapCamera.BoundsCorner(bounds, c)).y; min = Mathf.Min(min, y); max = Mathf.Max(max, y); }
            return Rect.MinMaxRect(0, min, 1, max);
        }
        private static void AssertSingleServices()
        {
            Assert.That(Object.FindObjectsByType<EventSystem>().Length, Is.EqualTo(1));
            int cameras = 0, listeners = 0;
            foreach (var camera in Object.FindObjectsByType<UnityEngine.Camera>()) if (camera.enabled) cameras++;
            foreach (var listener in Object.FindObjectsByType<AudioListener>()) if (listener.enabled) listeners++;
            Assert.That(cameras, Is.EqualTo(1)); Assert.That(listeners, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<ApplicationBootstrap>().Length, Is.EqualTo(1));
        }
        private IEnumerator Capture(string name, int width, int height)
        {
            // Test-only offscreen capture of real scene models and UI; never used by the application overview.
            var camera = flow.Current.CameraRig.Camera;
            var target = new RenderTexture(width, height, 24);
            var oldTarget = camera.targetTexture; float oldAspect = camera.aspect;
            camera.targetTexture = target; camera.aspect = (float)width / height;
            var canvases = Object.FindObjectsByType<Canvas>();
            foreach (var canvas in canvases) { canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1; }
            if (flow.Current is CampusView) camera.GetComponent<MapCamera>().Frame(new Bounds(Vector3.zero, new Vector3(44, 8, 34)));
            yield return null; yield return null; Canvas.ForceUpdateCanvases();
            camera.Render(); var previous = RenderTexture.active; RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false); image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
            Directory.CreateDirectory("Logs/M1/Captures"); File.WriteAllBytes("Logs/M1/Captures/" + name + ".png", image.EncodeToPNG());
            RenderTexture.active = previous; camera.targetTexture = oldTarget; camera.aspect = oldAspect;
            foreach (var canvas in canvases) { canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.worldCamera = null; }
            Object.Destroy(image); Object.Destroy(target);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (simulatedDevice != null) { InputSystem.RemoveDevice(simulatedDevice); simulatedDevice = null; }
            InputSystem.settings.editorInputBehaviorInPlayMode = oldInputBehavior;
            InputSystem.settings.backgroundBehavior = oldBackgroundBehavior;
            var cleanup = SceneManager.CreateScene("M1TestCleanup"); SceneManager.SetActiveScene(cleanup);
            foreach (var name in new[] { "Campus", "Building_Prototype", "Bootstrap" })
            { var scene = SceneManager.GetSceneByName(name); if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene); }
            Application.targetFrameRate = oldFrameRate;
        }
    }
}
