using UnityEngine;

namespace WayGuide.Data
{
    [CreateAssetMenu(menuName = "WayGuide/Building")]
    public sealed class BuildingDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField] private bool supported;
        [SerializeField, Tooltip("Full scene asset path included in Build Profiles.")]
        private string scenePath;
        [Header("Offline search")]
        public string english, turkish;
        public string[] aliases;
        public BuildingDirectory directory;
        public string Id => stableId;
        public string DisplayName => displayName;
        public bool Supported => supported;
        public string ScenePath => scenePath;
        public bool IsValid => !string.IsNullOrWhiteSpace(stableId) && !string.IsNullOrWhiteSpace(displayName) &&
            (!supported || (!string.IsNullOrWhiteSpace(scenePath) && scenePath.EndsWith(".unity")));
    }
}
