using UnityEngine;

namespace WayGuide.Camera
{
    /// <summary>Normalized pointer travel, duration and multitouch determine selection eligibility.</summary>
    public sealed class GestureClassifier
    {
        private Vector2 origin;
        private float began;
        public bool Dragging { get; private set; }
        public bool Suppressed { get; private set; }
        public void Begin(Vector2 normalizedPosition, float time, bool blocked)
        { origin = normalizedPosition; began = time; Dragging = false; Suppressed = blocked; }
        public void Move(Vector2 normalizedPosition, float threshold)
        { if (Vector2.Distance(origin, normalizedPosition) > threshold) Dragging = true; }
        public void Suppress() { Suppressed = true; }
        public bool IsTap(float time, float maximumDuration) => !Suppressed && !Dragging && time - began <= maximumDuration;
    }
}
