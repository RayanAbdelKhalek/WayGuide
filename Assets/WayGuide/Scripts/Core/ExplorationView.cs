using UnityEngine;
using WayGuide.Camera;

namespace WayGuide.Core
{
    public abstract class ExplorationView : MonoBehaviour
    {
        [SerializeField] protected MapCamera cameraRig;
        [SerializeField] protected PointerGestures gestures;
        [SerializeField] private AudioListener audioListener;
        [SerializeField] private Canvas interfaceCanvas;
        public UI.DirectoryPanel Directory => interfaceCanvas.GetComponentInChildren<UI.DirectoryPanel>(true);
        public void Settings() => Flow.GetComponent<UI.MobileMenu>().Open();
        public MapCamera CameraRig => cameraRig;
        public PointerGestures Gestures => gestures;
        protected SceneFlow Flow { get; private set; }
        public virtual void Bind(SceneFlow flow) { Flow = flow; }
        public void SetInteraction(bool allowed)
        {
            cameraRig.InteractionEnabled = allowed;
            gestures.Cancel(); gestures.enabled = allowed;
            cameraRig.StopMotion();
            if (interfaceCanvas != null) interfaceCanvas.GetComponent<CanvasGroup>().interactable = allowed;
        }
        public void SetVisible(bool visible)
        {
            cameraRig.Camera.enabled = visible;
            audioListener.enabled = visible;
            if (interfaceCanvas != null) interfaceCanvas.enabled = visible;
        }
        protected virtual void Update() { cameraRig.SetDragging(gestures.Interacting); }
    }
}
