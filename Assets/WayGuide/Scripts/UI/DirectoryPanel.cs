using static WayGuide.Core.AppSettings;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayGuide.Buildings;
using WayGuide.Campus;
using WayGuide.Core;
using WayGuide.Data;
using WayGuide.Navigation;

namespace WayGuide.UI
{
    /// <summary>Modal search. Preview stays local until Confirm, so closing cannot edit the session.</summary>
    public sealed class DirectoryPanel : MonoBehaviour
    {
        [SerializeField] private ExplorationView view;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_InputField query;
        [SerializeField] private TMP_Text heading, filter, message;
        [SerializeField] private Button confirm, entryPrefab;
        [SerializeField] private ScrollRect scroll;
        [Header("Matching")]
        [SerializeField, Range(4, 12), Tooltip("Shortest text eligible for one typing error. Codes never use fuzzy matching.")]
        private int fuzzyMinimum = 5;
        private readonly List<Button> pool = new();
        private DestinationSearch index;
        private PoiCategory[] categories;
        private List<DestinationSearch.Row> results;
        private DestinationSearch.Row preview;
        private BuildingNavigation navigation;
        private SelectionMode purpose;
        private int category;
        private string error;
        private Vector2 restingOffset;

        [SerializeField] private GameObject options;
        [SerializeField] private Transform choices;
        private readonly List<Button> filters = new();
        public bool FiltersVisible => options.activeSelf;
        public bool Visible => panel.activeSelf;
        private Canvas canvas;
        private void Awake()
        {
            restingOffset = scroll.viewport.offsetMin;
            canvas = GetComponentInParent<Canvas>();
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void LateUpdate()
        {
            if (!panel.activeSelf) return;
            // Reserve only the keyboard overlap inside the safe area, in Canvas units.
            float overlap = Mathf.Max(0, TouchScreenKeyboard.area.height - Screen.safeArea.yMin);
            float scale = canvas.scaleFactor;
            var offset = restingOffset + Vector2.up * (overlap / scale);
            if (scroll.viewport.offsetMin != offset) scroll.viewport.offsetMin = offset;
        }
#endif

        private void Start()
        {
            navigation = view.GetComponent<BuildingNavigation>();
            try
            {
                if (view is CampusView campus)
                    index = new DestinationSearch(campus.Buildings.Select(b => b.Definition), true, fuzzyMinimum);
                else
                    index = new DestinationSearch(new[] { ((BuildingView)view).Definition }, false, fuzzyMinimum);
                categories = new PoiCategory[] { null }.Concat(index.Categories).ToArray();
            }
            catch (System.ArgumentException exception) { error = exception.Message; }
            if (Current) Current.Changed += Translate;
            if (categories != null)
                for (int i = 0; i < categories.Length; i++)
                {
                    int slot = i;
                    var item = Instantiate(entryPrefab,choices);
                    item.onClick.AddListener(() => SelectCategory(slot));
                    filters.Add(item);
                }
            query.onValueChanged.AddListener(_ => Refresh());
        }

        private void OnDestroy() { if (Current) Current.Changed -= Translate; }
        public void ToggleFilters()
        {
            query.DeactivateInputField();
            options.SetActive(!options.activeSelf);
            if (!options.activeSelf) return;
            options.GetComponent<ScrollRect>().verticalNormalizedPosition = 1;
            for (int i = 0; i < filters.Count; i++)
            {
                Paint(filters[i],categories[i],categories[i] ? Category(categories[i]) : Text("all"));
                filters[i].image.color = i == category ? Current.theme.selected : Current.theme.surface;
            }
        }
        private void SelectCategory(int slot)
        {
            category = slot;
            options.SetActive(false);
            Refresh();
        }
        private static void Paint(Button row,PoiCategory type,string caption)
        {
            row.GetComponentInChildren<TMP_Text>().text = caption;
            var badge = row.transform.Find("Badge").GetComponent<Image>();
            badge.sprite = type && type.icon ? type.icon : Current.theme.rounded;
            badge.color = type ? type.color : Current.theme.primary;
        }
        private static string Caption(DestinationSearch.Row row)
        {
            var building = AppSettings.Building(row.Building);
            var room = row.Room;
            if (room == null) return Text(row.Building.Supported ? "indoor" : "unsupported",building);
            string people = room.professors?.Length > 0 ? "\n" +
                string.Join(", ",room.professors.Select(p => $"{p.title} {p.displayName}")) : "";
            return Text("result",room.code,RoomName(room),Category(room.category),building,Floor(room.floorName),people);
        }
        private void Translate()
        {
            if (!Visible) return;
            heading.text = Text(!navigation ? "campusSearch" : purpose == SelectionMode.Origin ? "startSearch" : "endSearch");
            if (preview == null) Refresh();
            else message.text = Caption(preview);
        }

        public void Open()
        {
            if (!view.Gestures.enabled || view.CameraRig.Animating) return;
            purpose = navigation && navigation.Session.Mode == SelectionMode.Origin ? SelectionMode.Origin : SelectionMode.Destination;
            view.Gestures.enabled = false;
            view.CameraRig.StopMotion();
            view.CameraRig.InteractionEnabled = false;
            options.SetActive(false);
            panel.SetActive(true);
            scroll.viewport.offsetMin = restingOffset;
            category = 0;
            query.SetTextWithoutNotify("");
            Translate();
            query.ActivateInputField();
        }

        public void Close()
        {
            query.DeactivateInputField();
            panel.SetActive(false);
            preview = null;
            view.Gestures.enabled = true;
            view.Gestures.Cancel();
            view.CameraRig.InteractionEnabled = true;
        }

        public void Clear() => query.text = "";
        public void NextCategory()
        {
            if (categories == null) return;
            category = (category + 1) % categories.Length;
            Refresh();
        }

        private void Refresh()
        {
            options.SetActive(false);
            preview = null;
            confirm.gameObject.SetActive(false);
            scroll.gameObject.SetActive(true);
            if (error != null) { message.text = Text("roomError"); return; }
            filter.text = Text("category",categories[category] ? Category(categories[category]) : Text("all"));
            results = index.Find(query.text, categories[category]);
            message.text = string.IsNullOrWhiteSpace(query.text) ? Text("empty") :
                results.Count == 0 ? Text("noResults") : Text("matches",results.Count);
            while (pool.Count < results.Count)
            {
                int slot = pool.Count;
                var button = Instantiate(entryPrefab, scroll.content);
                button.onClick.AddListener(() => Inspect(slot));
                pool.Add(button);
            }
            for (int i = 0; i < pool.Count; i++)
            {
                pool[i].gameObject.SetActive(i < results.Count);
                if (i < results.Count) Paint(pool[i],results[i].Room?.category,Caption(results[i]));
            }
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1;
        }

        private void Inspect(int slot)
        {
            query.DeactivateInputField();
            preview = results[slot];
            scroll.gameObject.SetActive(false);
            message.text = Caption(preview);
            confirm.gameObject.SetActive(true);
        }

        public void Confirm()
        {
            if (preview == null) return;
            if (view is CampusView campus)
            {
                var selected = campus.Buildings.Single(b => b.Definition == preview.Building);
                string id = preview.Room?.stableId;
                Close();
                if (id == null) campus.Select(selected);
                else campus.EnterRoom(selected, id);
            }
            else if (navigation.ConfirmSearch(preview.Room.stableId, purpose)) Close();
            else message.text = Text("roomError");
        }
    }
}
