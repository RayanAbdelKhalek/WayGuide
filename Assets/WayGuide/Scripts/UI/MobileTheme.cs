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
        [Header("Sliced surfaces and elevation")]
        public Sprite rounded, shadow;
        [Min(1)] public float smallRadius = 18, cardRadius = 36, sheetRadius = 48, pillRadius = 56;
        public Color elevation = new Color(.07f,.09f,.14f,.16f);
        public Color tint = new Color32(249,234,240,255);
        [Header("Canvas units")]
        [Min(24)] public float iconSize = 42, touchSize = 88;
        [Range(0,48)] public float listInset = 24;
        [Header("Unscaled seconds")]
        [Range(.05f,.4f)] public float feedbackSeconds = .1f, sheetSeconds = .24f, overlaySeconds = .2f;
        [Header("Typography")]
        [Min(16)] public float heading = 34, body = 25, control = 23, small = 21;
        [Range(0,24)] public int padding = 10;
        [Range(0,20)] public float gap = 8;
    }
}
