using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace WayGuide.Camera
{
    [Serializable]
    public struct CameraState
    {
        public Vector3 focus;
        public float distance;
        public float yaw;
        public CameraState(Vector3 focus, float distance, float yaw = 0)
        { this.focus = focus; this.distance = distance; this.yaw = yaw; }
    }

    /// <summary>Focus-based perspective camera. Only the camera orbits; models and navigation remain fixed.</summary>
    public sealed class MapCamera : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private UnityEngine.Camera viewCamera;
        [SerializeField, Range(20, 85), Tooltip("Inclination in degrees above the horizontal; orbit changes yaw only.")] private float viewingAngle = 60;
        [SerializeField, Range(0, 360), Tooltip("Yaw in degrees when entering a floor or resetting the campus.")] private float defaultYaw;
        [Header("Panning")]
        [FormerlySerializedAs("panSensitivity")]
        [SerializeField, Min(.01f), Tooltip("Multiplier on mouse ray-plane displacement.")] private float mousePanSensitivity = 1;
        [SerializeField, Min(.01f), Tooltip("Multiplier on one-finger ray-plane displacement.")] private float touchPanSensitivity = 1;
        [Header("Zoom")]
        [SerializeField, Min(.1f)] private float minimumDistance = 8;
        [SerializeField, Min(1)] private float maximumDistance = 100;
        [SerializeField, Range(.01f, 1), Tooltip("Log distance change per normalized wheel step. 0.18 zooms in about 16.5% per step.")] private float mouseWheelZoomSensitivity = .18f;
        [FormerlySerializedAs("zoomSensitivity")]
        [SerializeField, Min(.01f), Tooltip("Multiplier on logarithmic finger-span ratio; 1 follows the pinch ratio.")] private float touchPinchSensitivity = 1;
        [Header("Rotation — individual floors only")]
        [SerializeField, Min(0), Tooltip("Degrees per full screen-width right-button drag.")] private float mouseRotationSensitivity = 180;
        [SerializeField, Min(0), Tooltip("Camera degrees per degree of two-finger twist.")] private float touchRotationSensitivity = 1;
        [SerializeField, Min(0), Tooltip("Exponential response rate per second. Zero applies rotation immediately.")] private float rotationSmoothing = 18;
        [Header("Smoothing and inertia")]
        [FormerlySerializedAs("smoothing")]
        [SerializeField, Min(0), Tooltip("Pan response rate per second; zero is immediate.")] private float panSmoothing = 16;
        [SerializeField, Min(0), Tooltip("Pan velocity decay per second; zero disables inertia.")]
        private float inertiaDecay = 7;
        [Header("Movement boundaries")]
        [Tooltip("World X/Z focus limits; these remain fixed when yaw changes.")]
        [SerializeField] private Rect movementBounds = new Rect(-35, -30, 70, 60);
        [SerializeField] private Bounds contentBounds = new Bounds(Vector3.zero, new Vector3(44, 8, 34));
        [Tooltip("Seconds for an animated Reset view.")]
        [SerializeField, Min(.1f)] private float resetDuration = .35f;
        private CameraState desired, current, home;
        private Vector3 velocity;
        private bool dragging;
        public UnityEngine.Camera Camera => viewCamera;
        private static float UserSpeed => Core.AppSettings.Current ? Core.AppSettings.Current.Sensitivity : 1;
        public bool Animating { get; private set; }
        public bool MovementEnabled { get; set; } = true;
        public bool RotationEnabled { get; set; }
        public bool InteractionEnabled { get; set; } = true;
        public float ViewingAngle => viewingAngle;
        public CameraState Capture() => current;
        public static Vector3 ClampFocus(Vector3 point, Rect limits) => new Vector3(
            Mathf.Clamp(point.x, limits.xMin, limits.xMax), point.y, Mathf.Clamp(point.z, limits.yMin, limits.yMax));

        [SerializeField] private UI.MapContentArea mapArea;
        [SerializeField, Range(.7f, 1f), Tooltip("Fraction of usable width targeted on individual floor entry and reset. Vertical clearance and distance limits still apply.")]
        private float individualFloorFill = .95f;

        private void Awake() => FrameConfiguredBounds();
        public void FrameConfiguredBounds() => Frame(contentBounds);
        public void Frame(Bounds bounds)
        {
            viewCamera.fieldOfView = 45;
            viewCamera.transform.rotation = Quaternion.Euler(viewingAngle, defaultYaw, 0);
            float tangent = Mathf.Tan(viewCamera.fieldOfView * Mathf.Deg2Rad * .5f);
            // Only initial framing uses UI clearance. Keep the actual viewport and pointer rays intact.
            // During Awake the CanvasScaler may still have the raw pixel size of a small Editor window.
            Rect area = mapArea && mapArea.Scaled
                ? mapArea.Visible : new Rect(0,0,1,1);
            float horizontal = Mathf.Clamp(2 * Mathf.Min(area.xMax-.5f,.5f-area.xMin),.5f,.8f);
            // The floor rail occupies only the right edge. Aim at the remaining strip's
            // midpoint instead of reserving an identical empty strip on the left.
            float centerSlope = 0;
            if (RotationEnabled && mapArea && mapArea.rail && mapArea.rail.gameObject.activeInHierarchy)
            {
                horizontal = area.width * individualFloorFill;
                centerSlope = (2 * area.center.x - 1) * tangent * viewCamera.aspect;
            }
            float vertical = Mathf.Clamp(2 * Mathf.Min(area.yMax-.5f,.5f-area.yMin),.25f,.72f);
            float distance = minimumDistance;
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = Quaternion.Inverse(viewCamera.transform.rotation) * (BoundsCorner(bounds, i) - bounds.center);
                distance = Mathf.Max(distance, Mathf.Abs(p.x - centerSlope * p.z) / (tangent * viewCamera.aspect * horizontal) - p.z,
                    Mathf.Abs(p.y) / (tangent * vertical) - p.z);
            }
            distance = Mathf.Clamp(distance, minimumDistance, maximumDistance);
            // Shift parallel to the floor. The depth term above accounts for perspective
            // at each corner without changing the projection matrix or gesture rays.
            Vector3 focus = bounds.center - viewCamera.transform.right * (distance * centerSlope);
            home = new CameraState(focus, distance, defaultYaw);
            Restore(home);
        }
        public static Vector3 BoundsCorner(Bounds bounds, int index) => bounds.center + Vector3.Scale(bounds.extents,
            new Vector3((index & 1) == 0 ? -1 : 1, (index & 2) == 0 ? -1 : 1, (index & 4) == 0 ? -1 : 1));
        public void Restore(CameraState state)
        { current = desired = state; velocity = Vector3.zero; Apply(); }
        private void Apply()
        {
            viewCamera.transform.rotation = Quaternion.Euler(viewingAngle, current.yaw, 0);
            viewCamera.transform.position = current.focus - viewCamera.transform.forward * current.distance;
        }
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
        { PanWithSensitivity(from, to, mousePanSensitivity * UserSpeed); }
        public void PanTouch(Vector2 from, Vector2 to)
        { PanWithSensitivity(from, to, touchPanSensitivity * UserSpeed); }
        private void PanWithSensitivity(Vector2 from, Vector2 to, float sensitivity)
        {
            if (!InteractionEnabled || !MovementEnabled || Animating || !GroundPoint(from, out var a) || !GroundPoint(to, out var b)) return;
            // Both rays use the current camera orientation, so pan follows the screen after orbiting.
            Vector3 delta = (a - b) * sensitivity;
            desired.focus = ClampFocus(desired.focus + delta, movementBounds);
            velocity = Vector3.ClampMagnitude(delta / Mathf.Max(.001f, Time.unscaledDeltaTime), 100);
        }
        public void Zoom(Vector2 anchor, float amount)
        { ZoomByLogDistance(anchor, amount * touchPinchSensitivity * UserSpeed); }
        public void ZoomWheel(Vector2 anchor, float rawDelta)
        { ZoomByLogDistance(anchor, PointerGestures.NormalizeWheelDelta(rawDelta) * mouseWheelZoomSensitivity * UserSpeed); }
        private void ZoomByLogDistance(Vector2 anchor, float amount)
        {
            if (!InteractionEnabled || !MovementEnabled || Animating) return;
            bool anchored = GroundPoint(anchor, out var before);
            current.distance = desired.distance = Mathf.Clamp(desired.distance * Mathf.Exp(-amount), minimumDistance, maximumDistance);
            Apply();
            // Translate the focus by the ray-plane difference to keep the cursor/midpoint anchored.
            if (anchored && GroundPoint(anchor, out var after))
                current.focus = desired.focus = ClampFocus(current.focus + before - after, movementBounds);
            velocity = Vector3.zero; Apply();
        }
        public void RotateMouse(float screenWidthFraction) => Rotate(screenWidthFraction * mouseRotationSensitivity * UserSpeed);
        public void RotateTouch(float degrees) => Rotate(degrees * touchRotationSensitivity * UserSpeed);
        /// <summary>Requests yaw only. No floor transform, route or NavMesh is touched.</summary>
        public void Rotate(float degrees)
        {
            if (!InteractionEnabled || !MovementEnabled || !RotationEnabled || Animating) return;
            velocity = Vector3.zero;
            desired.focus = current.focus;
            desired.yaw = Mathf.Repeat(desired.yaw + degrees, 360);
            if (rotationSmoothing <= 0) { current.yaw = desired.yaw; Apply(); }
        }
        private void LateUpdate()
        {
            if (!InteractionEnabled || !MovementEnabled || Animating) return;
            float dt = Time.unscaledDeltaTime;
            if (!dragging && inertiaDecay > 0)
            {
                float decay = Mathf.Exp(-inertiaDecay * dt);
                desired.focus = ClampFocus(desired.focus + velocity * (1 - decay) / inertiaDecay, movementBounds);
                velocity *= decay;
            }
            else if (!dragging) velocity = Vector3.zero;
            float t = panSmoothing <= 0 ? 1 : 1 - Mathf.Exp(-panSmoothing * dt);
            current.focus = Vector3.Lerp(current.focus, desired.focus, t);
            current.distance = Mathf.Lerp(current.distance, desired.distance, t);
            float orbitBlend = rotationSmoothing <= 0 ? 1 : 1 - Mathf.Exp(-rotationSmoothing * dt);
            current.yaw = Mathf.Repeat(Mathf.LerpAngle(current.yaw, desired.yaw, orbitBlend), 360);
            Apply();
        }
        public IEnumerator ResetView()
        {
            var before = current;
            FrameConfiguredBounds();
            Restore(before);
            yield return Animate(home, resetDuration);
        }
        public IEnumerator Approach(Vector3 focus, float duration)
        { yield return Animate(new CameraState(focus, Mathf.Max(minimumDistance, current.distance * .65f), current.yaw), duration); }
        private IEnumerator Animate(CameraState target, float duration)
        {
            Animating = true; StopMotion(); var start = current;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                current = new CameraState(Vector3.Lerp(start.focus, target.focus, t), Mathf.Lerp(start.distance, target.distance, t), Mathf.LerpAngle(start.yaw, target.yaw, t));
                Apply(); yield return null;
            }
            Restore(target); Animating = false;
        }
        private void OnDisable() { StopAllCoroutines(); Animating = false; velocity = Vector3.zero; }
    }
}
