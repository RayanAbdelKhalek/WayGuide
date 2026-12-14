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
    public sealed class DirectoryIntegrationTests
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

        [UnityTest]
        public IEnumerator CampusScopeFilterAndBuildingFeedback()
        {
            var campus = (CampusView)flow.Current;
            Panel.Open();
            Assert.That(Count, Is.Zero);
            Assert.That(campus.Gestures.enabled, Is.False);
            Input.text = "D1";
            Assert.That(Count, Is.EqualTo(4));
            yield return Capture("campus");
            Panel.NextCategory();
            Assert.That(Count, Is.EqualTo(1));
            yield return Capture("filter");
            Input.text = "unknownxyz";
            Assert.That(Count, Is.Zero);
            yield return Capture("empty");
            Assert.That(SceneManager.GetSceneByName("Building_Prototype").isLoaded, Is.False);
            Panel.Close();
            Panel.Open();
            Input.text = "Library";
            Inspect();
            Panel.Confirm();
            Assert.That(campus.MessageVisible, Is.True);
            campus.DismissMessage();
            Panel.Open();
            Input.text = "egitim sarayi";
            Inspect();
            Assert.That(flow.Busy, Is.False);
            Panel.Confirm();
            yield return Wait(() => !flow.Busy);
            Assert.That(flow.Current.GetComponent<BuildingNavigation>().Session.Destination, Is.Null);
        }

        [UnityTest]
        public IEnumerator SearchThroughRouteAndReturn()
        {
            Panel.Open();
            Input.text = "Prof. Cagla Sahin";
            Assert.That(Count, Is.EqualTo(2));
            yield return Capture("professor");
            Inspect();
            yield return Capture("confirmation");
            Assert.That(flow.Current, Is.TypeOf<CampusView>());
            Panel.Confirm();
            yield return Wait(() => !flow.Busy);
            var view = (BuildingView)flow.Current;
            var nav = view.GetComponent<BuildingNavigation>();
            var session = nav.Session;
            Assert.That(nav.ValidateDirectory(), Is.Null);
            Assert.That(session.Destination.Room.Metadata.code, Is.EqualTo("D102"));
            Assert.That(session.Mode, Is.EqualTo(SelectionMode.Origin));
            yield return Capture("retained");
            Panel.Open();
            Input.text = "Library";
            Assert.That(Count, Is.Zero);
            Input.text = "D301";
            yield return Capture("origin");
            Inspect();
            Assert.That(session.Origin, Is.Null);
            Panel.Confirm();
            Assert.That(view.SelectedFloor.Level, Is.EqualTo(2));
            Assert.That(session.Destination.Room.Metadata.code, Is.EqualTo("D102"));
            Assert.That(session.Route, Is.Null);
            nav.Navigate();
            yield return Wait(() => session.Status != CalculationStatus.Calculating);
            Assert.That(session.Route, Is.Not.Null);
            yield return Capture("route");
            var origin = session.Origin;
            Panel.Open();
            Input.text = "laboratory";
            yield return Capture("building");
            Inspect();
            Panel.Close();
            Assert.That(session.Route, Is.Not.Null);
            Panel.Open();
            Input.text = "D204";
            Inspect();
            Panel.Confirm();
            Assert.That(session.Origin, Is.SameAs(origin));
            Assert.That(session.Route, Is.Null);
            Assert.That(session.Destination.Room.Metadata.code, Is.EqualTo("D204"));
            Assert.That(nav.ConfirmSearch("missing", SelectionMode.Origin), Is.False);
            Assert.That(session.Origin, Is.SameAs(origin));
            view.BackToCampus();
            yield return Wait(() => !flow.Busy);
            Assert.That(session.Destination, Is.Null);
        }

        [UnityTest]
        public IEnumerator MissingBindingRestoresCampusAndExpires()
        {
            var campus = (CampusView)flow.Current;
            var selected = campus.Buildings.First(b => b.Definition.Supported);
            campus.EnterRoom(selected, "absent");
            yield return Wait(() => !flow.Busy);
            Assert.That(flow.Current, Is.SameAs(campus));
            Assert.That(flow.LastError, Does.Contain("Room unavailable"));
            flow.DismissError();
            campus.Select(selected);
            yield return Wait(() => !flow.Busy);
            Assert.That(flow.Current.GetComponent<BuildingNavigation>().Session.Destination, Is.Null);
        }

        private IEnumerator Capture(string name)
        {
            var camera=flow.Current.CameraRig.Camera; var old=camera.targetTexture; float aspect=camera.aspect;
            var target=new RenderTexture(720,1280,24); camera.targetTexture=target; camera.aspect=720f/1280;

            var canvases=Object.FindObjectsByType<Canvas>().Where(c=>c.enabled).ToArray();
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;}
            yield return null; yield return null; Canvas.ForceUpdateCanvases(); camera.Render(); var previous=RenderTexture.active; RenderTexture.active=target;
            var image=new Texture2D(720,1280,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0,0,720,1280),0,0);image.Apply();
            Directory.CreateDirectory("Logs/M3/Captures");File.WriteAllBytes("Logs/M3/Captures/"+name+".png",image.EncodeToPNG());
            RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;
            foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;}
            Object.Destroy(image);Object.Destroy(target);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            var scene = SceneManager.CreateScene("M3Cleanup");
            SceneManager.SetActiveScene(scene);
            foreach (var name in new[] { "Building_Prototype", "Campus", "Bootstrap" })
                if (SceneManager.GetSceneByName(name).isLoaded) yield return SceneManager.UnloadSceneAsync(name);
            Application.targetFrameRate = frameRate;
        }
    }
}
