using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WayGuide.Camera;

namespace WayGuide.Editor
{
    /// <summary>Explicit one-time M2.1 migration. Existing GUIDs, camera references and tuned pan values are retained.</summary>
    public static class CameraSetup
    {
        public static void ApplyMilestone21()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run this migration once with the project closed.");
            foreach (string name in new[] { "Campus", "Building_Prototype" })
            {
                var scene = EditorSceneManager.OpenScene("Assets/WayGuide/Scenes/" + name + ".unity");
                var rig = UnityEngine.Object.FindAnyObjectByType<MapCamera>();
                var serialized = new SerializedObject(rig);
                // The old pan field controlled both devices; preserve that value when separating them.
                serialized.FindProperty("touchPanSensitivity").floatValue = serialized.FindProperty("mousePanSensitivity").floatValue;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rig);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("M2.1 camera settings saved; existing scene references preserved.");
        }
    }
}
