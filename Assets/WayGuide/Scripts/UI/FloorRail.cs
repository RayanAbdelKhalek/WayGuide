using UnityEngine;

namespace WayGuide.UI
{
    /// <summary>Reserve room for the visible sheet. Extra floors remain reachable by scrolling.</summary>
    public sealed class FloorRail : MonoBehaviour
    {
        public RectTransform rail, layers, content;
        public BottomSheet sheet;
        [Min(0)] public float gap = 16;
        private void LateUpdate()
        {
            float top = -layers.anchoredPosition.y + layers.rect.height*.5f + gap;
            float bottom = sheet.panel.gameObject.activeSelf ? sheet.Height : 0;
            float height = Mathf.Min(content.rect.height,Mathf.Max(90,sheet.safe.rect.height - top - bottom - gap));
            if (Mathf.Approximately(rail.rect.height,height) && Mathf.Approximately(rail.anchoredPosition.y,-top-height*.5f)) return;
            rail.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);
            rail.anchoredPosition = new Vector2(layers.anchoredPosition.x,-top-height*.5f);
        }
    }
}
