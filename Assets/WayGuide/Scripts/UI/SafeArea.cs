using UnityEngine;

namespace WayGuide.UI
{
    [DefaultExecutionOrder(-300)]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private RectTransform rect;
        private Rect previous;
        private Vector2 previousSize;
        private void Awake() { rect = (RectTransform)transform; Update(); }
        public static Rect Normalize(Rect safe, Vector2 size)
        {
            if (size.x <= 0 || size.y <= 0 || safe.width <= 0 || safe.height <= 0) return new Rect(0,0,1,1);
            return Rect.MinMaxRect(Mathf.Clamp01(safe.xMin/size.x),Mathf.Clamp01(safe.yMin/size.y),
                Mathf.Clamp01(safe.xMax/size.x),Mathf.Clamp01(safe.yMax/size.y));
        }
        private void Update()
        {
            var size = new Vector2(Screen.width, Screen.height);
            var safe = Screen.safeArea;
            if (safe == previous && size == previousSize) return;
            previous = safe; previousSize = size;
            var bounds = Normalize(safe,size);
            rect.anchorMin = bounds.min;
            rect.anchorMax = bounds.max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
