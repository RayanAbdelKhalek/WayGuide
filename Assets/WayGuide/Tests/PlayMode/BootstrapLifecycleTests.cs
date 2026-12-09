using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WayGuide.Core;

namespace WayGuide.Tests.PlayMode
{
    public sealed class BootstrapLifecycleTests
    {
        private int previousFrameRate;

        [UnitySetUp]
        public IEnumerator StartApplication()
        {
            previousFrameRate = Application.targetFrameRate;
            yield return SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            var deadline = Time.realtimeSinceStartup + 15;
            while (SceneManager.GetActiveScene().name != "Campus" && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Campus"), "Bootstrap startup timed out.");
        }

        [UnityTest]
        public IEnumerator StartupKeepsBootstrapLoadsCampusAndTargets60Fps()
        {
            var startingFrame = Time.frameCount;
            yield return null;
            yield return null;
            Assert.That(Time.frameCount, Is.GreaterThan(startingFrame));
            Assert.That(SceneManager.GetSceneByName("Bootstrap").isLoaded, Is.True);
            Assert.That(SceneManager.GetSceneByName("Campus").isLoaded, Is.True);
            Assert.That(Object.FindObjectsByType<ApplicationBootstrap>().Length, Is.EqualTo(1));
            Assert.That(Application.targetFrameRate, Is.EqualTo(60));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator BootstrapSurvivesContentUnloadAndReplacement()
        {
            var application = Object.FindAnyObjectByType<ApplicationBootstrap>();
            // Exercise the persistence contract, not a future scene transition implementation.
            yield return SceneManager.UnloadSceneAsync("Campus");
            yield return SceneManager.LoadSceneAsync("Building_Prototype", LoadSceneMode.Additive);
            Assert.That(application != null, Is.True);
            Assert.That(SceneManager.GetSceneByName("Bootstrap").isLoaded, Is.True);
            yield return SceneManager.UnloadSceneAsync("Building_Prototype");
            yield return SceneManager.LoadSceneAsync("Campus", LoadSceneMode.Additive);
            Assert.That(application != null, Is.True);
            Assert.That(Object.FindObjectsByType<ApplicationBootstrap>().Length, Is.EqualTo(1));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            var emptyScene = SceneManager.CreateScene("FoundationTestCleanup");
            SceneManager.SetActiveScene(emptyScene);
            foreach (var name in new[] { "Campus", "Building_Prototype", "Bootstrap" })
            {
                var scene = SceneManager.GetSceneByName(name);
                if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            }
            Application.targetFrameRate = previousFrameRate;
        }
    }
}
