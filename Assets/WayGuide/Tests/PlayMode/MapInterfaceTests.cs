using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using WayGuide.Core;
using WayGuide.Campus;
using WayGuide.Buildings;
using WayGuide.Navigation;
using WayGuide.UI;

namespace WayGuide.Tests.PlayMode
{
    public sealed class MapInterfaceTests
    {
        private SceneFlow flow;
        private int frameRate;
        private DirectoryPanel Panel => Object.FindAnyObjectByType<DirectoryPanel>();
        private TMP_InputField Input => Panel.GetComponentInChildren<TMP_InputField>();
        private Transform Rows => Panel.transform.Find("Directory/Results").GetComponent<ScrollRect>().content;
        private int Count => Rows.GetComponentsInChildren<Button>().Length;
        private void Inspect() => Rows.GetComponentInChildren<Button>().onClick.Invoke();

        [UnitySetUp]
        public IEnumerator Setup()
        {
            PlayerPrefs.DeleteKey("WayGuide.LanguageChosen");
            frameRate = Application.targetFrameRate;
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return Wait(() => SceneManager.GetActiveScene().name == "Campus");
            flow = Object.FindAnyObjectByType<SceneFlow>();
            yield return null;
        }

        private IEnumerator Wait(System.Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + 20;
            while (!condition() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(condition(), Is.True);
        }

        private MobileMenu Menu => flow.GetComponent<MobileMenu>();

        [UnityTest]
        public IEnumerator SelectorTracksActiveFloorAcrossEntrySwitchAndRebuild()
        {
            Menu.Pick(false);
            Menu.Continue();
            yield return null;
            var campus = (CampusView)flow.Current;
            campus.Select(campus.Buildings.First(b => b.Definition.Supported));
            yield return Wait(() => !flow.Busy);
            var view = (BuildingView)flow.Current;
            var highest = view.Floors.Last();
            var lowest = view.Floors.First();

            void CheckHighlight(FloorPresentation expected)
            {
                Assert.That(view.SelectedFloor.Id, Is.EqualTo(expected.Id));
                var entries = Object.FindObjectsByType<FloorSelectorEntry>();
                Assert.That(entries.Length, Is.EqualTo(view.Floors.Length));
                var highlighted = entries.Single(e => e.GetComponent<Button>().image.color == AppSettings.Current.theme.primary);
                Assert.That(highlighted.FloorId, Is.EqualTo(expected.Id));
                var label = highlighted.GetComponentInChildren<TMP_Text>();
                Assert.That(label.color, Is.EqualTo(Color.white));
                Assert.That(label.fontStyle, Is.EqualTo(FontStyles.Bold));
            }

            view.SelectFloor(highest);
            CheckHighlight(highest);
            yield return Capture("selector-entry");
            Object.FindObjectsByType<FloorSelectorEntry>().Single(e => e.FloorId == lowest.Id)
                .GetComponent<Button>().onClick.Invoke();
            CheckHighlight(lowest);
            yield return Capture("selector-switch");
            view.ShowOverview();
            view.SelectFloor(highest);
            CheckHighlight(highest);
            view.RebuildSelector();
            CheckHighlight(highest);
            Menu.Open();
            Menu.Back();
            Panel.Open();
            Panel.Close();
            CheckHighlight(highest);
            yield return Capture("selector-rebuilt");
        }

        [UnityTest]
        public IEnumerator DirectoryShowsPlainLocalizedPreviewWithoutResultCount()
        {
            Menu.Pick(false);
            Menu.Continue();
            yield return null;
            Panel.Open();
            Input.text = "Library";
            Assert.That(Panel.transform.Find("Directory/Information").gameObject.activeSelf, Is.False);
            Inspect();
            Assert.That(Panel.destinationName.text, Does.Contain("Library"));
            Assert.That(Panel.destinationType.text, Is.Not.Empty);
            Assert.That(Panel.professors.text, Is.Empty);
            yield return Capture("confirmation-building");
            Input.text = "D102";
            Inspect();
            string english = Panel.destinationName.text;
            foreach (bool turkish in new[] { false, true })
            {
                if (turkish) Menu.Language();
                Assert.That(Panel.destinationName.text, Does.Not.Contain("<"));
                Assert.That(Panel.destinationType.text, Does.Contain("D102"));
                Assert.That(Panel.location.text, Does.Contain(turkish ? "Eğitim" : "Education"));
                Assert.That(Panel.professors.text, Does.Contain("Şahin"));
            }
            Assert.That(Panel.destinationName.text, Is.Not.EqualTo(english));
            Panel.Close();
        }

        [UnityTest]
        public IEnumerator MapFirstPortraitFlow()
        {
            Menu.Pick(false);
            yield return Capture("welcome",1080,2340);
            Menu.Continue();
            AppSettings.Current.Defaults();
            yield return Capture("campus");
            yield return Capture("campus-insets",1080,2400,true);
            Menu.Open();
            yield return Capture("settings",1080,1920);
            Menu.Language();
            yield return Capture("settings-tr",1200,1600,true);
            Menu.Back();
            Menu.Back();
            yield return Capture("exit-tr",1080,2400);
            Menu.Back();
            Menu.Language();
            var before = flow.Current.CameraRig.Capture();
            Panel.Open();
            yield return Capture("search");
            Input.text = "D1";
            yield return Capture("results");
            Panel.ToggleFilters();
            yield return Capture("categories");
            Menu.Back();
            Assert.That(Panel.Visible,Is.True);
            Panel.NextCategory();
            yield return Capture("filter",1080,2340);
            Menu.Back();
            Assert.That(flow.Current.CameraRig.Capture().focus,Is.EqualTo(before.focus));
            var campus = (CampusView)flow.Current;
            campus.Select(campus.Buildings.First(b=>b.Definition.Supported));
            yield return Wait(()=>!flow.Busy);
            var view = (BuildingView)flow.Current;
            var nav = view.GetComponent<BuildingNavigation>();
            var ui = nav.presentation;
            var sheet = ui.sheet;
            Assert.That(sheet.State,Is.EqualTo(SheetState.Hidden));
            yield return Capture("overview");
            yield return Capture("browse-ground",720,1280,false,true);
            view.SelectFloor(view.Floors[1]);
            yield return Capture("floor");
            ui.browse.GetComponent<Button>().onClick.Invoke();
            Assert.That(nav.Session.Mode,Is.EqualTo(SelectionMode.Destination));
            ui.switchEndpoint.onClick.Invoke();
            Assert.That(nav.Session.Mode,Is.EqualTo(SelectionMode.Origin));
            yield return Capture("start-first");
            Menu.Back();
            Assert.That(nav.Session.Mode,Is.EqualTo(SelectionMode.None));
            var room = nav.Rooms.First(r=>r.Metadata.code=="D102");
            view.SelectFloor(room.Floor.Floor);
            ui.Inspect(room);
            yield return Capture("room",1080,1920);
            Assert.That(nav.Session.Destination,Is.Null);
            ui.UseRoom();
            Assert.That(nav.Session.Destination.Room,Is.SameAs(room));
            yield return Capture("endpoints");
            nav.SetOrigin();
            var floor = room.Floor;
            Assert.That(nav.SelectPosition(floor,floor.Floor.PresentationRoot.TransformPoint(Vector3.zero)),Is.True);
            yield return Capture("placement",1080,2340);
            nav.Cancel();
            var start = nav.Rooms.First(r=>r.Metadata.code=="D301");
            Assert.That(nav.ConfirmSearch(start.Id,SelectionMode.Origin),Is.True);
            Assert.That(nav.Session.Route,Is.Null);
            yield return Capture("navigate");
            nav.Navigate();
            yield return Wait(()=>nav.Session.Status!=CalculationStatus.Calculating);
            var route = nav.Session.Route;
            Assert.That(route,Is.Not.Null);
            Assert.That(sheet.State,Is.EqualTo(SheetState.Collapsed));
            yield return Capture("route",1080,2400);
            // Wait for the overlay camera and scaler to return from the portrait capture.
            yield return null;
            Canvas.ForceUpdateCanvases();
            var handle = sheet.panel.GetComponentInChildren<SheetHandle>();
            var data = new PointerEventData(EventSystem.current){pointerId=21,
                position=RectTransformUtility.WorldToScreenPoint(null,handle.transform.position)};
            handle.OnBeginDrag(data);
            Assert.That(view.Gestures.SheetDragging,Is.True);
            data.position += Vector2.up*Screen.height*.5f;
            handle.OnDrag(data);
            Assert.That(sheet.Height,Is.EqualTo(sheet.Maximum).Within(.1f),
                $"Drag from {sheet.Minimum}, safe area {sheet.safe.rect}, pointer {data.position}");
            handle.OnEndDrag(data);
            Assert.That(view.Gestures.SheetDragging,Is.False);
            Assert.That(sheet.State,Is.EqualTo(SheetState.Expanded));
            yield return Capture("route-open",1080,2400);
            sheet.Begin(data);
            sheet.CancelDrag();
            Assert.That(view.Gestures.SheetDragging,Is.False);
            Menu.Back();
            Assert.That(view.IsOverview,Is.False);
            view.ShowOverview();
            yield return Capture("overview-route",1200,1600);
            sheet.Toggle();
            yield return new WaitForSecondsRealtime(.32f);
            var position = view.Scroll;
            // Exercise a constrained sheet independently of the portrait presets.
            float fraction = sheet.maximumFraction;
            sheet.maximumFraction = .28f;
            yield return new WaitForSecondsRealtime(.32f);
            Assert.That(sheet.scroll.viewport.rect.height,Is.LessThan(sheet.content.rect.height));
            sheet.scroll.OnScroll(new PointerEventData(EventSystem.current){scrollDelta=Vector2.down});
            yield return null;
            Assert.That(view.Scroll,Is.EqualTo(position).Within(.001f));
            Assert.That(sheet.scroll.verticalNormalizedPosition,Is.LessThan(1));
            sheet.maximumFraction = fraction;
            yield return Capture("overview-expanded",720,1280);
            foreach(var size in new[]{new Vector2Int(720,1280),new Vector2Int(1080,1920),
                    new Vector2Int(1080,2340),new Vector2Int(1080,2400),new Vector2Int(1200,1600)})
                yield return Capture("ground-"+size.y,size.x,size.y,true,true);
            sheet.Toggle();
            yield return Capture("ground",720,1280,false,true);
            Panel.Open();
            Input.text="D102";
            Inspect();
            yield return Capture("confirmation");
            Menu.Language();
            yield return Capture("confirmation-tr",1080,2340,true);
            Menu.Language();
            Panel.Close();
            Assert.That(nav.Session.Route,Is.SameAs(route));
            yield return Capture("overview-tr",1080,2340,false,false,true);
        }

        private IEnumerator Capture(string name,int width=720,int height=1280,bool insets=false,bool ground=false,bool translate=false)
        {
            var camera=flow.Current.CameraRig.Camera;
            var old=camera.targetTexture;
            float aspect=camera.aspect;
            var target=new RenderTexture(width,height,24);
            camera.targetTexture=target;
            camera.aspect=width/(float)height;
            var canvases=Object.FindObjectsByType<Canvas>().Where(c=>c.enabled).ToArray();
            foreach(var canvas in canvases)
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=camera;
                canvas.planeDistance=1;
                var safe=canvas.transform.Find("SafeArea") as RectTransform;
                safe.anchorMin=insets ? new Vector2(.025f,.045f) : Vector2.zero;
                safe.anchorMax=insets ? new Vector2(.975f,.94f) : Vector2.one;
            }
            if (translate) Menu.Language();
            yield return null;
            Canvas.ForceUpdateCanvases();
            if (flow.Current is CampusView) flow.Current.CameraRig.FrameConfiguredBounds();
            yield return new WaitForSecondsRealtime(.32f);
            if (name == "floor" && flow.Current is BuildingView building)
            {
                var area = building.Directory.GetComponent<MapContentArea>().Visible;
                var model = building.SelectedFloor.WorldBounds;
                var corners = Enumerable.Range(0,8).Select(i => camera.WorldToViewportPoint(
                    WayGuide.Camera.MapCamera.BoundsCorner(model,i))).ToArray();
                Assert.That(corners.Min(p => p.x), Is.GreaterThanOrEqualTo(area.xMin));
                Assert.That(corners.Max(p => p.x), Is.LessThanOrEqualTo(area.xMax));
                Assert.That(corners.Max(p => p.x) - corners.Min(p => p.x), Is.GreaterThan(area.width * .85f));
            }
            if (flow.Current is BuildingView view && view.IsOverview)
            {
                view.SetScroll(ground ? view.Layout.MinScroll : view.Layout.MaxScroll);
                var visible = view.Directory.GetComponent<MapContentArea>().Visible;
                foreach (bool first in new[] { true, false })
                {
                    var endpoint = view.Layout.Project(first ? 0 : view.Floors.Length-1,
                        first ? view.Layout.MinScroll : view.Layout.MaxScroll);
                    Assert.That(endpoint.yMin,Is.GreaterThanOrEqualTo(visible.yMin-.001f),name);
                    Assert.That(endpoint.yMax,Is.LessThanOrEqualTo(visible.yMax+.001f),name);
                }
                var bounds = view.Layout.Project(ground ? 0 : view.Floors.Length-1,view.Scroll);
                Assert.That(bounds.yMin,Is.GreaterThanOrEqualTo(visible.yMin-.001f),name);
                Assert.That(bounds.yMax,Is.LessThanOrEqualTo(visible.yMax+.001f),name);
            }
            yield return null;
            Canvas.ForceUpdateCanvases();
            camera.Render();
            var previous=RenderTexture.active;
            RenderTexture.active=target;
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,width,height),0,0);
            image.Apply();
            Directory.CreateDirectory("Logs/M51/after");
            File.WriteAllBytes("Logs/M51/after/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=previous;
            camera.targetTexture=old;
            camera.aspect=aspect;
            foreach(var canvas in canvases)
            {
                canvas.renderMode=RenderMode.ScreenSpaceOverlay;
                canvas.worldCamera=null;
                var safe=(RectTransform)canvas.transform.Find("SafeArea");
                safe.anchorMin=Vector2.zero;
                safe.anchorMax=Vector2.one;
            }
            Object.Destroy(image);
            Object.Destroy(target);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (AppSettings.Current) AppSettings.Current.Defaults();
            var scene = SceneManager.CreateScene("MobileCleanup");
            SceneManager.SetActiveScene(scene);
            foreach (var name in new[] { "Building_Prototype", "Campus", "Bootstrap" })
                if (SceneManager.GetSceneByName(name).isLoaded) yield return SceneManager.UnloadSceneAsync(name);
            Application.targetFrameRate = frameRate;
        }
    }
}
