using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace WayGuide.Camera
{
    /// <summary>Raw Input System polling is isolated from camera and selection behavior.</summary>
    public sealed class PointerGestures : MonoBehaviour
    {
        [SerializeField, Range(.001f, .05f)] private float dragThreshold = .012f;
        [SerializeField, Range(.1f, 1f)] private float tapDuration = .45f;
        public event Action<Vector2, Vector2> Dragged;
        public event Action<Vector2, float> Zoomed;
        public event Action<Vector2> Tapped;
        public event Action<Vector2> Pressed;
        public event Action Released;
        public event Action PointerEnded;
        public event Action GestureBegan;
        private readonly GestureClassifier classifier = new GestureClassifier();
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>(16);
        private PointerEventData pointer;
        private EventSystem pointerSystem;
        private int previousCount;
        private Vector2 previousPosition;
        private float previousSpan;
        private bool waitForRelease;
        public bool Interacting => previousCount > 0;
        private Vector2 Normalize(Vector2 position) => position / Mathf.Max(1, Mathf.Min(Screen.width, Screen.height));

        public bool IsOverUI(Vector2 position)
        {
            if (EventSystem.current == null) return false;
            if (pointer == null || pointerSystem != EventSystem.current)
            { pointerSystem = EventSystem.current; pointer = new PointerEventData(pointerSystem); }
            pointer.position = position;
            uiHits.Clear();
            EventSystem.current.RaycastAll(pointer, uiHits);
            return uiHits.Count > 0;
        }

        public void Cancel()
        {
            classifier.Suppress(); previousCount = 0; previousSpan = 0;
            waitForRelease = true; Released?.Invoke(); PointerEnded?.Invoke();
        }
        private void OnDisable() => Cancel();
        private void OnApplicationFocus(bool focused) { if (!focused) Cancel(); }

        private void Update()
        {
            int count = 0;
            Vector2 first = default, second = default;
            if (Touchscreen.current != null)
            {
                foreach (var touch in Touchscreen.current.touches)
                {
                    if (!touch.press.isPressed) continue;
                    if (count == 0) first = touch.position.ReadValue();
                    else if (count == 1) second = touch.position.ReadValue();
                    count++;
                }
            }
            bool touchActive = count > 0;
            var mouse = Mouse.current;
            if (!touchActive && mouse != null)
            {
                first = mouse.position.ReadValue();
                count = mouse.leftButton.isPressed ? 1 : 0;
            }
            if (waitForRelease)
            { if (count == 0) waitForRelease = false; return; }

            Vector2 center = count >= 2 ? (first + second) * .5f : first;
            float span = count >= 2 ? Vector2.Distance(first, second) : 0;
            if (count > 0 && previousCount == 0)
            {
                classifier.Begin(Normalize(center), Time.unscaledTime, IsOverUI(first) || (count >= 2 && IsOverUI(second)));
                blockedGesture = classifier.Suppressed;
                GestureBegan?.Invoke();
                if (!classifier.Suppressed && count == 1) Pressed?.Invoke(first);
            }
            if (count >= 2)
            {
                PointerEnded?.Invoke();
                if (previousCount < 2) blockedGesture |= IsOverUI(second);
                classifier.Suppress(); Released?.Invoke();
                // A gesture begun on UI stays blocked for its entire lifetime.
                if (previousCount >= 2 && !blockedGesture && previousSpan > 1 && span > 1)
                    Zoomed?.Invoke(center, Mathf.Log(span / previousSpan));
            }
            if (count > 0 && count != previousCount && previousCount > 0) { classifier.Suppress(); Released?.Invoke(); }
            if (count == 1 && previousCount == 1 && !blockedGesture)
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
            if (!touchActive && count == 0 && previousCount == 0 && mouse != null && !IsOverUI(first))
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > .01f) Zoomed?.Invoke(first, scroll / 120f * .12f);
            }
            previousCount = count; previousPosition = center; previousSpan = span;
        }
        private bool blockedGesture;
    }
}
