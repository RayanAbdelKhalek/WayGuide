using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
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
    public sealed class MobileIntegrationTests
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
        public IEnumerator RequireConfirmationAndRestoreAcrossLaunches()
        {
            Assert.That(Menu.welcome.activeSelf,Is.True);
            Assert.That(flow.Current.Gestures.enabled,Is.False);
            Menu.Continue();
            Assert.That(AppSettings.Current.Chosen,Is.False);
            Menu.Pick(true);
            yield return Capture("welcome",1560);
            Assert.That(AppSettings.Current.Chosen,Is.False);
            Menu.Continue();
            Menu.Open();
            Assert.That(flow.Current.Gestures.enabled,Is.False);
            Menu.Speed();
            Menu.Haptic();
            Menu.Buildings();
            var campus = (CampusView)flow.Current;
            var building = campus.Buildings.First(b => b.Definition.Supported);
            Assert.That(building.GetComponentInChildren<TMP_Text>(true).enabled,Is.False);
            Assert.That(building.GetComponentsInChildren<Collider>().Any(building.Owns),Is.True);
            yield return Capture("settings-tr",960);
            Menu.AskReset();
            Menu.Back();
            Assert.That(Menu.settings.activeSelf,Is.True);
            Menu.Back();
            Assert.That(flow.Current.Gestures.enabled,Is.True);
            Menu.Back();
            Assert.That(Menu.dialog.activeSelf,Is.True);
            yield return Capture("exit-tr",1600);
            Menu.Back();
            Assert.That(Menu.dialog.activeSelf,Is.False);
            yield return SceneManager.LoadSceneAsync("Bootstrap");
            yield return Wait(() => SceneManager.GetActiveScene().name=="Campus");
            flow = Object.FindAnyObjectByType<SceneFlow>();
            yield return null;
            Assert.That(Menu.welcome.activeSelf,Is.False);
            Assert.That(AppSettings.Current.Turkish,Is.True);
            Assert.That(AppSettings.Current.Haptics,Is.False);
            Assert.That(AppSettings.Current.Sensitivity,Is.EqualTo(1.25f));
            Menu.Open();
            Menu.AskReset();
            Menu.Decide();
            Assert.That(AppSettings.Current.Buildings,Is.True);
            Assert.That(AppSettings.Current.Turkish,Is.False);
        }

        [UnityTest]
        public IEnumerator SwitchLanguageWithoutReplacingRoute()
        {
            Menu.Pick(false);
            Menu.Continue();
            AppSettings.Current.Defaults();
            yield return Capture("campus");
            yield return Capture("tall-campus",1600);
            Menu.Open();
            Menu.Language();
            Menu.Rooms();
            Menu.Back();
            Panel.Open();
            Input.text = "laboratory";
            Assert.That(Count,Is.GreaterThan(0));
            yield return Capture("results-tr",1560);
            Panel.ToggleFilters();
            yield return Capture("filters-tr");
            Panel.ToggleFilters();
            Input.text = "egitim sarayi";
            Assert.That(Count,Is.GreaterThan(0));
            Menu.Back();
            Assert.That(Panel.Visible,Is.False);
            Panel.Open();
            Input.text = "D102";
            Inspect();
            yield return Capture("confirmation-tr");
            Panel.Confirm();
            var loading = GameObject.Find("PersistentUI/LoadingScreen").GetComponent<CanvasGroup>();
            yield return Wait(() => loading.alpha > .25f);
            Assert.That(loading.transform.Find("LoadingIndication").GetComponent<TMP_Text>().text,Is.EqualTo("Bina açılıyor…"));
            yield return Wait(() => !flow.Busy);
            var view = (BuildingView)flow.Current;
            var nav = view.GetComponent<BuildingNavigation>();
            var room = nav.Session.Destination.Room;
            Assert.That(room.GetComponentInChildren<TMP_Text>(true).enabled,Is.False);
            Assert.That(room.Selectable,Is.True);
            yield return Capture("origin-tr");
            yield return Capture("floor-tablet",960);
            Panel.Open();
            Input.text = "D301";
            Inspect();
            Panel.Confirm();
            nav.Navigate();
            yield return Wait(() => nav.Session.Status != CalculationStatus.Calculating);
            var route = nav.Session.Route;
            Assert.That(route,Is.Not.Null);
            var queries = nav.Planner.PathQueries;
            var floor = view.SelectedFloor;
            Menu.Open();
            Menu.Rooms();
            Menu.Language();
            Menu.Style();
            Menu.Speed();
            Menu.Back();
            Assert.That(room.GetComponentInChildren<TMP_Text>(true).enabled,Is.True);
            Assert.That(nav.Display.Style,Is.EqualTo(RouteStyle.Dashed));
            Assert.That(nav.Session.Route,Is.SameAs(route));
            Assert.That(nav.Planner.PathQueries,Is.EqualTo(queries));
            Assert.That(view.SelectedFloor,Is.SameAs(floor));
            Assert.That(GameObject.Find("BuildingUI/SafeArea/NavigationPanel/Status").GetComponent<TMP_Text>().text,Does.Contain("Route ready"));
            Assert.That(AppSettings.Current.Sensitivity,Is.EqualTo(1.25f));
            yield return Capture("route",1600);
            Menu.Back();
            Assert.That(view.IsOverview,Is.True);
            yield return Capture("overview",960);
            // Reproduce the opaque phase without racing the asynchronous scene unload.
            loading.alpha = 1;
            yield return Capture("loading");
            loading.alpha = 0;
        }

        private IEnumerator Capture(string name, int height=1280)
        {
            var camera=flow.Current.CameraRig.Camera; var old=camera.targetTexture; float aspect=camera.aspect;
            var target=new RenderTexture(720,height,24); camera.targetTexture=target; camera.aspect=720f/height;

            // The camera initially framed the Editor window. Simulate startup at the target aspect.
            if (flow.Current is CampusView) flow.Current.CameraRig.FrameConfiguredBounds();
            var canvases=Object.FindObjectsByType<Canvas>().Where(c=>c.enabled).ToArray();
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
            yield return null; yield return null; Canvas.ForceUpdateCanvases(); camera.Render(); var previous=RenderTexture.active; RenderTexture.active=target;
            var image=new Texture2D(720,height,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0,0,720,height),0,0);image.Apply();
            Directory.CreateDirectory("Logs/M5/Captures");File.WriteAllBytes("Logs/M5/Captures/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;}
            Object.Destroy(image);Object.Destroy(target);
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
