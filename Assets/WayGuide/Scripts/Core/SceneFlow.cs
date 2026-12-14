using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using WayGuide.Camera;
using WayGuide.Data;

namespace WayGuide.Core
{
    /// <summary>One Bootstrap-owned transition coordinator. Keeps the source until the destination is usable.</summary>
    public sealed class SceneFlow : MonoBehaviour
    {
        [Header("Persistent Bootstrap Canvas")]
        [SerializeField] private CanvasGroup loadingScreen;
        [SerializeField] private TMP_Text loadingText;
        [SerializeField] private GameObject errorPanel;
        [SerializeField] private TMP_Text errorText;
        [Header("Transition timing (seconds)")]
        [SerializeField, Min(0)] private float fadeDuration = .2f;
        [SerializeField, Min(0)] private float approachDuration = .3f;
        private string campusPath;
        private CameraState campusState;
        private bool hasCampusState;
        public bool Busy { get; private set; }
        public ExplorationView Current { get; private set; }
        public string LastError { get; private set; }
        /// <summary>Future session cleanup hook, invoked only after a successful return.</summary>
        public event Action ReturnedToCampus;
        private void Awake()
        { loadingScreen.alpha = 0; loadingScreen.blocksRaycasts = false; errorPanel.SetActive(false); }
        public void AttachInitial(Scene scene)
        { campusPath = scene.path; Current = FindView(scene); Current?.Bind(this); }
        public static ExplorationView FindView(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            { var view = root.GetComponentInChildren<ExplorationView>(true); if (view != null) return view; }
            return null;
        }
        public bool Enter(BuildingDefinition building, Vector3 focus, string roomId = null)
        {
            if (Busy || Current == null || building == null || !building.Supported) return false;
            if (!building.IsValid || !Application.CanStreamedLevelBeLoaded(building.ScenePath))
            { ShowError("The building scene is unavailable. Please return to the campus and try again."); return false; }
            campusState = Current.CameraRig.Capture(); hasCampusState = true;
            Begin(building.ScenePath, false, focus, building.Id, roomId); return true;
        }
        public bool ReturnToCampus()
        {
            if (Busy || Current == null || Current.gameObject.scene.path == campusPath) return false;
            if (!Application.CanStreamedLevelBeLoaded(campusPath)) { ShowError("The campus scene is unavailable."); return false; }
            Begin(campusPath, true, Vector3.zero); return true;
        }
        private void Begin(string path, bool returning, Vector3 focus, string buildingId = null, string roomId = null)
        { Busy = true; Current.SetInteraction(false); errorPanel.SetActive(false); StartCoroutine(Transition(path, returning, focus, buildingId, roomId)); }
        private IEnumerator Transition(string path, bool returning, Vector3 focus, string buildingId, string roomId)
        {
            var source = Current;
            // Retain the source scene until the destination has a usable view, allowing recovery without reconstructing it.
            if (!returning) yield return source.CameraRig.Approach(focus, approachDuration);
            loadingText.text = returning ? "Returning to campus…" : "Opening building…";
            loadingScreen.blocksRaycasts = true;
            yield return Fade(1);
            source.SetVisible(false);
            AsyncOperation operation = null;
            try { operation = SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive); }
            catch (Exception ex) { LastError = ex.Message; }
            if (operation != null) yield return operation;
            var destinationScene = SceneManager.GetSceneByPath(path);
            var destination = destinationScene.isLoaded ? FindView(destinationScene) : null;
            // Coroutine-local IDs expire on every exit. Wait for Start before selecting a floor.
            if (destination != null && roomId != null) yield return null;
            var target = destination as Buildings.BuildingView;
            var navigation = target ? target.GetComponent<Navigation.BuildingNavigation>() : null;
            if (destination == null || (roomId != null && (!navigation || !target.Definition || target.Definition.Id != buildingId ||
                !navigation.ConfirmSearch(roomId, Navigation.SelectionMode.Destination))))
            {
                if (destinationScene.isLoaded) yield return SceneManager.UnloadSceneAsync(destinationScene);
                source.SetVisible(true);
                if (!returning && hasCampusState) source.CameraRig.Restore(campusState);
                yield return Fade(0); loadingScreen.blocksRaycasts = false; Busy = false;
                source.SetInteraction(true); ShowError(roomId == null ? "Unable to open the map. Your previous view has been restored." : "Room unavailable. Check the directory and floor binding.");
                yield break;
            }
            destination.Bind(this); destination.SetInteraction(false);
            if (roomId != null) navigation.SetOrigin();
            Current = destination;
            SceneManager.SetActiveScene(destinationScene);
            if (returning && hasCampusState) destination.CameraRig.Restore(campusState);
            yield return SceneManager.UnloadSceneAsync(source.gameObject.scene);
            if (returning) ReturnedToCampus?.Invoke();
            yield return Fade(0);
            loadingScreen.blocksRaycasts = false; Busy = false; destination.SetInteraction(true);
        }
        private IEnumerator Fade(float alpha)
        {
            float start = loadingScreen.alpha;
            for (float time = 0; time < fadeDuration; time += Time.unscaledDeltaTime)
            { loadingScreen.alpha = Mathf.Lerp(start, alpha, time / fadeDuration); yield return null; }
            loadingScreen.alpha = alpha;
        }
        private void ShowError(string message) { LastError = message; errorText.text = message; errorPanel.SetActive(true); }
        public void DismissError() => errorPanel.SetActive(false);
    }
}
