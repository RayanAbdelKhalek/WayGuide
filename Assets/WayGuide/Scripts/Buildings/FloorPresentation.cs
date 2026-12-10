using System;
using UnityEngine;

namespace WayGuide.Buildings
{
    /// <summary>Registers a floor's identity, fixed navigation frame and movable visual frame, with cached framing bounds.</summary>
    public sealed class FloorPresentation : MonoBehaviour
    {
        [Header("Floor identity")]
        [SerializeField] private string stableId;
        [SerializeField] private string displayName;
        [SerializeField] private int level;
        [Header("Coordinate registration")]
        [SerializeField] private Transform navigationRoot;
        [SerializeField] private Transform presentationRoot;
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Collider[] selectionColliders;
        [SerializeField] private Transform labelAnchor;
        [Header("Framing bounds")]
        [SerializeField] private bool calculateModelBounds = true;
        [SerializeField] private Bounds framingBounds = new Bounds(Vector3.zero, new Vector3(20, 2, 14));
        private Vector3 restPosition;
        private bool initialized;
        public string Id => stableId;
        public string DisplayName => displayName;
        public int Level => level;
        public Transform PresentationRoot => presentationRoot;
        public Transform NavigationRoot => navigationRoot;
        public Transform LabelAnchor => labelAnchor;
        public bool IsValid => !string.IsNullOrWhiteSpace(stableId) && !string.IsNullOrWhiteSpace(displayName) &&
            modelRoot != null && presentationRoot != null && navigationRoot != null &&
            !navigationRoot.IsChildOf(presentationRoot) && modelRoot.IsChildOf(presentationRoot) && selectionColliders.Length > 0;
        public void Initialize()
        {
            if (initialized) return;
            initialized = true; restPosition = presentationRoot.localPosition;
            if (!calculateModelBounds) return;
            bool first = true;
            foreach (var renderer in modelRoot.GetComponentsInChildren<Renderer>(true))
                for (int i = 0; i < 8; i++)
                {
                    var point = presentationRoot.InverseTransformPoint(Camera.MapCamera.BoundsCorner(renderer.bounds, i));
                    if (first) { framingBounds = new Bounds(point, Vector3.zero); first = false; }
                    else framingBounds.Encapsulate(point);
                }
        }
        public Bounds WorldBounds
        {
            get
            {
                var bounds = new Bounds(presentationRoot.TransformPoint(Camera.MapCamera.BoundsCorner(framingBounds, 0)), Vector3.zero);
                for (int i = 1; i < 8; i++) bounds.Encapsulate(presentationRoot.TransformPoint(Camera.MapCamera.BoundsCorner(framingBounds, i)));
                return bounds;
            }
        }
        public bool Owns(Collider collider) => Array.IndexOf(selectionColliders, collider) >= 0;
        public void RestorePresentation() { presentationRoot.localPosition = restPosition; }
        public Vector3 VisualToNavigation(Vector3 point) => navigationRoot.TransformPoint(presentationRoot.InverseTransformPoint(point));
    }
}
