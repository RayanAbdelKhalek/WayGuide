using UnityEngine;

namespace WayGuide.Data
{
    [CreateAssetMenu(menuName = "WayGuide/POI Category")]
    public sealed class PoiCategory : ScriptableObject
    {
        public string stableId, displayName, english, turkish;
        public string[] aliases;
        public Color color = Color.white;
        public Sprite icon;
    }
}
