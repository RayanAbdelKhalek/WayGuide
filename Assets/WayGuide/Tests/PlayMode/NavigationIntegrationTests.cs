using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Core;
using WayGuide.Navigation;

namespace WayGuide.Tests.PlayMode
{
    public sealed class NavigationIntegrationTests
    {
        private BuildingNavigation navigation;
        private BuildingView view;
        private SceneFlow flow;
        private Mouse mouse;
        private int oldRate;
        private InputSettings.EditorInputBehaviorInPlayMode inputBehavior;
        private InputSettings.BackgroundBehavior backgroundBehavior;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            oldRate = Application.targetFrameRate;
            inputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode; backgroundBehavior = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            yield return Until(() => SceneManager.GetActiveScene().name == "Campus");
            flow = Object.FindAnyObjectByType<SceneFlow>(); var campus = (CampusView)flow.Current;
            campus.Select(campus.Buildings[0]); yield return Until(() => !flow.Busy);
            view = (BuildingView)flow.Current; navigation = view.GetComponent<BuildingNavigation>(); yield return null;
        }
        private static IEnumerator Until(System.Func<bool> condition)
        { float end = Time.realtimeSinceStartup + 20; while (!condition() && Time.realtimeSinceStartup < end) yield return null; Assert.That(condition(), Is.True, "Operation timed out"); }
        private RoomLocation Room(int floor, int index) => navigation.Rooms.Where(r => r.Floor == navigation.Floors[floor]).ElementAt(index);
        private void Endpoints(RoomLocation origin, RoomLocation destination)
        {
            view.SelectFloor(origin.Floor.Floor); navigation.SetOrigin(); Assert.That(navigation.SelectRoom(origin), Is.True); navigation.Confirm();
            view.SelectFloor(destination.Floor.Floor); navigation.SetDestination(); Assert.That(navigation.SelectRoom(destination), Is.True); navigation.Confirm();
        }
        private IEnumerator Calculate()
        { navigation.Navigate(); yield return Until(() => navigation.Session.Status != CalculationStatus.Calculating); Assert.That(navigation.Session.Route, Is.Not.Null, navigation.Session.Error); }
        [UnityTest]
        public IEnumerator UnfinishedLevelAllowsBothDirectionsAndBestRoomEntrance()
        {
            // Warm the connector cache before an unrelated floor becomes unavailable.
            Endpoints(Room(0,0), Room(2,1));
            yield return Calculate();
            navigation.Floors[2].Surface.enabled = false;
            Assert.IsNotNull(navigation.Planner.Validate(), "Whole-building validation remains strict.");
            var room = Room(0,0);
            var other = Room(0,1);
            Assert.Greater(room.Entrances.Length, 1);
            float best = float.PositiveInfinity;
            for (int i = 0; i < room.Entrances.Length; i++)
                if (room.Floor.TryPath(room.EntranceLocal(i), other.EntranceLocal(0), out _, out float length))
                    best = Mathf.Min(best, length);

            Endpoints(room, other);
            yield return Calculate();
            Assert.That(navigation.Session.Route.Cost, Is.EqualTo(best).Within(.01f));
            Assert.IsTrue(navigation.Session.Route.Nodes.All(node => node.Floor == room.Floor));
            Endpoints(other, room);
            yield return Calculate();
            Assert.That(navigation.Session.Route.Cost, Is.EqualTo(best).Within(.01f));
        }

        [UnityTest]
        public IEnumerator ManualStartRoutesWithoutConnectorsOrFinishedUpperFloor()
        {
            var ground = navigation.Floors[0];
            navigation.Floors[1].Surface.enabled = false;
            foreach (var connector in navigation.Connectors) connector.enabled = false;
            view.SelectFloor(ground.Floor);
            navigation.SetOrigin();
            Assert.IsTrue(navigation.SelectPosition(ground, ground.Floor.PresentationRoot.TransformPoint(Vector3.zero)));
            navigation.Confirm();
            navigation.SetDestination();
            Assert.IsTrue(navigation.SelectRoom(Room(0,1)));
            navigation.Confirm();
            yield return Calculate();
            Assert.IsNull(navigation.Session.Origin.Room);
            Assert.Greater(navigation.Session.Route.Cost, 0);
        }

