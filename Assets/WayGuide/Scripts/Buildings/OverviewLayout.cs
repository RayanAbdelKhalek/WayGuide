using System;
using UnityEngine;
using WayGuide.Camera;

namespace WayGuide.Buildings
{
    /// <summary>Perspective layout verified at both scroll endpoints. Projection of each corner is affine in scroll.</summary>
    public sealed class OverviewLayout
    {
        public Vector3[][] Corners { get; private set; }
        public float[] Offsets { get; private set; }
        public float Distance { get; private set; }
        public float MinScroll { get; private set; }
        public float MaxScroll { get; private set; }
        private float tangent;
        public static OverviewLayout Calculate(Bounds[] bounds, Quaternion cameraRotation, float aspect, float fov, float gap)
        {
            if (bounds == null || bounds.Length == 0) throw new ArgumentException("At least one floor is required.");
            var result = new OverviewLayout { Corners = new Vector3[bounds.Length][], Offsets = new float[bounds.Length],
                tangent = Mathf.Tan(fov * Mathf.Deg2Rad * .5f) };
            var inverse = Quaternion.Inverse(cameraRotation);
            float depth = 1;
            for (int f = 0; f < bounds.Length; f++)
            {
                result.Corners[f] = new Vector3[8];
                for (int i = 0; i < 8; i++)
                {
                    var p = inverse * (MapCamera.BoundsCorner(bounds[f], i) - bounds[f].center);
                    result.Corners[f][i] = p; depth = Mathf.Max(depth, Mathf.Abs(p.z));
                    result.Distance = Mathf.Max(result.Distance, Mathf.Abs(p.x) / (result.tangent * aspect * .78f) - p.z,
                        Mathf.Abs(p.y) / (result.tangent * .32f) - p.z);
                }
            }
            // Sufficient shared depth keeps endpoint spacing convergence stable even with many unequal floors.
            result.Distance = Mathf.Max(result.Distance, depth * (bounds.Length + 2) * 2);
            for (int f = 1; f < bounds.Length; f++) result.Offsets[f] = result.Offsets[f - 1] + bounds[f - 1].size.magnitude;
            for (int pass = 0; pass < 100; pass++)
            {
                // Design for the largest scroll range. A raised lower boundary increases
                // the downward travel. All smaller sheet states stay inside this envelope.
                result.CalculateLimits(.5f,.78f);
                bool changed = false;
                for (int f = 1; f < bounds.Length; f++)
                {
                    float separation = Mathf.Min(result.Project(f, result.MinScroll).yMin - result.Project(f - 1, result.MinScroll).yMax,
                        result.Project(f, result.MaxScroll).yMin - result.Project(f - 1, result.MaxScroll).yMax);
                    if (separation >= gap) continue;
                    float shift = (gap - separation + .001f) * 2 * result.tangent * (result.Distance + depth);
                    for (int j = f; j < bounds.Length; j++) result.Offsets[j] += shift;
                    changed = true;
                }
                if (!changed) { result.CalculateLimits(.16f,.78f); return result; }
            }
            throw new InvalidOperationException("Floor overview spacing did not converge; inspect bounds and spacing.");
        }
        /// <summary>Invert the viewport projection at each corner. No floor transforms or mesh queries are needed.</summary>
        public void CalculateLimits(float lower, float upper)
        {
            float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
            for (int f = 0; f < Corners.Length; f++) foreach (var p in Corners[f])
            {
                bottom = Mathf.Min(bottom, p.y + Offsets[f] - (2 * lower - 1) * (Distance + p.z) * tangent);
                top = Mathf.Max(top, p.y + Offsets[f] - (2 * upper - 1) * (Distance + p.z) * tangent);
            }
            MinScroll = Mathf.Min(bottom, top); MaxScroll = Mathf.Max(bottom, top);
            if (top < bottom) MinScroll = MaxScroll = (top + bottom) * .5f;
        }
        public Rect Project(int floor, float scroll)
        {
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity), max = -min;
            foreach (var p in Corners[floor])
            {
                var point = new Vector2(p.x, p.y + Offsets[floor] - scroll) / ((Distance + p.z) * tangent) * .5f + Vector2.one * .5f;
                min = Vector2.Min(min, point); max = Vector2.Max(max, point);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
