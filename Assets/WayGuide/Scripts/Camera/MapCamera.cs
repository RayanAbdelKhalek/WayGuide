using System;
using System.Collections;
using UnityEngine;

namespace WayGuide.Camera
{
    [Serializable]
    public struct CameraState
    {
        public Vector3 focus;
        public float distance;
        public CameraState(Vector3 focus, float distance) { this.focus = focus; this.distance = distance; }
    }

    public sealed class MapCamera : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera viewCamera;
        [SerializeField, Range(20, 85)] private float viewingAngle = 60;
        [SerializeField, Min(.1f)] private float minimumDistance = 8;
        [SerializeField, Min(1)] private float maximumDistance = 100;
        [SerializeField, Min(.1f)] private float panSensitivity = 1;
        [SerializeField, Min(.1f)] private float zoomSensitivity = 1;
        [SerializeField, Min(0)] private float smoothing = 16;
        [SerializeField, Min(0)] private float inertiaDecay = 7;
        [SerializeField] private Rect movementBounds = new Rect(-35, -30, 70, 60);
        [SerializeField] private Bounds contentBounds = new Bounds(Vector3.zero, new Vector3(44, 8, 34));
        [SerializeField, Min(.1f)] private float resetDuration = .35f;
        private CameraState desired, current, home;
        private Vector3 velocity;
        private bool dragging;
        public UnityEngine.Camera Camera => viewCamera;
        public bool Animating { get; private set; }
        public bool MovementEnabled { get; set; } = true;
        public float ViewingAngle => viewingAngle;
        public CameraState Capture() => current;
        public static Vector3 ClampFocus(Vector3 point, Rect limits) => new Vector3(
            Mathf.Clamp(point.x, limits.xMin, limits.xMax), point.y, Mathf.Clamp(point.z, limits.yMin, limits.yMax));

        private void Awake() { Frame(contentBounds); }
        public void Frame(Bounds bounds)
        {
            viewCamera.fieldOfView = 45;
            viewCamera.transform.rotation = Quaternion.Euler(viewingAngle, 0, 0);
            float tangent = Mathf.Tan(viewCamera.fieldOfView * Mathf.Deg2Rad * .5f);
            float distance = minimumDistance;
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = Quaternion.Inverse(viewCamera.transform.rotation) * (BoundsCorner(bounds, i) - bounds.center);
                distance = Mathf.Max(distance, Mathf.Abs(p.x) / (tangent * viewCamera.aspect * .8f) - p.z,
                    Mathf.Abs(p.y) / (tangent * .72f) - p.z);
            }
            home = new CameraState(bounds.center, Mathf.Clamp(distance, minimumDistance, maximumDistance));
            Restore(home);
        }
        public static Vector3 BoundsCorner(Bounds bounds, int index) => bounds.center + Vector3.Scale(bounds.extents,
            new Vector3((index & 1) == 0 ? -1 : 1, (index & 2) == 0 ? -1 : 1, (index & 4) == 0 ? -1 : 1));
        public void Restore(CameraState state)
        { current = desired = state; velocity = Vector3.zero; Apply(); }
        private void Apply() => viewCamera.transform.position = current.focus - viewCamera.transform.forward * current.distance;
        public void StopMotion() { velocity = Vector3.zero; desired = current; }
        public void SetDragging(bool value) { if (value && !dragging) velocity = Vector3.zero; dragging = value; }
        private bool GroundPoint(Vector2 screen, out Vector3 point)
        {
            var ray = viewCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.up, new Vector3(0, current.focus.y, 0));
            if (plane.Raycast(ray, out float distance)) { point = ray.GetPoint(distance); return true; }
            point = default; return false;
        }
        public void Pan(Vector2 from, Vector2 to)
        {
            if (!MovementEnabled || Animating || !GroundPoint(from, out var a) || !GroundPoint(to, out var b)) return;
            Vector3 delta = (a - b) * panSensitivity;
            desired.focus = ClampFocus(desired.focus + delta, movementBounds);
            velocity = Vector3.ClampMagnitude(delta / Mathf.Max(.001f, Time.unscaledDeltaTime), 100);
        }
        public void Zoom(Vector2 anchor, float amount)
        {
            if (!MovementEnabled || Animating) return;
            GroundPoint(anchor, out var before);
            current.distance = desired.distance = Mathf.Clamp(desired.distance * Mathf.Exp(-amount * zoomSensitivity), minimumDistance, maximumDistance);
            Apply();
            if (GroundPoint(anchor, out var after))
                current.focus = desired.focus = ClampFocus(current.focus + before - after, movementBounds);
            velocity = Vector3.zero; Apply();
        }
        private void LateUpdate()
        {
            if (!MovementEnabled || Animating) return;
            float dt = Time.unscaledDeltaTime;
            if (!dragging && inertiaDecay > 0)
            {
                float decay = Mathf.Exp(-inertiaDecay * dt);
                desired.focus = ClampFocus(desired.focus + velocity * (1 - decay) / inertiaDecay, movementBounds);
                velocity *= decay;
            }
            else if (!dragging) velocity = Vector3.zero;
            float t = smoothing <= 0 ? 1 : 1 - Mathf.Exp(-smoothing * dt);
            current.focus = Vector3.Lerp(current.focus, desired.focus, t);
            current.distance = Mathf.Lerp(current.distance, desired.distance, t); Apply();
        }
        public IEnumerator ResetView() { yield return Animate(home, resetDuration); }
        public IEnumerator Approach(Vector3 focus, float duration)
        { yield return Animate(new CameraState(focus, Mathf.Max(minimumDistance, current.distance * .65f)), duration); }
        private IEnumerator Animate(CameraState target, float duration)
        {
            Animating = true; StopMotion(); var start = current;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                current = new CameraState(Vector3.Lerp(start.focus, target.focus, t), Mathf.Lerp(start.distance, target.distance, t));
                Apply(); yield return null;
            }
            Restore(target); Animating = false;
        }
        private void OnDisable() { StopAllCoroutines(); Animating = false; velocity = Vector3.zero; }
    }
}
