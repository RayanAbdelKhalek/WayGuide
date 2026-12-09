using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using WayGuide.Core;

namespace WayGuide.Editor
{
    /// <summary>One-time authoring tool. Never overwrites existing foundation scenes.</summary>
    public static class FoundationSetup
    {
        private const string SceneFolder = "Assets/WayGuide/Scenes/";

        public static void Create()
        {
            if (!Application.isBatchMode)
                throw new InvalidOperationException("Run setup in batch mode with the project closed.");

            string[] names = { "Bootstrap", "Campus", "Building_Prototype" };
            foreach (var name in names)
                if (File.Exists(SceneFolder + name + ".unity"))
                    throw new InvalidOperationException("Setup refuses to overwrite: " + name);

            PlayerSettings.productName = "WayGuide";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.wayguide.app");
            EditorSettings.serializationMode = SerializationMode.ForceText;
            UnityEditor.VersionControlSettings.mode = "Visible Meta Files";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                "Assets/Settings/Mobile_RPAsset.asset");
            if (pipeline == null) throw new InvalidOperationException("Existing mobile URP asset is missing.");
            GraphicsSettings.defaultRenderPipeline = pipeline;

            var bootstrap = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Application", typeof(ApplicationBootstrap));
            EditorSceneManager.SaveScene(bootstrap, SceneFolder + "Bootstrap.unity");

            CreateContentScene("Campus");
            CreateContentScene("Building_Prototype");

            EditorBuildSettings.scenes = Array.ConvertAll(names,
                name => new EditorBuildSettingsScene(SceneFolder + name + ".unity", true));
            EditorSceneManager.OpenScene(SceneFolder + "Bootstrap.unity", OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("WayGuide M0 scenes and settings saved. Android module supported: " +
                BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android));
        }

        private static void CreateContentScene(string name)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera", typeof(UnityEngine.Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetPositionAndRotation(new Vector3(0, 17.32f, -10), Quaternion.Euler(60, 0, 0));
            var camera = cameraObject.GetComponent<UnityEngine.Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(244, 245, 247, 255);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 200;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            var lightObject = new GameObject("Directional Light", typeof(Light));
            lightObject.GetComponent<Light>().type = LightType.Directional;
            lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);
            EditorSceneManager.SaveScene(scene, SceneFolder + name + ".unity");
        }
    }
}
