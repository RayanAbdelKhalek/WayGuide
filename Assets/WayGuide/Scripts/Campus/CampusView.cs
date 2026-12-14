using System.Collections;
using UnityEngine;
using WayGuide.Core;

namespace WayGuide.Campus
{
    public sealed class CampusView : ExplorationView
    {
        [SerializeField] private SelectableBuilding[] buildings;
        [SerializeField] private LayerMask selectionLayers;
        [SerializeField] private GameObject unavailableMessage;
        [SerializeField, Min(1)] private float messageDuration = 4;
        private SelectableBuilding selected;
        private float hideMessageAt;
        public bool MessageVisible => unavailableMessage.activeSelf;
        public SelectableBuilding[] Buildings => buildings;
        private void OnEnable()
        {
            gestures.Dragged += Pan; gestures.Zoomed += cameraRig.Zoom; gestures.WheelScrolled += cameraRig.ZoomWheel;
            gestures.Pressed += Press; gestures.Released += Release; gestures.Tapped += Tap;
            gestures.GestureBegan += cameraRig.StopMotion;
        }
        private void OnDisable()
        {
            gestures.Dragged -= Pan; gestures.Zoomed -= cameraRig.Zoom; gestures.WheelScrolled -= cameraRig.ZoomWheel;
            gestures.Pressed -= Press; gestures.Released -= Release; gestures.Tapped -= Tap;
            gestures.GestureBegan -= cameraRig.StopMotion;
        }
        protected override void Update()
        { base.Update(); if (MessageVisible && Time.unscaledTime >= hideMessageAt) DismissMessage(); }
        private void Pan(Vector2 from, Vector2 to)
        { if (gestures.IsTouchGesture) cameraRig.PanTouch(from, to); else cameraRig.Pan(from, to); }
        private SelectableBuilding Hit(Vector2 position)
        {
            if (!Physics.Raycast(cameraRig.Camera.ScreenPointToRay(position), out var hit, 1000, selectionLayers)) return null;
            foreach (var building in buildings) if (building.Owns(hit.collider)) return building;
            return null;
        }
        private void Press(Vector2 position) { selected = Hit(position); selected?.SetFeedback(true); }
        private void Release() { if (Flow == null || !Flow.Busy) selected?.SetFeedback(false); }
        private void Tap(Vector2 position) { var building = Hit(position); if (building != null) Select(building); }
        public void EnterRoom(SelectableBuilding building, string id) => Flow.Enter(building.Definition, building.Focus, id);
        public void Select(SelectableBuilding building)
        {
            if (Flow == null || Flow.Busy || cameraRig.Animating) return;
            selected?.SetFeedback(false); selected = building; selected.SetFeedback(true);
            if (building.Definition.Supported) Flow.Enter(building.Definition, building.Focus);
            else { unavailableMessage.SetActive(true); hideMessageAt = Time.unscaledTime + messageDuration; }
        }
        public void DismissMessage() { unavailableMessage.SetActive(false); selected?.SetFeedback(false); }
        public void ResetCamera() { if (Flow != null && !Flow.Busy && !cameraRig.Animating) StartCoroutine(ResetRoutine()); }
        private IEnumerator ResetRoutine()
        { SetInteraction(false); yield return cameraRig.ResetView(); SetInteraction(true); }
    }
}
