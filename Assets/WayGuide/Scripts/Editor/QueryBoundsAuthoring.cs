using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using WayGuide.Navigation;

namespace WayGuide.Editor
{
    /// <summary>Read floor bake sources without touching the surface or its baked data.</summary>
    public static class QueryBoundsAuthoring
    {
        private const string Property = "localQueryBounds";

        public static Bounds Read(FloorNavigation floor) =>
            new SerializedObject(floor).FindProperty(Property).boundsValue;

        // Only called after the Manager confirms the complete preview.
        public static void Apply(FloorNavigation floor, Bounds bounds)
        {
            var data = new SerializedObject(floor);
            data.FindProperty(Property).boundsValue = bounds;
            data.ApplyModifiedProperties();
        }

        public static bool TryCalculate(FloorNavigation floor, Vector3 padding, out Bounds result,
            out string problem, BuildingChecks validation = null)
        {
            result = default;
            problem = "Check the fixed root, floor agent and child Physics Colliders on Ignore Raycast.";
            if (!floor || !floor.Floor || !floor.Surface || !floor.Surface.isActiveAndEnabled) return false;
            var surface = floor.Surface;
            var root = floor.Floor.NavigationRoot;
            var visual = floor.Floor.PresentationRoot;
            if (!root || !visual || root.IsChildOf(visual) || visual.IsChildOf(root) ||
                surface.transform != root || surface.collectObjects != CollectObjects.Children ||
                surface.useGeometry != NavMeshCollectGeometry.PhysicsColliders || surface.layerMask.value != (1 << 2) ||
                surface.agentTypeID == -1 || NavMesh.GetSettingsByID(surface.agentTypeID).agentTypeID != surface.agentTypeID)
                return false;

            problem = "Use finite, non-negative padding.";
            if (!float.IsFinite(padding.sqrMagnitude) || Mathf.Min(padding.x,padding.y,padding.z) < 0) return false;
            var current = Read(floor);
            bool found = false;
            foreach (var source in Sources(surface))
            {
                if (source.component is not Collider collider || !collider.enabled || collider.isTrigger ||
                    collider.GetComponentInParent<FloorNavigation>() != floor ||
                    collider.GetComponentInParent<RoomLocation>() ||
                    (surface.ignoreNavMeshAgent && collider.GetComponent<NavMeshAgent>()) ||
                    (surface.ignoreNavMeshObstacle && collider.GetComponent<NavMeshObstacle>())) continue;

                // Transform the original shape, not its world AABB. A rotated floor would
                // otherwise gain the empty corners of that box a second time.
                var local = new Bounds(Vector3.zero, source.size);
                if (source.sourceObject is Mesh mesh) local = mesh.bounds;
                else if (source.sourceObject is TerrainData terrain) local = terrain.bounds;
                var matrix = root.worldToLocalMatrix * source.transform;
                var extent = Abs(matrix.MultiplyVector(Vector3.right * local.extents.x)) +
                             Abs(matrix.MultiplyVector(Vector3.up * local.extents.y)) +
                             Abs(matrix.MultiplyVector(Vector3.forward * local.extents.z));
                var box = new Bounds(matrix.MultiplyPoint3x4(local.center), 2 * extent);
                if (!float.IsFinite(box.size.sqrMagnitude + box.center.sqrMagnitude) ||
                    box.size.x <= 0 || box.size.z <= 0) continue;
                if (found) result.Encapsulate(box);
                else result = box;
                found = true;
                if (validation != null && (!current.Contains(box.min) || !current.Contains(box.max)))
                    validation.Warn(collider, $"{floor.Floor.DisplayName}: {collider.name} extends outside Local Query Bounds. " +
                        "Valid entrances can fail sampling. Inspect Show Query Bounds and adjust or recalculate on Floors.");
            }
            problem = "No eligible navigation geometry. Check enabled non-trigger child colliders.";
            if (!found) return false;
            result.Expand(2 * padding);
            problem = null;
            return true;
        }

        private static Vector3 Abs(Vector3 v) =>
            new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        private static List<NavMeshBuildSource> Sources(NavMeshSurface surface)
        {
            // Match the package's child collection and per-agent modifier exclusions.
            var marks = new List<NavMeshBuildMarkup>();
            foreach (var modifier in surface.GetComponentsInChildren<NavMeshModifier>())
            {
                if (!modifier.isActiveAndEnabled || !modifier.AffectsAgentType(surface.agentTypeID) ||
                    (surface.layerMask.value & (1 << modifier.gameObject.layer)) == 0) continue;
                marks.Add(new NavMeshBuildMarkup
                {
                    root = modifier.transform, ignoreFromBuild = modifier.ignoreFromBuild,
                    applyToChildren = modifier.applyToChildren, overrideArea = modifier.overrideArea,
                    area = modifier.area
                });
            }
            var sources = new List<NavMeshBuildSource>();
            UnityEngine.AI.NavMeshBuilder.CollectSources(surface.transform, surface.layerMask, surface.useGeometry,
                surface.defaultArea, false, marks, false, sources);
            return sources;
        }
    }
}
