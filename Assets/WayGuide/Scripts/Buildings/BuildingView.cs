using System;
using TMPro;
using UnityEngine;
using WayGuide.Core;
using WayGuide.Data;
using WayGuide.UI;

namespace WayGuide.Buildings
{
    /// <summary>Owns overview/individual presentation modes and routes gestures to the permitted camera controls.</summary>
    public sealed class BuildingView : ExplorationView
    {
        [Header("Building and floor references")]
        [SerializeField] private BuildingDefinition definition;
        [SerializeField] private FloorPresentation[] floors;
        [SerializeField] private LayerMask selectionLayers;
        [Header("Saved Canvas bindings")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private GameObject individualControls;
        [SerializeField] private Transform selectorContent;
        [SerializeField] private FloorSelectorEntry selectorPrefab;
        [Header("Overview spacing and scrolling")]
        [SerializeField, Range(.02f, .25f), Tooltip("Minimum separation as a fraction of viewport height.")] private float floorGap = .09f;
        [SerializeField, Min(.1f)] private float scrollSensitivity = 1;
        [SerializeField, Min(0)] private float scrollInertia = 7;
        private FloorSelectorEntry[] entries;
        private OverviewLayout layout;
        private float scroll, scrollVelocity, aspect;
        private bool ready;
        [SerializeField] private MapContentArea mapArea;
        private Rect visible;
        [Header("Navigation input ownership")]
        [SerializeField] private WayGuide.Navigation.BuildingNavigation navigation;
        public event Action ModeChanged;
        public BuildingDefinition Definition => definition;
        public FloorPresentation[] Floors => floors;
        public bool IsOverview { get; private set; }
        public FloorPresentation SelectedFloor { get; private set; }
        public OverviewLayout Layout => layout;
        public float Scroll => scroll;
        private void Start()
        {
            Array.Sort(floors, (a, b) => a.Level.CompareTo(b.Level));
            foreach (var floor in floors) floor.Initialize();
            RebuildSelector();
            ready = true;
            if (AppSettings.Current) AppSettings.Current.Changed += Translate;
            EnterOverview();
        }
        /// <summary>Replace generated buttons without changing the active floor or camera.</summary>
        public void RebuildSelector()
        {
            if (entries != null)
                foreach (var entry in entries)
                {
                    if (!entry) continue;
                    entry.gameObject.SetActive(false);
                    Destroy(entry.gameObject);
                }

            entries = new FloorSelectorEntry[floors.Length];
            for (int i = floors.Length - 1; i >= 0; i--)
            {
                var floor = floors[i];
                entries[i] = Instantiate(selectorPrefab, selectorContent);
                entries[i].Bind(floor.Id, floor.Level.ToString(), () => SelectFloor(floor));
            }
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            // The first activation runs ThemeBinding.Awake on both the image and label.
            // Apply the active colors after that initialization has finished.
            foreach (var entry in entries)
                entry.SetSelected(SelectedFloor != null && entry.FloorId == SelectedFloor.Id);
        }

        private void OnDestroy() { if (AppSettings.Current) AppSettings.Current.Changed -= Translate; }
        private void Translate()
        {
            title.text = IsOverview ? AppSettings.Building(definition) :
                AppSettings.Building(definition) + "\n<size=82%><font-weight=400>" + AppSettings.Floor(SelectedFloor.DisplayName) + "</font-weight></size>";
            for (int i = 0; i < floors.Length; i++)
            {
                var floor = floors[i];
                var caption = AppSettings.Floor(floor.DisplayName);
                entries[i].Caption(floor.Level.ToString());
                floor.LabelAnchor.GetComponentInChildren<TMP_Text>(true).text = caption;
            }
        }
        private void OnEnable()
        {
            gestures.Dragged += Drag; gestures.Zoomed += Zoom; gestures.WheelScrolled += Wheel;
            gestures.MouseRotated += cameraRig.RotateMouse; gestures.TouchRotated += cameraRig.RotateTouch;
            gestures.Tapped += Tap; gestures.GestureBegan += StopMotion;
        }
        private void OnDisable()
        {
            gestures.Dragged -= Drag; gestures.Zoomed -= Zoom; gestures.WheelScrolled -= Wheel;
            gestures.MouseRotated -= cameraRig.RotateMouse; gestures.TouchRotated -= cameraRig.RotateTouch;
            gestures.Tapped -= Tap; gestures.GestureBegan -= StopMotion;
        }
        private void StopMotion() { scrollVelocity = 0; cameraRig.StopMotion(); }
        public void BackToCampus() { if (Flow != null) Flow.ReturnToCampus(); }
        public void ShowOverview()
        {
            if (!ready || (Flow != null && Flow.Busy)) return;
            EnterOverview();
        }
        private void EnterOverview()
        {
            IsOverview = true; SelectedFloor = null; individualControls.SetActive(false);
            RefreshSelection();
            Translate();
            cameraRig.RotationEnabled = false;
            cameraRig.MovementEnabled = false; cameraRig.StopMotion(); gestures.Cancel(); scrollVelocity = 0;
            RebuildOverview();
            ModeChanged?.Invoke();
        }
        private void RebuildOverview()
        {
            var bounds = new Bounds[floors.Length];
            for (int i = 0; i < floors.Length; i++)
            {
                floors[i].PresentationRoot.gameObject.SetActive(true); floors[i].RestorePresentation();
                floors[i].LabelAnchor.gameObject.SetActive(true);
                bounds[i] = floors[i].WorldBounds;
                // Reserve label space in the conservative envelope as well as model geometry.
                bounds[i].Expand(new Vector3(2, 3, 3));
            }
            var camera = cameraRig.Camera;
            camera.transform.rotation = Quaternion.Euler(cameraRig.ViewingAngle, 0, 0); camera.fieldOfView = 45;
            aspect = camera.aspect;
            layout = OverviewLayout.Calculate(bounds, camera.transform.rotation, aspect, camera.fieldOfView, floorGap);
            for (int i = 0; i < floors.Length; i++)
                floors[i].PresentationRoot.position += camera.transform.up * layout.Offsets[i] - bounds[i].center;
            visible = default;
            FitOverview();
            scroll = layout.MaxScroll; ApplyOverviewCamera();
        }
        // Keep a pinned end visible through every drag frame. Intermediate scroll positions
        // stay in world units unless the newly exposed space would leave an empty edge.
        private void FitOverview()
        {
            if (!mapArea) return;
            Rect next = mapArea.Visible;
            if (next == visible) return;
            bool bottom = Mathf.Approximately(scroll,layout.MinScroll);
            bool top = Mathf.Approximately(scroll,layout.MaxScroll);
            visible = next;
            layout.CalculateLimits(next.yMin,next.yMax);
            SetScroll(top ? layout.MaxScroll : bottom ? layout.MinScroll : scroll);
        }
        private void LateUpdate()
        {
            if (ready && IsOverview) FitOverview();
        }

        public void SelectFloor(FloorPresentation floor)
        {
            if (!ready || (Flow != null && Flow.Busy) || Array.IndexOf(floors, floor) < 0) return;
            gestures.Cancel(); scrollVelocity = 0; IsOverview = false; SelectedFloor = floor;
            for (int i = 0; i < floors.Length; i++)
            {
                floors[i].RestorePresentation(); floors[i].PresentationRoot.gameObject.SetActive(floors[i] == floor);
                floors[i].LabelAnchor.gameObject.SetActive(false);
            }
            individualControls.SetActive(true);
            RefreshSelection();
            Translate();
            cameraRig.RotationEnabled = true;
            cameraRig.MovementEnabled = true;
            aspect = cameraRig.Camera.aspect;
            cameraRig.Frame(floor.WorldBounds);
            ModeChanged?.Invoke();
        }
        private void Drag(Vector2 from, Vector2 to)
        {
            if (navigation != null && navigation.CapturesPointer) return;
            if (!IsOverview)
            { if (gestures.IsTouchGesture) cameraRig.PanTouch(from, to); else cameraRig.Pan(from, to); return; }
            float delta = -(to.y - from.y) / Mathf.Max(1, Screen.height) * ViewHeight() * scrollSensitivity;
            SetScroll(scroll + delta); scrollVelocity = delta / Mathf.Max(.001f, Time.unscaledDeltaTime);
        }
        private float ViewHeight() => 2 * layout.Distance * Mathf.Tan(cameraRig.Camera.fieldOfView * Mathf.Deg2Rad * .5f);
        private void Zoom(Vector2 anchor, float amount)
        {
            if (!IsOverview) cameraRig.Zoom(anchor, amount);
        }
        private void Wheel(Vector2 anchor, float rawDelta)
        {
            if (!IsOverview) { cameraRig.ZoomWheel(anchor, rawDelta); return; }
            // Deliberately retain M1 overview scrolling units; the zoom correction must not alter layout/scroll behavior.
            SetScroll(scroll + rawDelta / 120f * .12f * ViewHeight() * scrollSensitivity);
            scrollVelocity = 0;
        }
        public void SetScroll(float value)
        { scroll = Mathf.Clamp(value, layout.MinScroll, layout.MaxScroll); ApplyOverviewCamera(); }
        private void ApplyOverviewCamera()
        { var camera = cameraRig.Camera; camera.transform.position = camera.transform.up * scroll - camera.transform.forward * layout.Distance; }
        protected override void Update()
        {
            base.Update(); if (!ready) return;
            if (Mathf.Abs(aspect - cameraRig.Camera.aspect) > .001f)
            { if (IsOverview) RebuildOverview(); else { aspect = cameraRig.Camera.aspect; cameraRig.Frame(SelectedFloor.WorldBounds); } }
            if (!IsOverview || !gestures.enabled || gestures.Interacting || gestures.SheetDragging) return;
            if (scrollInertia <= 0) { scrollVelocity = 0; return; }
            float decay = Mathf.Exp(-scrollInertia * Time.unscaledDeltaTime);
            SetScroll(scroll + scrollVelocity * (1 - decay) / scrollInertia); scrollVelocity *= decay;
            if (scroll <= layout.MinScroll || scroll >= layout.MaxScroll) scrollVelocity = 0;
        }
        private void Tap(Vector2 position)
        {
            if (!IsOverview || !Physics.Raycast(cameraRig.Camera.ScreenPointToRay(position), out var hit, 1000, selectionLayers)) return;
            foreach (var floor in floors) if (floor.Owns(hit.collider)) { SelectFloor(floor); return; }
        }
    }
}
