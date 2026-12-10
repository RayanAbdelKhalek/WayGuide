using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayGuide.Buildings;
using WayGuide.Camera;
using WayGuide.Campus;
using WayGuide.Core;
using WayGuide.Navigation;

namespace WayGuide.Tests.PlayMode
{
    public sealed class CameraRefinementTests
    {
        private SceneFlow flow;
        private BuildingView building;
        private InputDevice device;
        private int frameRate;
        private InputSettings.EditorInputBehaviorInPlayMode inputBehavior;
        private InputSettings.BackgroundBehavior backgroundBehavior;
        private InputSettings.ScrollDeltaBehavior scrollBehavior;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            frameRate = Application.targetFrameRate;
            inputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
            backgroundBehavior = InputSystem.settings.backgroundBehavior;
            scrollBehavior = InputSystem.settings.scrollDeltaBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.scrollDeltaBehavior = InputSettings.ScrollDeltaBehavior.UniformAcrossAllPlatforms;
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return Until(() => SceneManager.GetActiveScene().name == "Campus");
            flow = Object.FindAnyObjectByType<SceneFlow>();
            yield return null;
        }
        private IEnumerator EnterFloor()
        {
            var campus = (CampusView)flow.Current;
            campus.Select(campus.Buildings[0]);
            yield return Until(() => !flow.Busy);
            building = (BuildingView)flow.Current;
            building.SelectFloor(building.Floors[0]);
            JsonUtility.FromJsonOverwrite("{\"rotationSmoothing\":0}", building.CameraRig);
            yield return null;
        }
        private static IEnumerator Until(System.Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 20;
            while (!condition() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(condition(), Is.True, "Operation timed out");
        }
        private static Vector2 ScreenCenter => new Vector2(Screen.width * .45f, Screen.height * .55f);
        private static Vector3 Ground(UnityEngine.Camera camera, Vector2 screen, float height)
        {
            var ray = camera.ScreenPointToRay(screen);
            Assert.That(new Plane(Vector3.up, Vector3.up * height).Raycast(ray, out float distance), Is.True);
            return ray.GetPoint(distance);
        }
        [UnityTest]
        public IEnumerator OrbitWrapsAndPreservesFocusDistanceInclinationAndFixedFloors()
        {
            yield return EnterFloor();
            var rig = building.CameraRig;
            rig.Restore(new CameraState(new Vector3(1,0,2), 35, 350));
            var fixedMatrix = building.Floors[0].NavigationRoot.localToWorldMatrix;
            var visualMatrix = building.Floors[0].PresentationRoot.localToWorldMatrix;
            for (int step=0; step<8; step++) rig.Rotate(45);
            Assert.That(Mathf.DeltaAngle(rig.Capture().yaw,350), Is.EqualTo(0).Within(.001f));
            rig.Rotate(30);
            Assert.That(rig.Capture().yaw,Is.EqualTo(20).Within(.001f));
            Assert.That(rig.Capture().focus,Is.EqualTo(new Vector3(1,0,2)));
            Assert.That(rig.Capture().distance,Is.EqualTo(35));
            Assert.That(Vector3.Distance(rig.Camera.transform.position,rig.Capture().focus),Is.EqualTo(35).Within(.001f));
            Assert.That(rig.Camera.transform.eulerAngles.x,Is.EqualTo(rig.ViewingAngle).Within(.001f));
            Assert.That(Mathf.DeltaAngle(0,rig.Camera.transform.eulerAngles.z),Is.EqualTo(0).Within(.001f));
            Assert.That(building.Floors[0].NavigationRoot.localToWorldMatrix,Is.EqualTo(fixedMatrix));
            Assert.That(building.Floors[0].PresentationRoot.localToWorldMatrix,Is.EqualTo(visualMatrix));
            building.ShowOverview();
            Assert.That(Mathf.DeltaAngle(0,rig.Camera.transform.eulerAngles.y),Is.EqualTo(0).Within(.001f));
            building.SelectFloor(building.Floors[1]);
            Assert.That(rig.Capture().yaw,Is.EqualTo(0));
        }
        [UnityTest]
        public IEnumerator RotationIsBlockedOnCampusOverviewAndDuringInteractionLocks()
        {
            var rig=flow.Current.CameraRig; var initial=rig.Camera.transform.rotation;
            rig.Rotate(90); yield return null;
            Assert.That(rig.Camera.transform.rotation,Is.EqualTo(initial));
            yield return EnterFloor(); rig=building.CameraRig;
            building.ShowOverview(); initial=rig.Camera.transform.rotation; rig.Rotate(90); yield return null;
            Assert.That(rig.Camera.transform.rotation,Is.EqualTo(initial));
            building.SelectFloor(building.Floors[0]); building.SetInteraction(false);
            rig.Rotate(90); rig.ZoomWheel(ScreenCenter,1); rig.Pan(ScreenCenter,ScreenCenter+Vector2.right*20);
            Assert.That(rig.Capture().yaw,Is.Zero);
            building.SetInteraction(true); rig.Rotate(90); Assert.That(rig.Capture().yaw,Is.EqualTo(90));
            building.BackToCampus(); rig.Rotate(40); Assert.That(rig.Capture().yaw,Is.EqualTo(90));
            yield return Until(()=>!flow.Busy);
        }
        [UnityTest]
        public IEnumerator RightMouseDragOnlyRotatesAndUiStartsAreBlocked()
        {
            yield return EnterFloor();
            var mouse=InputSystem.AddDevice<Mouse>();device=mouse;
            var navigation=building.GetComponent<BuildingNavigation>(); var floor=navigation.Floors[0];
            navigation.SetOrigin();navigation.SelectPosition(floor,floor.Floor.PresentationRoot.TransformPoint(Vector3.zero));
            var start=navigation.Session.Pending.Local; var before=building.CameraRig.Capture(); int taps=0,drags=0,presses=0;
            building.Gestures.Tapped+=_=>taps++;building.Gestures.Dragged+=(_,__)=>drags++;building.Gestures.Pressed+=_=>presses++;
            var position=ScreenCenter;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position}.WithButton(MouseButton.Right));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position+Vector2.right*Screen.width*.2f}.WithButton(MouseButton.Right));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return null;yield return null;
            Assert.That(building.CameraRig.Capture().yaw,Is.EqualTo(36).Within(.01f));
            Assert.That(building.CameraRig.Capture().focus,Is.EqualTo(before.focus));Assert.That(navigation.Session.Pending.Local,Is.EqualTo(start));
            Assert.That(taps+drags+presses,Is.Zero);
            Canvas.ForceUpdateCanvases();
            var ui=GameObject.Find("BuildingUI/SafeArea/BackToCampus").transform;
            position=RectTransformUtility.WorldToScreenPoint(null,ui.position);float yaw=building.CameraRig.Capture().yaw;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position}.WithButton(MouseButton.Right));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position+Vector2.right*100}.WithButton(MouseButton.Right));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return null;
            Assert.That(building.CameraRig.Capture().yaw,Is.EqualTo(yaw));
        }
        private void Touch(Touchscreen screen,int id,UnityEngine.InputSystem.TouchPhase phase,Vector2 position)
        { InputSystem.QueueStateEvent(screen,new TouchState{touchId=id,phase=phase,position=position}); }
        [UnityTest]
        public IEnumerator SimultaneousPinchTwistWrapAndFingerChangesHaveNoJumps()
        {
            yield return EnterFloor();
            var touch=InputSystem.AddDevice<Touchscreen>();device=touch; var center=ScreenCenter;
            Vector2 a=center+new Vector2(-70,2), b=center-new Vector2(-70,2);
            Touch(touch,20,UnityEngine.InputSystem.TouchPhase.Began,a);yield return null;
            Touch(touch,10,UnityEngine.InputSystem.TouchPhase.Began,b);yield return null;
            float distance=building.CameraRig.Capture().distance;
            Assert.That(building.CameraRig.Capture().yaw,Is.Zero,"Adding a second finger only establishes a baseline");
            // Pair IDs deliberately differ from creation order. Across +/-180, the turn is small, not a full revolution.
            a=center+new Vector2(-90,-2);b=center-new Vector2(-90,-2);
            Touch(touch,20,UnityEngine.InputSystem.TouchPhase.Moved,a);Touch(touch,10,UnityEngine.InputSystem.TouchPhase.Moved,b);yield return null;
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(0,building.CameraRig.Capture().yaw)),Is.LessThan(5));
            a=center+new Vector2(-100,-50);b=center-new Vector2(-100,-50);
            Touch(touch,20,UnityEngine.InputSystem.TouchPhase.Moved,a);Touch(touch,10,UnityEngine.InputSystem.TouchPhase.Moved,b);yield return null;
            Assert.That(building.CameraRig.Capture().distance,Is.LessThan(distance));
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(0,building.CameraRig.Capture().yaw)),Is.GreaterThan(15));
            var state=building.CameraRig.Capture();
            Touch(touch,20,UnityEngine.InputSystem.TouchPhase.Ended,a);yield return null;
            Assert.That(building.CameraRig.Capture().focus,Is.EqualTo(state.focus));
            Touch(touch,30,UnityEngine.InputSystem.TouchPhase.Began,a);yield return null;
            Assert.That(building.CameraRig.Capture().yaw,Is.EqualTo(state.yaw));
            building.Gestures.Cancel();
            Touch(touch,30,UnityEngine.InputSystem.TouchPhase.Moved,a+Vector2.up*30);yield return null;
            Assert.That(building.CameraRig.Capture().yaw,Is.EqualTo(state.yaw));
            Touch(touch,10,UnityEngine.InputSystem.TouchPhase.Ended,b);Touch(touch,30,UnityEngine.InputSystem.TouchPhase.Ended,a);yield return null;
        }
        [UnityTest]
        public IEnumerator WheelUnitsSensitivityLimitsAndRotatedCursorAnchorAreCorrect()
        {
            yield return EnterFloor();var rig=building.CameraRig;rig.Rotate(90);
            var mouse=InputSystem.AddDevice<Mouse>();device=mouse;var anchor=ScreenCenter;
            var before=rig.Capture();var ground=Ground(rig.Camera,anchor,before.focus.y);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=anchor,scroll=new Vector2(0,1)});yield return null;
            Assert.That(rig.Capture().distance,Is.EqualTo(before.distance*Mathf.Exp(-.18f)).Within(.01f));
            Assert.That(Vector3.Distance(Ground(rig.Camera,anchor,before.focus.y),ground),Is.LessThan(.001f));
            rig.Restore(before);JsonUtility.FromJsonOverwrite("{\"mouseWheelZoomSensitivity\":0.3}",rig);rig.ZoomWheel(anchor,1);
            Assert.That(rig.Capture().distance,Is.EqualTo(before.distance*Mathf.Exp(-.3f)).Within(.01f));
            rig.Restore(before);rig.Zoom(anchor,.1f);
            Assert.That(rig.Capture().distance,Is.EqualTo(before.distance*Mathf.Exp(-.1f)).Within(.01f),"Wheel setting must not alter pinch");
            InputSystem.settings.scrollDeltaBehavior=InputSettings.ScrollDeltaBehavior.KeepPlatformSpecificInputRange;
            Assert.That(PointerGestures.NormalizeWheelDelta(120),Is.EqualTo(1));
            for(int i=0;i<100;i++)rig.ZoomWheel(anchor,120);
            Assert.That(rig.Capture().distance,Is.EqualTo(6));
            for(int i=0;i<100;i++)rig.ZoomWheel(anchor,-120);
            Assert.That(rig.Capture().distance,Is.EqualTo(120));
        }
        [UnityTest]
        public IEnumerator PanningAndRoomMarkerSelectionRemainAccurateAfterRotation()
        {
            yield return EnterFloor();var rig=building.CameraRig;
            JsonUtility.FromJsonOverwrite("{\"panSmoothing\":0,\"inertiaDecay\":0}",rig);rig.Rotate(90);
            var before=rig.Capture();var from=ScreenCenter;var to=from+Vector2.right*30;
            var expected=Ground(rig.Camera,from,before.focus.y)-Ground(rig.Camera,to,before.focus.y);
            rig.Pan(from,to);yield return null;
            Assert.That(Vector3.Distance(rig.Capture().focus-before.focus,expected*.85f),Is.LessThan(.001f));
            rig.Restore(before);
            var navigation=building.GetComponent<BuildingNavigation>();var room=navigation.Rooms.First(r=>r.Floor==navigation.Floors[0]);
            navigation.SetDestination();
            var label=room.GetComponentInChildren<TMPro.TMP_Text>();var target=label.transform.position;
            // Frame the room in the clear viewport; the saved navigation panel intentionally blocks UI-covered clicks.
            rig.Restore(new CameraState(new Vector3(target.x, before.focus.y, target.z), before.distance, 90));
            var mouse=InputSystem.AddDevice<Mouse>();device=mouse;
            var screen=(Vector2)rig.Camera.WorldToScreenPoint(target);
            Assert.That(building.Gestures.IsOverUI(screen),Is.False);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen});yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen}.WithButton(MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen});yield return null;
            Assert.That(navigation.Session.Pending?.Room,Is.SameAs(room));
            rig.Restore(before); navigation.SetOrigin();screen=rig.Camera.WorldToScreenPoint(new Vector3(2,.06f,0));
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen}.WithButton(MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen});yield return null;
            Assert.That(navigation.Session.Pending,Is.Not.Null);Assert.That(navigation.Session.Pending.Room,Is.Null);
            var position=navigation.Session.Pending.Local;
            screen=rig.Camera.WorldToScreenPoint(navigation.Display.OriginMarker.transform.position);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen}.WithButton(MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen+Vector2.up*35}.WithButton(MouseButton.Left));yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen+Vector2.up*35});yield return null;
            Assert.That(navigation.Session.Pending.Local,Is.Not.EqualTo(position));
            Assert.That(rig.Capture().focus,Is.EqualTo(before.focus));
        }
        [UnityTest]
        public IEnumerator RotatingAnExistingRouteDoesNotRecalculateOrMoveIt()
        {
            yield return EnterFloor();var navigation=building.GetComponent<BuildingNavigation>();
            var rooms=navigation.Rooms.Where(r=>r.Floor==navigation.Floors[0]).ToArray();
            navigation.SetOrigin();navigation.SelectRoom(rooms[0]);navigation.Confirm();
            navigation.SetDestination();navigation.SelectRoom(rooms[4]);navigation.Confirm();navigation.Navigate();
            yield return Until(()=>navigation.Session.Status!=CalculationStatus.Calculating);
            Assert.That(navigation.Session.Route,Is.Not.Null);
            var route=navigation.Session.Route;int queries=navigation.Planner.PathQueries;
            var line=navigation.Display.Lines.First(l=>l.gameObject.activeSelf);var first=line.transform.TransformPoint(line.GetPosition(0));
            building.CameraRig.Rotate(135);yield return null;
            Assert.That(navigation.Session.Route,Is.SameAs(route));Assert.That(navigation.Planner.PathQueries,Is.EqualTo(queries));
            Assert.That(line.transform.TransformPoint(line.GetPosition(0)),Is.EqualTo(first));
        }
        [UnityTest]
        public IEnumerator SmoothedOrbitAndFocusOrModeCancellationRemainStable()
        {
            yield return EnterFloor();
            var rig = building.CameraRig;
            JsonUtility.FromJsonOverwrite("{\"rotationSmoothing\":18}", rig);
            var before = rig.Capture();
            rig.Rotate(90);
            Assert.That(rig.Capture().yaw, Is.Zero, "Positive smoothing does not snap immediately");
            yield return Until(() => Mathf.Abs(Mathf.DeltaAngle(rig.Capture().yaw, 90)) < .1f);
            Assert.That(rig.Capture().focus, Is.EqualTo(before.focus));
            Assert.That(rig.Capture().distance, Is.EqualTo(before.distance));

            JsonUtility.FromJsonOverwrite("{\"rotationSmoothing\":0}", rig);
            var mouse = InputSystem.AddDevice<Mouse>();
            device = mouse;
            var position = ScreenCenter;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Right));
            yield return null;
            // Exercise the same Unity lifecycle callback used on real focus loss.
            building.Gestures.SendMessage("OnApplicationFocus", false);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position + Vector2.right * 100 }.WithButton(MouseButton.Right));
            yield return null;
            float cancelledYaw = rig.Capture().yaw;
            Assert.That(Mathf.DeltaAngle(cancelledYaw, 90), Is.EqualTo(0).Within(.1f));
            building.Gestures.SendMessage("OnApplicationFocus", true);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position + Vector2.right * 150 }.WithButton(MouseButton.Right));
            yield return null;
            Assert.That(rig.Capture().yaw, Is.EqualTo(cancelledYaw));

            building.ShowOverview();
            building.SelectFloor(building.Floors[1]);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position + Vector2.right * 200 }.WithButton(MouseButton.Right));
            yield return null;
            Assert.That(rig.Capture().yaw, Is.Zero, "Held input cannot leak across mode changes");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Right));
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = position + Vector2.right * Screen.width * .1f }.WithButton(MouseButton.Right));
            yield return null;
            Assert.That(rig.Capture().yaw, Is.EqualTo(18).Within(.01f));
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(device!=null)InputSystem.RemoveDevice(device);
            InputSystem.settings.editorInputBehaviorInPlayMode=inputBehavior;InputSystem.settings.backgroundBehavior=backgroundBehavior;
            InputSystem.settings.scrollDeltaBehavior=scrollBehavior;
            var cleanup=SceneManager.CreateScene("M21Cleanup");SceneManager.SetActiveScene(cleanup);
            foreach(var name in new[]{"Building_Prototype","Campus","Bootstrap"}){var scene=SceneManager.GetSceneByName(name);if(scene.isLoaded)yield return SceneManager.UnloadSceneAsync(scene);}
            Application.targetFrameRate=frameRate;
        }
    }
}
