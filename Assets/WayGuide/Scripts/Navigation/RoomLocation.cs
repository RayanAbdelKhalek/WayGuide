using System;
using UnityEngine;

namespace WayGuide.Navigation
{
    /// <summary>Physical binding by stable directory ID. Temporary labels are replaced by directory metadata in M3.</summary>
    public sealed class RoomLocation : MonoBehaviour
    {
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField] private string category;
        [SerializeField] private FloorNavigation floor;
        [SerializeField] private Transform[] entrances;
        [SerializeField] private Collider[] selectionColliders;
        [SerializeField] private Transform labelAnchor;
        [SerializeField] private bool publiclyTraversable;
        [SerializeField] private GameObject highlight;
        public string Id => stableId;
        public string DisplayName => displayName;
        public string Category => category;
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
