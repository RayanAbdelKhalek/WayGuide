using UnityEngine;
using UnityEngine.UI;
using WayGuide.Core;

namespace WayGuide.UI
{
    /// <summary>The knob position communicates state even without color.</summary>
    public sealed class SwitchIndicator : MonoBehaviour
    {
        public enum Setting { Haptics, Buildings, Rooms, Motion }
        public Setting setting;
        public Image track;
        public RectTransform knob;
        public void Refresh()
        {
            var owner = AppSettings.Current;
            bool on = setting switch {
                Setting.Haptics => owner.Haptics, Setting.Rooms => owner.Rooms,
                Setting.Buildings => owner.Buildings, _ => owner.Motion };
            track.color = on ? owner.theme.primary : owner.theme.secondary;
            float offset = (track.rectTransform.rect.width - track.rectTransform.rect.height) * .5f;
            knob.anchoredPosition = new Vector2(on ? offset : -offset,0);
        }
    }
}
