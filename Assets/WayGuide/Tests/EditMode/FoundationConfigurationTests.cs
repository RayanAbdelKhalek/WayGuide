using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using WayGuide.Core;

namespace WayGuide.Tests.EditMode
{
    public sealed class FoundationConfigurationTests
    {
        [Test]
        public void BuildScenesHaveBootstrapEntryAndBothContentScenes()
        {
            CollectionAssert.AreEqual(new[]
            {
                "Assets/WayGuide/Scenes/Bootstrap.unity",
                "Assets/WayGuide/Scenes/Campus.unity",
                "Assets/WayGuide/Scenes/Building_Prototype.unity"
            }, EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path));
        }

        [Test]
        public void SavedScenesHaveNoMissingScriptsAndExactlyOneBootstrap()
        {
            var bootstrapCount = 0;
            foreach (var entry in EditorBuildSettings.scenes.Where(scene => scene.enabled))
            {
                Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path), Is.Not.Null);
                var scene = EditorSceneManager.OpenPreviewScene(entry.path);
                try
                {
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        bootstrapCount += root.GetComponentsInChildren<ApplicationBootstrap>(true).Length;
                        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                            Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject),
                                Is.Zero, entry.path + ": " + transform.name);
                    }
                }
                finally
                {
                    EditorSceneManager.ClosePreviewScene(scene);
                }
            }
            Assert.That(bootstrapCount, Is.EqualTo(1));
        }

        [Test]
        public void PortraitAndSerializationConfigurationMatchesFoundation()
        {
            Assert.That(PlayerSettings.productName, Is.EqualTo("WayGuide"));
            Assert.That(PlayerSettings.defaultInterfaceOrientation, Is.EqualTo(UIOrientation.Portrait));
            Assert.That(PlayerSettings.allowedAutorotateToLandscapeLeft, Is.False);
            Assert.That(PlayerSettings.allowedAutorotateToLandscapeRight, Is.False);
            Assert.That(PlayerSettings.allowedAutorotateToPortraitUpsideDown, Is.False);
            Assert.That(EditorSettings.serializationMode, Is.EqualTo(SerializationMode.ForceText));
            Assert.That(UnityEditor.VersionControlSettings.mode, Is.EqualTo("Visible Meta Files"));
            Assert.That(PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android),
                Is.EqualTo("com.wayguide.app"));
#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
            Assert.Fail("Only the new Input System should be active.");
#endif
        }

        [Test]
        public void UniversalPipelineHasValidDefaultAndQualityRenderers()
        {
            Assert.That(GraphicsSettings.defaultRenderPipeline, Is.TypeOf<UniversalRenderPipelineAsset>());
            for (var index = 0; index < QualitySettings.names.Length; index++)
            {
                var pipeline = QualitySettings.GetRenderPipelineAssetAt(index) as UniversalRenderPipelineAsset;
                Assert.That(pipeline, Is.Not.Null, QualitySettings.names[index]);
                Assert.That(pipeline.scriptableRenderer, Is.Not.Null, QualitySettings.names[index]);
            }
        }
    }
}
