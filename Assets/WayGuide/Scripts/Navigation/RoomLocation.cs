using System;
using UnityEngine;

namespace WayGuide.Navigation
{
    /// <summary>Physical data stays in the scene. The loaded directory supplies all descriptive text.</summary>
    public sealed class RoomLocation : MonoBehaviour
    {
        [SerializeField] private string stableId;
        public Data.Poi Metadata { get; private set; }
        public bool Selectable => selectionColliders != null && Array.Exists(selectionColliders, c => c != null);
        public void Bind(Data.Poi entry)
        {
            Metadata = entry;
            if (labelAnchor) labelAnchor.GetComponent<TMPro.TMP_Text>().text = DisplayName;
        }
        // Keep the anchor usable for geometry queries even while overview hides its text.
        public void ShowLabel(bool visible)
        {
            if (!labelAnchor) return;
            var text = labelAnchor.GetComponent<TMPro.TMP_Text>();
            text.enabled = visible && Metadata?.awaitingPlacement != true && (!Core.AppSettings.Current || Core.AppSettings.Current.Rooms);
            if (Metadata != null) text.text = Core.AppSettings.RoomName(Metadata);
        }
        [SerializeField] private FloorNavigation floor;
        [SerializeField] private Transform[] entrances;
        [SerializeField] private Collider[] selectionColliders;
        [SerializeField] private Transform labelAnchor;
        [SerializeField] private bool publiclyTraversable;
        [SerializeField] private GameObject highlight;
        public string Id => stableId;
        public string DisplayName => Metadata?.displayName ?? "Unknown room";
        public string Category => Metadata?.category?.displayName ?? "";
        public FloorNavigation Floor => floor;
        public Transform[] Entrances => entrances;
        public bool PubliclyTraversable => publiclyTraversable;
        public bool Owns(Collider value) => selectionColliders != null && Array.IndexOf(selectionColliders, value) >= 0;
        public void Highlight(bool value) { if (highlight != null) highlight.SetActive(value); }
        public Vector3 EntranceLocal(int index) => floor.Floor.PresentationRoot.InverseTransformPoint(entrances[index].position);
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            if (entrances == null) return;
            foreach (var entrance in entrances) if (entrance != null) { Gizmos.DrawSphere(entrance.position, .16f); Gizmos.DrawLine(transform.position, entrance.position); }
        }
    }
}
