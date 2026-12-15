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

        [SerializeField] private FramePolicy policy = new();
        private SceneFlow flow;
        private bool paused;
        private void OnApplicationPause(bool value) { paused = value; policy.Interrupt(); }
        private void OnApplicationFocus(bool value) => policy.Interrupt();
        private void Update()
        {
            if (policy.Sample(Time.unscaledDeltaTime, paused || !Application.isFocused || !flow || flow.Busy))
            {
                Application.targetFrameRate = Mathf.Clamp(policy.fallback,15,Application.targetFrameRate);
                GetComponent<UI.MobileMenu>().Refresh();
            }
        }

        private IEnumerator Start()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Request visible system bars. Android retains control of edge-to-edge behavior.
            Screen.fullScreen = false;
#endif
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate,30,120);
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
            flow = GetComponent<SceneFlow>();
            flow.AttachInitial(contentScene);
            GetComponent<UI.MobileMenu>().Begin();
        }
    }
}
