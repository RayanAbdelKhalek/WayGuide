using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace WayGuide.Camera
{
    /// <summary>Interprets pointer ownership and gestures; views decide which camera operations their mode permits.</summary>
    public sealed class PointerGestures : MonoBehaviour
    {
        [Header("Selection thresholds")]
        [SerializeField, Range(.001f, .05f), Tooltip("Travel as a fraction of the smaller screen dimension before a drag begins.")]
        private float dragThreshold = .012f;
        [SerializeField, Range(.1f, 1f), Tooltip("Maximum tap duration in unscaled seconds.")]
        private float tapDuration = .45f;
        [Header("Touch twist")]
        [SerializeField, Range(0, 15), Tooltip("Accumulated twist degrees before rotation begins. Resets for each finger pair.")]
        private float twistThreshold = 3;
        [SerializeField, Min(1), Tooltip("Minimum finger separation in screen pixels for stable pinch/twist calculations.")]
        private float minimumTouchSpan = 20;

        public event Action<Vector2, Vector2> Dragged;
        public event Action<Vector2, float> Zoomed;
        public event Action<Vector2, float> WheelScrolled;
        public event Action<float> MouseRotated;
        public event Action<float> TouchRotated;
        public event Action<Vector2> Tapped;
        public event Action<Vector2> Pressed;
        public event Action Released;
        public event Action PointerEnded;
        public event Action GestureBegan;

        private readonly GestureClassifier classifier = new GestureClassifier();
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>(16);
        private PointerEventData pointer;
        private EventSystem pointerSystem;
        private int previousCount, previousFirstId, previousSecondId;
        private Vector2 previousPosition, previousPair;
        private float previousSpan, accumulatedTwist;
        private bool waitForRelease, blockedGesture, twistStarted, rightGesture;
        public bool IsTouchGesture { get; private set; }
        public bool Interacting => previousCount > 0 || rightGesture;
        private Vector2 Normalize(Vector2 position) => position / Mathf.Max(1, Mathf.Min(Screen.width, Screen.height));

        /// <summary>Input System already normalizes wheel steps by default; only legacy native Windows units need /120.</summary>
        public static float NormalizeWheelDelta(float rawDelta)
        {
            bool nativeWindows = InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.KeepPlatformSpecificInputRange &&
                (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer);
            return rawDelta / (nativeWindows ? 120f : 1f);
        }

        public bool IsOverUI(Vector2 position)
        {
            if (EventSystem.current == null) return false;
            if (pointer == null || pointerSystem != EventSystem.current)
            {
                pointerSystem = EventSystem.current;
                pointer = new PointerEventData(pointerSystem);
            }
            pointer.position = position;
            uiHits.Clear();
            EventSystem.current.RaycastAll(pointer, uiHits);
            return uiHits.Count > 0;
        }

        public void Cancel()
        {
            classifier.Suppress();
            previousCount = 0;
            previousSpan = 0;
            accumulatedTwist = 0;
            twistStarted = rightGesture = false;
            waitForRelease = true;
            Released?.Invoke();
            PointerEnded?.Invoke();
        }
        private void OnDisable() => Cancel();
        private void OnApplicationFocus(bool focused) { if (!focused) Cancel(); }

        public bool SheetDragging { get; set; }
        private void Update()
        {
            if (SheetDragging) return;
            int count = ReadTouches(out var first, out var second, out int firstId, out int secondId);
            IsTouchGesture = count > 0;
            var mouse = Mouse.current;
            bool rightHeld = !IsTouchGesture && mouse != null && mouse.rightButton.isPressed;
            if (!IsTouchGesture && mouse != null)
            {
                first = mouse.position.ReadValue();
                count = mouse.leftButton.isPressed ? 1 : 0;
            }
            if (waitForRelease)
            {
                if (count == 0 && !rightHeld) waitForRelease = false;
                return;
            }
            if (rightHeld || rightGesture)
            {
                ProcessRightMouse(first, rightHeld, count > 0);
                return;
            }
            ProcessPointers(count, first, second, firstId, secondId);
            if (!IsTouchGesture && count == 0 && mouse != null && !IsOverUI(first))
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > .01f) WheelScrolled?.Invoke(first, scroll);
            }
        }

        private int ReadTouches(out Vector2 first, out Vector2 second, out int firstId, out int secondId)
        {
            int count = 0;
            first = second = default;
            firstId = secondId = int.MaxValue;
            if (Touchscreen.current == null) return count;
            // Sort by touch ID, not array slot: a reordered pair must not look like a 180-degree twist.
            foreach (var touch in Touchscreen.current.touches)
            {
                if (!touch.press.isPressed) continue;
                count++;
                int id = touch.touchId.ReadValue();
                Vector2 position = touch.position.ReadValue();
                if (id < firstId) { secondId = firstId; second = first; firstId = id; first = position; }
                else if (id < secondId) { secondId = id; second = position; }
            }
            return count;
        }

        private void ProcessRightMouse(Vector2 position, bool held, bool anotherPointer)
        {
            if (!held) { Cancel(); return; }
            if (!rightGesture)
            {
                rightGesture = true;
                blockedGesture = anotherPointer || IsOverUI(position);
                classifier.Suppress();
                previousCount = 0;
                Released?.Invoke();
                PointerEnded?.Invoke();
                GestureBegan?.Invoke();
            }
            else if (!blockedGesture && !anotherPointer)
                MouseRotated?.Invoke((position.x - previousPosition.x) / Mathf.Max(1, Screen.width));
            if (anotherPointer) blockedGesture = true;
            previousPosition = position;
        }

        private void ProcessPointers(int count, Vector2 first, Vector2 second, int firstId, int secondId)
        {
            Vector2 center = count >= 2 ? (first + second) * .5f : first;
            Vector2 pair = second - first;
            float span = count >= 2 ? pair.magnitude : 0;
            bool samePointers = count == previousCount && firstId == previousFirstId && secondId == previousSecondId;

            if (count > 0 && previousCount == 0)
            {
                blockedGesture = IsOverUI(first) || (count >= 2 && IsOverUI(second));
                classifier.Begin(Normalize(center), Time.unscaledTime, blockedGesture);
                GestureBegan?.Invoke();
                if (!blockedGesture && count == 1) Pressed?.Invoke(first);
            }
            if (count >= 2)
            {
                PointerEnded?.Invoke(); // Pinch/twist owns this gesture, never the origin marker.
                classifier.Suppress();
                Released?.Invoke();
                if (!samePointers) blockedGesture |= IsOverUI(first) || IsOverUI(second);
                if (count == 2 && samePointers && !blockedGesture && span >= minimumTouchSpan && previousSpan >= minimumTouchSpan)
                {
                    Zoomed?.Invoke(center, Mathf.Log(span / previousSpan));
                    float angleDelta = Vector2.SignedAngle(previousPair, pair); // shortest signed angle across +/-180
                    accumulatedTwist += angleDelta;
                    if (!twistStarted && Mathf.Abs(accumulatedTwist) >= twistThreshold)
                    {
                        twistStarted = true;
                        // Consume the dead zone rather than applying a threshold-sized jump.
                        TouchRotated?.Invoke(accumulatedTwist - Mathf.Sign(accumulatedTwist) * twistThreshold);
                    }
                    else if (twistStarted) TouchRotated?.Invoke(angleDelta);
                }
                else { accumulatedTwist = 0; twistStarted = false; }
            }
            if (count > 0 && previousCount > 0 && !samePointers)
            {
                classifier.Suppress();
                Released?.Invoke();
                PointerEnded?.Invoke();
            }
            if (count == 1 && samePointers && !blockedGesture)
            {
                classifier.Move(Normalize(first), dragThreshold);
                if (classifier.Dragging) { Released?.Invoke(); Dragged?.Invoke(previousPosition, first); }
            }
            if (count == 0 && previousCount > 0)
            {
                PointerEnded?.Invoke();
                Released?.Invoke();
                if (classifier.IsTap(Time.unscaledTime, tapDuration)) Tapped?.Invoke(previousPosition);
            }
            previousCount = count;
            previousPosition = center;
            previousPair = pair;
            previousSpan = span;
            previousFirstId = firstId;
            previousSecondId = secondId;
        }
    }
}
