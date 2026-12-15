using TMPro;
using UnityEngine;

namespace WayGuide.UI
{
    [CreateAssetMenu(menuName="WayGuide/Mobile theme")]
    public sealed class MobileTheme : ScriptableObject
    {
        public Color primary = new Color32(134,31,65,255), dark = new Color32(96,21,46,255),
            background = new Color32(244,245,247,255), surface = Color.white,
            ink = new Color32(32,33,36,255), secondary = new Color32(112,117,122,255),
            border = new Color32(218,220,224,255), success = new Color32(0,104,75,255),
            error = new Color32(166,32,28,255), selected = new Color32(255,222,230,255);
        public Color disabled = new Color(.65f,.65f,.65f,.55f);
        public TMP_FontAsset regular, semibold;
        public Sprite rounded;
        [Min(16)] public float heading = 34, body = 25, control = 23, small = 21;
        [Range(0,24)] public int padding = 10;
        [Range(0,20)] public float gap = 8;
    }
}
