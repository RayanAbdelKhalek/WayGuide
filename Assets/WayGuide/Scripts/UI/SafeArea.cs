using UnityEngine;

namespace WayGuide.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private RectTransform rect;
        private Rect previous;
        private Vector2 previousSize;
        private void Awake() { rect = (RectTransform)transform; }
        private void Update()
        {
            var size = new Vector2(Screen.width, Screen.height);
            var safe = Screen.safeArea;
            if (safe == previous && size == previousSize) return;
            previous = safe; previousSize = size;
            rect.anchorMin = new Vector2(safe.xMin / size.x, safe.yMin / size.y);
            rect.anchorMax = new Vector2(safe.xMax / size.x, safe.yMax / size.y);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