        private static IEnumerator ExpectRejected(RoutePlanner planner, FloorNavigation from, FloorNavigation to, string reason)
        {
            string failure = null;
            int before = planner.PathQueries;
            yield return planner.Calculate(new NavigationEndpoint(from, Vector3.zero),
                new NavigationEndpoint(to, Vector3.right), ConnectorKind.Stairs, (route, error) =>
                {
                    Assert.IsNull(route);
                    failure = error;
                });
            Assert.That(failure, Does.Contain(reason));
            Assert.AreEqual(before, planner.PathQueries);
        }

        [UnityTest]
        public IEnumerator UnfinishedEndpointFailsInEitherDirectionAndLocally()
        {
            var ready = navigation.Floors[0];
            var unfinished = navigation.Floors[1];
            unfinished.Surface.enabled = false;
            yield return ExpectRejected(navigation.Planner, ready, unfinished, "not ready");
            yield return ExpectRejected(navigation.Planner, unfinished, ready, "not ready");
            yield return ExpectRejected(navigation.Planner, unfinished, unfinished, "not ready");
        }

        [UnityTest]
        public IEnumerator LocalRequestRejectsDuplicateIdentityEvenOnInactiveFloor()
        {
            var ground = navigation.Floors[0];
            var upper = navigation.Floors[1];
            upper.Surface.enabled = false;
            var duplicate = Object.Instantiate(upper);
            try
            {
                var planner = new RoutePlanner(new[] {ground, upper, duplicate}, navigation.Connectors);
                yield return ExpectRejected(planner, ground, ground, "Duplicate floor ID");
            }
            finally { Object.Destroy(duplicate.gameObject); }
        }

        [UnityTest]
        public IEnumerator LocalRequestRejectsActiveAgentConflictOnAnotherFloor()
        {
            navigation.Floors[2].Surface.enabled = false;
            var extra = new GameObject("Conflicting active query surface");
            extra.SetActive(false);
            extra.AddComponent<Unity.AI.Navigation.NavMeshSurface>().agentTypeID = navigation.Floors[1].Filter.agentTypeID;
            extra.SetActive(true);
            try
            {
                var ground = navigation.Floors[0];
                yield return ExpectRejected(navigation.Planner, ground, ground, "shares this floor");
            }
            finally { Object.Destroy(extra); }
        }

