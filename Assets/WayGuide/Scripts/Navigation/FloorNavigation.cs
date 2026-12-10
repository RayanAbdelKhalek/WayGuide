using System;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using WayGuide.Buildings;

namespace WayGuide.Navigation
{
    /// <summary>A unique agent type is the query namespace for this floor, independent of elevation or area slots.</summary>
    public sealed class FloorNavigation : MonoBehaviour
    {
        [Header("Fixed floor registration")]
        [SerializeField] private FloorPresentation floor;
        [SerializeField] private NavMeshSurface surface;
        [Header("Query validation")]
        [SerializeField, Min(.01f), Tooltip("Maximum snap distance in world metres. Does not provide floor isolation.")] private float snappingTolerance = .45f;
        [SerializeField] private Bounds localQueryBounds = new Bounds(Vector3.zero, new Vector3(30, 3, 25));
        public FloorPresentation Floor => floor;
        public NavMeshSurface Surface => surface;
        public float SnappingTolerance => snappingTolerance;
        public NavMeshQueryFilter Filter => new NavMeshQueryFilter { agentTypeID = surface.agentTypeID, areaMask = 1 };
        public bool Ready => floor != null && surface != null && surface.isActiveAndEnabled && surface.navMeshData != null &&
            surface.transform == floor.NavigationRoot && !floor.NavigationRoot.IsChildOf(floor.PresentationRoot);
        public Vector3 ToWorld(Vector3 local) => floor.NavigationRoot.TransformPoint(local);
        public Vector3 ToLocal(Vector3 world) => floor.NavigationRoot.InverseTransformPoint(world);
        /// <summary>Undo visual placement before querying the fixed navigation frame; never query with an exploded-world hit.</summary>
        public Vector3 VisualToLocal(Vector3 world) => floor.PresentationRoot.InverseTransformPoint(world);
        public bool TrySample(Vector3 local, out Vector3 sampled, float tolerance = -1)
        {
            sampled = default;
            if (!Ready || !Finite(local) || !localQueryBounds.Contains(local)) return false;
            foreach (var other in NavMeshSurface.activeSurfaces)
                if (other != surface && other.agentTypeID == surface.agentTypeID) return false;
            float radius = tolerance < 0 ? snappingTolerance : tolerance;
            if (!NavMesh.SamplePosition(ToWorld(local), out var hit, radius, Filter) ||
                Vector3.Distance(hit.position, ToWorld(local)) > radius + .001f) return false;
            sampled = ToLocal(hit.position);
            return localQueryBounds.Contains(sampled);
        }
        public bool TryPath(Vector3 from, Vector3 to, out Vector3[] corners, out float length)
        {
            corners = Array.Empty<Vector3>(); length = 0;
            if (!TrySample(from, out var a) || !TrySample(to, out var b)) return false;
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(ToWorld(a), ToWorld(b), Filter, path) || path.status != NavMeshPathStatus.PathComplete) return false;
            var world = path.corners;
            if (world.Length == 0 || Vector3.Distance(world[0], ToWorld(a)) > .08f || Vector3.Distance(world[world.Length - 1], ToWorld(b)) > .08f) return false;
            corners = new Vector3[world.Length];
            for (int i = 0; i < world.Length; i++)
            {
                corners[i] = ToLocal(world[i]);
                if (!localQueryBounds.Contains(corners[i]) || !NavMesh.SamplePosition(world[i], out var hit, .08f, Filter) || Vector3.Distance(hit.position, world[i]) > .08f) return false;
                // Preserve the engine's complete polygon-corridor corner path. A second raycast along
                // exact boundary vertices can falsely hit that same boundary due to floating-point rounding.
                if (i > 0) length += Vector3.Distance(world[i - 1], world[i]);
            }
            return true;
        }
        private static bool Finite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
    }
}
