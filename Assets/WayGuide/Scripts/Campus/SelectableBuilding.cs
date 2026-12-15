using TMPro;
using UnityEngine;
using WayGuide.Data;

namespace WayGuide.Campus
{
    public sealed class SelectableBuilding : MonoBehaviour
    {
        [SerializeField] private BuildingDefinition definition;
        [SerializeField] private Collider[] selectionColliders;
        [SerializeField] private Transform labelAnchor;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Renderer[] tintedRenderers;
        [SerializeField] private GameObject outline;
        [SerializeField] private Color pressedTint = new Color(.52f, .12f, .25f);
        private MaterialPropertyBlock block;
        public BuildingDefinition Definition => definition;
        public Vector3 Focus => transform.position;
        public bool Owns(Collider candidate) => System.Array.IndexOf(selectionColliders, candidate) >= 0;
        private void Awake()
        { block = new MaterialPropertyBlock(); label.text = definition.DisplayName; SetFeedback(false); }
        private void OnEnable()
        {
            if (!Core.AppSettings.Current) return;
            Core.AppSettings.Current.Changed += Refresh;
            Refresh();
        }
        private void OnDisable() { if (Core.AppSettings.Current) Core.AppSettings.Current.Changed -= Refresh; }
        private void Refresh()
        {
            label.text = Core.AppSettings.Building(definition);
            SetLabelsVisible(Core.AppSettings.Current.Buildings);
        }
        public void SetLabelsVisible(bool visible) => label.enabled = visible;
        public void SetFeedback(bool selected)
        {
            outline.SetActive(selected);
            foreach (var renderer in tintedRenderers)
            {
                if (selected) { block.SetColor("_BaseColor", pressedTint); renderer.SetPropertyBlock(block); }
                else renderer.SetPropertyBlock(null);
            }
        }
    }
}
