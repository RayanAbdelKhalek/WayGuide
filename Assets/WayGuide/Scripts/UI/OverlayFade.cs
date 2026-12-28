using UnityEngine;
using WayGuide.Core;

namespace WayGuide.UI
{
    /// <summary>Fade in the saved overlay. Dismiss synchronously so input ownership never lags.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class OverlayFade : MonoBehaviour
    {
        private CanvasGroup group;
        private float time;
        private void OnEnable()
        {
            group = GetComponent<CanvasGroup>();
            time = group.alpha = 0;
        }
        private void Update()
        {
            if (group.alpha >= 1) return;
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.SmoothStep(0,1,time / AppSettings.Current.theme.overlaySeconds);
        }
    }
}
