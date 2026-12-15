using System;
using UnityEngine;

namespace WayGuide.Core
{
    /// <summary>Consecutive slow windows latch a lower target until the next process start.</summary>
    [Serializable]
    public sealed class FramePolicy
    {
        [Range(15,60)] public int fallback = 30;
        [Min(.25f)] public float windowSeconds = 2;
        [Min(1)] public float minimumFps = 45;
        [Min(2)] public int slowWindows = 3;
        [Min(0)] public float graceSeconds = 5;
        private float elapsed, grace;
        private int frames, slow;
        public bool Reduced { get; private set; }

        public void Interrupt()
        {
            elapsed = frames = slow = 0;
            grace = float.IsFinite(graceSeconds) ? Mathf.Clamp(graceSeconds,0,60) : 5;
        }

        public bool Sample(float delta, bool interrupted)
        {
            if (Reduced) return false;
            if (interrupted) { Interrupt(); return false; }
            if (!float.IsFinite(delta) || delta <= 0) return false;
            // Bound the weight of an isolated stall without ignoring persistently slow devices.
            delta = Mathf.Min(.1f,delta);
            if (grace > 0) { grace -= delta; return false; }
            frames++;
            elapsed += delta;
            if (elapsed < (float.IsFinite(windowSeconds) ? Mathf.Clamp(windowSeconds,.25f,30) : 2)) return false;
            slow = frames / elapsed < (float.IsFinite(minimumFps) ? Mathf.Clamp(minimumFps,1,59) : 45) ? slow + 1 : 0;
            frames = 0;
            elapsed = 0;
            return Reduced = slow >= Mathf.Clamp(slowWindows,2,60);
        }
    }
}
