using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using WayGuide.Core;
using WayGuide.Camera;

namespace WayGuide.UI
{
    public enum SheetState { Hidden, Collapsed, Expanded }

    /// <summary>Bottom-anchored sheet. The header stays fixed above a scrollable body.</summary>
    public sealed class BottomSheet : MonoBehaviour
    {
        public RectTransform panel, safe, content, elevation;
        public ScrollRect scroll;
        public Image chevron;
        public Sprite up, down;
        public PointerGestures gestures;
        [Header("Reference Canvas units")]
        [Min(100)] public float collapsed = 152;
        [Range(.28f,.42f)] public float maximumFraction = .42f;
        [Range(.1f,.9f)] public float snapFraction = .5f;
        public SheetState State { get; private set; }
        public bool Dragging { get; private set; }
        [Min(0)] public float placementActions = 112;
        public bool Placing { get; set; }
        public float Minimum => collapsed + (Placing ? placementActions : 0);
        public float Height => panel.rect.height;
        public float Maximum => Mathf.Max(Minimum,Mathf.Min(safe.rect.height * maximumFraction,collapsed + content.rect.height));
        private int owner;
        private float startY, startHeight, elapsed, target;
        private bool moving;

        public static SheetState Snap(float height,float low,float high,float fraction) =>
            height > Mathf.Lerp(low,high,fraction) ? SheetState.Expanded : SheetState.Collapsed;

        public void Show(SheetState state)
        {
            CancelDrag();
            State = state;
            bool open = state == SheetState.Expanded;
            panel.gameObject.SetActive(state != SheetState.Hidden);
            elevation.gameObject.SetActive(state != SheetState.Hidden);
            chevron.sprite = open ? down : up;
            if (state == SheetState.Hidden) { moving = false; Resize(collapsed); return; }
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1;
            scroll.vertical = open;
            Animate(open ? Maximum : Minimum);
        }
        private void Animate(float height)
        {
            target = height;
            startHeight = Height;
            elapsed = 0;
            moving = true;
        }
        public void Toggle() => Show(State == SheetState.Expanded ? SheetState.Collapsed : SheetState.Expanded);
        private void Update()
        {
            if (State == SheetState.Hidden || Dragging) return;
            if (State == SheetState.Expanded && !Mathf.Approximately(Maximum,target)) Animate(Maximum);
            if (!moving) return;
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / Mathf.Max(.01f,AppSettings.Current.theme.sheetSeconds);
            Resize(Mathf.SmoothStep(startHeight,target,t));
            moving = t < 1;
        }
        private void Resize(float value)
        {
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,value);
            elevation.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,value - elevation.anchoredPosition.y + 16);
        }

        // Pointer coordinates and panel height must be compared in the same scaled local space.
        private float LocalY(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe,e.position,e.pressEventCamera,out var point);
            return point.y;
        }
        public void Begin(PointerEventData e)
        {
            if (Dragging || State == SheetState.Hidden || !gestures.enabled) return;
            owner = e.pointerId;
            startY = LocalY(e);
            startHeight = Height;
            e.eligibleForClick = false;
            moving = false;
            Dragging = true;
            gestures.Cancel();
            gestures.SheetDragging = true;
        }
        public void Move(PointerEventData e)
        {
            if (Dragging && e.pointerId == owner) Resize(Mathf.Clamp(startHeight + LocalY(e) - startY,Minimum,Maximum));
        }
        public void Release(int pointer)
        {
            if (!Dragging || owner != pointer) return;
            Show(Snap(Height,Minimum,Maximum,snapFraction));
        }
        public void CancelDrag()
        {
            if (!Dragging) return;
            Dragging = false;
            if (gestures) gestures.SheetDragging = false;
            Animate(State == SheetState.Expanded ? Maximum : Minimum);
        }
        private void OnDisable() => CancelDrag();
        private void OnApplicationPause(bool paused) { if (paused) CancelDrag(); }
        private void OnApplicationFocus(bool focused) { if (!focused) CancelDrag(); }
    }
}
