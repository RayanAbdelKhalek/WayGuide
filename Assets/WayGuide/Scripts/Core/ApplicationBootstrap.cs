using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WayGuide.Core
{
    /// <summary>Starts the application while retaining Bootstrap as the shared-services scene.</summary>
    [DisallowMultipleComponent]
    public sealed class ApplicationBootstrap : MonoBehaviour
    {
        [SerializeField, Min(1)] private int targetFrameRate = 60;
        [SerializeField, Tooltip("Enabled content scene path from Build Profiles. Keep Bootstrap loaded.")]
        private string initialScenePath = "Assets/WayGuide/Scenes/Campus.unity";

        private IEnumerator Start()
        {
            Application.targetFrameRate = Mathf.Max(1, targetFrameRate);
            if (string.IsNullOrWhiteSpace(initialScenePath) ||
                !Application.CanStreamedLevelBeLoaded(initialScenePath))
            {
                Debug.LogError("Bootstrap requires an enabled initial scene in Build Profiles.", this);
                yield break;
            }

            var contentScene = SceneManager.GetSceneByPath(initialScenePath);
            if (!contentScene.isLoaded)
            {
                yield return SceneManager.LoadSceneAsync(initialScenePath, LoadSceneMode.Additive);
                contentScene = SceneManager.GetSceneByPath(initialScenePath);
            }
            SceneManager.SetActiveScene(contentScene);
            var sceneFlow = GetComponent<SceneFlow>();
            if (sceneFlow != null) sceneFlow.AttachInitial(contentScene);
        }
    }
}
