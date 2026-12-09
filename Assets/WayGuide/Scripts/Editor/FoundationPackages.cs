using System;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace WayGuide.Editor
{
    /// <summary>Explicit, batch-only installation of the approved M0 package additions.</summary>
    public static class FoundationPackages
    {
        private static AddAndRemoveRequest request;
        private static double deadline;

        public static void Install()
        {
            if (!Application.isBatchMode)
                throw new InvalidOperationException("Run this one-time installer in batch mode.");

            // Localization's offline transitive dependencies were approved by the owner.
            request = Client.AddAndRemove(new[]
            {
                "com.unity.ai.navigation",
                "com.unity.localization@1.5.14",
                "com.unity.test-framework@1.8.0"
            });
            deadline = EditorApplication.timeSinceStartup + 600;
            EditorApplication.update += Poll;
        }

        private static void Poll()
        {
            if (!request.IsCompleted)
            {
                if (EditorApplication.timeSinceStartup > deadline)
                {
                    Debug.LogError("WayGuide package resolution timed out.");
                    EditorApplication.Exit(2);
                }
                return;
            }

            EditorApplication.update -= Poll;
            if (request.Status != StatusCode.Success)
            {
                Debug.LogError(request.Error?.message);
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("WayGuide packages resolved: " + string.Join(", ",
                request.Result.Select(package => package.name + "@" + package.version)));
            EditorApplication.Exit(0);
        }
    }
}
