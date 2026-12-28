using UnityEngine;
using UnityEngine.EventSystems;

namespace WayGuide.UI
{
    /// <summary>Only the grab strip captures sheet motion. The body delegates to its own ScrollRect.</summary>
    public sealed class SheetHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public BottomSheet sheet;
        public void OnBeginDrag(PointerEventData e) => sheet.Begin(e);
        public void OnDrag(PointerEventData e) => sheet.Move(e);
        public void OnEndDrag(PointerEventData e) => sheet.Release(e.pointerId);
        private void OnDisable() => sheet?.CancelDrag();
    }
}