        [UnityTest]
        public IEnumerator BakedFloorsPathsRoomsAndFloorIsolationAreReal()
        {
            Assert.That(navigation.Floors.Length, Is.EqualTo(3)); Assert.That(navigation.Rooms.Length, Is.EqualTo(15));
            Assert.That(navigation.Planner.Validate(), Is.Null);
            foreach (var floor in navigation.Floors)
            {
                Assert.That(floor.Ready, Is.True);
                Assert.That(floor.TryPath(new Vector3(-4, 0, 0), new Vector3(4, 0, 0), out var corners, out float cost), Is.True);
                Assert.That(corners.Length, Is.GreaterThanOrEqualTo(2)); Assert.That(cost, Is.GreaterThan(7.9));
                Assert.That(floor.TrySample(new Vector3(-4, 0, -4), out _), Is.False, "Classroom interior excluded");
                var hall = navigation.Rooms.First(r => r.Floor == floor && r.PubliclyTraversable);
                var hallPoint = floor.VisualToLocal(hall.GetComponentInChildren<TMPro.TMP_Text>().transform.position); hallPoint.y = 0;
                Assert.That(floor.TrySample(hallPoint, out _), Is.True, "Public hall remains navigable");
                var native = new NavMeshPath(); floor.TrySample(Vector3.zero, out var start); floor.TrySample(hallPoint, out var end);
                NavMesh.CalculatePath(floor.ToWorld(start), floor.ToWorld(end), floor.Filter, native);
                string details = floor.Floor.Id + " " + native.status + " " + string.Join(";", native.corners.Select(p=>p.ToString("F3")));
                for(int k=1;k<native.corners.Length;k++) details += " ray=" + NavMesh.Raycast(native.corners[k-1],native.corners[k],out _,floor.Filter);
                Assert.That(floor.TryPath(Vector3.zero, hallPoint, out _, out _), Is.True, details);
            }
            var a = navigation.Floors[0]; var b = navigation.Floors[1];
            // Deliberately overlap navigation roots. Filtering, rather than height or radius, must isolate floors.
            Vector3 old = b.Floor.NavigationRoot.position; b.Floor.NavigationRoot.position = a.Floor.NavigationRoot.position; yield return null;
            a.Surface.RemoveData();
            Assert.That(NavMesh.SamplePosition(Vector3.zero, out _, 1, b.Filter), Is.True);
            Assert.That(a.TrySample(Vector3.zero, out _), Is.False, "Must not use the other floor's overlapping mesh");
            a.Surface.AddData(); b.Floor.NavigationRoot.position = old; yield return null;
        }
        [UnityTest]
        public IEnumerator PartialAndInvalidPathsAreRejected()
        {
            var floor = navigation.Floors[0];
            Assert.That(floor.TryPath(Vector3.zero, new Vector3(100, 0, 0), out _, out _), Is.False);
            var settings = NavMesh.GetSettingsByID(floor.Surface.agentTypeID);
            var sources = new System.Collections.Generic.List<NavMeshBuildSource>
            {
                new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(3,.2f,3), transform = Matrix4x4.TRS(new Vector3(-5,-.1f,0),Quaternion.identity,Vector3.one), area = 0 },
                new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(3,.2f,3), transform = Matrix4x4.TRS(new Vector3(5,-.1f,0),Quaternion.identity,Vector3.one), area = 0 }
            };
            var data = NavMeshBuilder.BuildNavMeshData(settings, sources, new Bounds(Vector3.zero,new Vector3(20,5,10)),Vector3.zero,Quaternion.identity);
            floor.Surface.RemoveData(); var instance = NavMesh.AddNavMeshData(data);
            try
            {
                var path = new NavMeshPath(); NavMesh.CalculatePath(new Vector3(-5,0,0),new Vector3(5,0,0),floor.Filter,path);
                Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathPartial));
                Assert.That(floor.TryPath(new Vector3(-5,0,0),new Vector3(5,0,0),out _,out _),Is.False);
            }
            finally { instance.Remove(); Object.Destroy(data); floor.Surface.AddData(); }
            yield return null;
        }
        [UnityTest]
        public IEnumerator ExplicitWorkflowKeepsRoutesAcrossModesAndClearsOnEdits()
        {
            Endpoints(Room(0,0),Room(2,1));
            Assert.That(navigation.Session.Route, Is.Null); yield return Calculate();
            var route = navigation.Session.Route;
            Assert.That(route.Edges.Count(e=>e.Connector != null), Is.GreaterThanOrEqualTo(2));
            var from = route.Nodes[route.Edges[0].From]; var to = route.Nodes[route.Edges.Last().To];
            float best = float.PositiveInfinity;
            foreach (var entrance in Room(0,0).Entrances)
            {
                NavigationRoute alternative = null;
                yield return navigation.Planner.Calculate(new NavigationEndpoint(from.Floor,from.Floor.VisualToLocal(entrance.position)), navigation.Session.Destination,ConnectorKind.Stairs,(r,e)=>alternative=r);
                if (alternative != null) best = Mathf.Min(best,alternative.Cost);
            }
            Assert.That(route.Cost, Is.EqualTo(best).Within(.01f));
            Assert.That(Room(2,1).Entrances.Any(e=>Vector3.Distance(to.Local,to.Floor.VisualToLocal(e.position)) < .15f),Is.True);
            int queries = navigation.Planner.PathQueries;
            view.ShowOverview(); yield return null;
            foreach (var floor in navigation.Floors)
            {
                floor.Floor.PresentationRoot.position += new Vector3(23,17,-8);
                Assert.That(floor.TryPath(new Vector3(-4,0,0),new Vector3(4,0,0),out _,out _),Is.True);
            }
            foreach (var line in navigation.Display.Lines.Where(l=>l.gameObject.activeSelf))
                Assert.That(navigation.Floors.Any(f=>line.transform.parent == f.Floor.PresentationRoot),Is.True);
            view.SelectFloor(navigation.Floors[1].Floor); Assert.That(navigation.Session.Route,Is.SameAs(route)); Assert.That(navigation.Planner.PathQueries,Is.EqualTo(queries));
            navigation.SetDestination(); Assert.That(navigation.Session.Route,Is.Null); Assert.That(navigation.Session.Origin,Is.Not.Null);
            Assert.That(navigation.Display.Lines.All(l=>!l.gameObject.activeSelf),Is.True);
            navigation.Cancel(); navigation.TogglePreference(); Assert.That(navigation.Session.Route,Is.Null);
        }
        [UnityTest]
        public IEnumerator ElevatorPreferenceAndFallbackAreExplicitAndCacheInvalidates()
        {
            Endpoints(Room(0,0),Room(2,1)); navigation.Session.SetPreference(ConnectorKind.Elevator); yield return Calculate();
            Assert.That(navigation.Session.Route.Edges.Where(e=>e.Connector != null).All(e=>e.Connector.Kind == ConnectorKind.Elevator),Is.True);
            Assert.That(navigation.Session.Route.StairFallback,Is.False);
            navigation.Connectors.First(c=>c.Kind == ConnectorKind.Elevator).enabled = false;
            yield return Calculate(); Assert.That(navigation.Session.Route.StairFallback,Is.True);
            Assert.That(GameObject.Find("BuildingUI/SafeArea/NavigationPanel/Status").GetComponent<TMPro.TMP_Text>().text,Does.Contain("stairs required"));
            foreach(var c in navigation.Connectors) c.enabled = false;
            navigation.Navigate(); yield return Until(()=>navigation.Session.Status != CalculationStatus.Calculating);
            Assert.That(navigation.Session.Route,Is.Null); Assert.That(navigation.Session.Status,Is.EqualTo(CalculationStatus.Failed));
            Assert.That(navigation.Display.Lines.All(l=>!l.gameObject.activeSelf),Is.True);
        }
        [UnityTest]
        public IEnumerator ArbitraryOriginSnapsRejectsAndMarkerDragDoesNotPan()
        {
            var floor = navigation.Floors[0]; navigation.SetOrigin();
            Assert.That(navigation.SelectPosition(floor,Vector3.zero),Is.False,"Overview placement forbidden");
            view.SelectFloor(floor.Floor); yield return null;
            Assert.That(navigation.SelectPosition(floor,floor.Floor.PresentationRoot.TransformPoint(new Vector3(0,0,1.35f))),Is.True);
            Assert.That(navigation.SelectPosition(floor,floor.Floor.PresentationRoot.TransformPoint(new Vector3(0,0,6))),Is.False);
            navigation.SelectPosition(floor,floor.Floor.PresentationRoot.TransformPoint(Vector3.zero)); yield return null;
            mouse = InputSystem.AddDevice<Mouse>();
            var screen = (Vector2)view.CameraRig.Camera.WorldToScreenPoint(navigation.Display.OriginMarker.transform.position);
            var before = view.CameraRig.Capture(); var origin = navigation.Session.Pending.Local;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen}); yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen}.WithButton(MouseButton.Left)); yield return null;
            Assert.That(navigation.CapturesPointer,Is.True);
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen+Vector2.right*40}.WithButton(MouseButton.Left)); yield return null;
            InputSystem.QueueStateEvent(mouse,new MouseState{position=screen+Vector2.right*40}); yield return null;
            Assert.That(navigation.Session.Pending.Local,Is.Not.EqualTo(origin));
            Assert.That(view.CameraRig.Capture().focus,Is.EqualTo(before.focus));
            navigation.Confirm(); var confirmed = navigation.Session.Origin; view.SelectFloor(navigation.Floors[2].Floor);
            Assert.That(navigation.Session.Origin,Is.SameAs(confirmed));
        }
        [UnityTest]
        public IEnumerator InvalidConnectorsAreRejectedAndFixedEdgesAreCached()
        {
            Endpoints(Room(0,0),Room(2,1)); yield return Calculate(); int first=navigation.Planner.PathQueries;
            yield return Calculate(); Assert.That(navigation.Planner.PathQueries-first, Is.LessThan(first));
            var stairs=navigation.Connectors.First(c=>c.Kind==ConnectorKind.Stairs);
            var oldCosts=stairs.StairConnections.Select(c=>c.walkingLength).ToArray();
            foreach(var connection in stairs.StairConnections) connection.walkingLength=100;
            yield return Calculate();
            Assert.That(navigation.Session.Route.Edges.Where(e=>e.Connector!=null).All(e=>e.Connector==navigation.Connectors[1]),Is.True,"Farther staircase wins on full physical route cost");
            for(int i=0;i<oldCosts.Length;i++) stairs.StairConnections[i].walkingLength=oldCosts[i];
            float cost=stairs.StairConnections[0].walkingLength; stairs.StairConnections[0].walkingLength=-1;
            Assert.That(navigation.Planner.Validate(), Does.Contain("Invalid stair")); stairs.StairConnections[0].walkingLength=cost;
            var point=stairs.Stops[0].approach; stairs.Stops[0].approach=null;
            Assert.That(navigation.Planner.Validate(), Does.Contain("Invalid or unreachable")); stairs.Stops[0].approach=point;
            var position=point.localPosition; point.localPosition=new Vector3(100,0,0);
            Assert.That(navigation.Planner.Validate(), Does.Contain("Invalid or unreachable")); point.localPosition=position;
            JsonUtility.FromJsonOverwrite("{\"stableId\":\""+stairs.Id+"\"}",navigation.Connectors[1]);
            Assert.That(navigation.Planner.Validate(), Does.Contain("duplicate connector"));
        }
        [UnityTest]
        public IEnumerator CampusReturnDestroysSessionAndReentryIsEmpty()
        {
            Endpoints(Room(0,0),Room(1,0)); yield return Calculate(); var session = navigation.Session;
            view.BackToCampus(); yield return Until(()=>!flow.Busy);
            Assert.That(session.Origin,Is.Null); Assert.That(session.Route,Is.Null);
            var campus=(CampusView)flow.Current; campus.Select(campus.Buildings[0]); yield return Until(()=>!flow.Busy);
            Assert.That(flow.Current.GetComponent<BuildingNavigation>().Session.Origin,Is.Null);
        }
        [UnityTest]
        public IEnumerator RouteStylesAndPortraitRenderedEvidence()
        {
            Endpoints(Room(0,0),Room(0,4)); yield return Calculate();
            navigation.Display.SetStyle(RouteStyle.Solid,false); view.SelectFloor(navigation.Floors[0].Floor); yield return Capture("same_floor_solid");
            navigation.NextStyle(); yield return Capture("same_floor_dashed");
            navigation.NextStyle(); navigation.ToggleAnimation(); yield return Capture("same_floor_arrows");
            Endpoints(Room(0,0),Room(2,1)); yield return Calculate();
            view.SelectFloor(navigation.Floors[0].Floor); yield return Capture("cross_floor_ground");
            view.SelectFloor(navigation.Floors[2].Floor); yield return Capture("cross_floor_second");
            navigation.NextStyle(); navigation.ToggleAnimation(); view.ShowOverview(); yield return Capture("cross_floor_overview_top");
            view.SetScroll((view.Layout.MinScroll + view.Layout.MaxScroll) * .5f); yield return Capture("cross_floor_overview_middle");
            view.SetScroll(view.Layout.MinScroll); yield return Capture("cross_floor_overview_bottom");
            Assert.That(PlayerPrefs.GetInt("WayGuide.RouteStyle"),Is.Zero);
        }
        private IEnumerator Capture(string name)
        {
            var camera=view.CameraRig.Camera; var old=camera.targetTexture; float aspect=camera.aspect;
            var target=new RenderTexture(720,1280,24); camera.targetTexture=target; camera.aspect=720f/1280;
            if(!view.IsOverview) view.CameraRig.Frame(view.SelectedFloor.WorldBounds);
            var canvases=Object.FindObjectsByType<Canvas>().Where(c=>c.enabled).ToArray();
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
            yield return null; yield return null; Canvas.ForceUpdateCanvases(); camera.Render(); var previous=RenderTexture.active; RenderTexture.active=target;
            var image=new Texture2D(720,1280,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0,0,720,1280),0,0);image.Apply();
            Directory.CreateDirectory("Logs/M2/Captures");File.WriteAllBytes("Logs/M2/Captures/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;}
            Object.Destroy(image);Object.Destroy(target);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(mouse!=null) InputSystem.RemoveDevice(mouse);
            InputSystem.settings.editorInputBehaviorInPlayMode=inputBehavior;InputSystem.settings.backgroundBehavior=backgroundBehavior;
            var scene=SceneManager.CreateScene("M2Cleanup");SceneManager.SetActiveScene(scene);
            foreach(var name in new[]{"Building_Prototype","Campus","Bootstrap"}) {var s=SceneManager.GetSceneByName(name);if(s.isLoaded)yield return SceneManager.UnloadSceneAsync(s);}
            Application.targetFrameRate=oldRate;
        }
    }
}
