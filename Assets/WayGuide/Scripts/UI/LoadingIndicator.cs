using UnityEngine;

namespace WayGuide.UI
{
    /// <summary>A rotating stroke signals work without estimating progress.</summary>
    public sealed class LoadingIndicator : MonoBehaviour
    {
        [SerializeField, Min(1)] private float degreesPerSecond = 180;
        private CanvasGroup screen;
        private void Awake() => screen = GetComponentInParent<CanvasGroup>();
        private void Update()
        {
            if (screen.alpha > 0) transform.Rotate(0,0,-degreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
