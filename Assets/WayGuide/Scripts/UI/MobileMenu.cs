using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using WayGuide.Core;
using WayGuide.Navigation;
using WayGuide.Buildings;
using WayGuide.Campus;
using static WayGuide.Core.AppSettings;

namespace WayGuide.UI
{
    /// <summary>Bootstrap owns the overlays so opening a menu never unloads a map.</summary>
    public sealed class MobileMenu : MonoBehaviour
    {
        public GameObject welcome, settings, dialog;
        public Button accept;
        public SwitchIndicator[] switches;
        public TMP_Text language, haptics, buildings, rooms, speed, style, motion, performance;
        public TMP_Text question, decision, english, turkish;
        private SceneFlow flow;
        private bool reset, pendingTurkish;
        public void Begin()
        {
            flow = GetComponent<SceneFlow>();
            Current.Changed += Refresh;
            Refresh();
            welcome.SetActive(!Current.Chosen);
            accept.interactable = false;
            if (!Current.Chosen) flow.Current.SetInteraction(false);
        }
        private void OnDestroy() { if (Current) Current.Changed -= Refresh; }
        public void Pick(bool tr)
        {
            pendingTurkish = tr;
            accept.interactable = true;
            Mark(english,!tr);
            Mark(turkish,tr);
        }
        private static void Mark(TMP_Text option,bool selected)
        {
            option.transform.parent.Find("Check").gameObject.SetActive(selected);
            option.transform.parent.GetComponent<Image>().color = selected ? Current.theme.tint : Current.theme.surface;
        }
        public void Continue()
        {
            if (!accept.interactable || !welcome.activeSelf) return;
            Current.Choose(pendingTurkish);
            welcome.SetActive(false);
            flow.Current.SetInteraction(true);
        }
        public void Open()
        {
            if (!flow || flow.Busy || !flow.Current.Gestures.enabled || flow.Current.CameraRig.Animating) return;
            flow.Current.SetInteraction(false);
            flow.Current.Directory.CancelSheetDrag();
            settings.SetActive(true);
            Refresh();
        }
        public void AskReset() => Ask(true);
        private void Ask(bool defaults)
        {
            reset = defaults;
            question.text = Text(reset ? "resetQuestion" : "exitQuestion");
            decision.text = Text(reset ? "reset" : "exit");
            flow.Current.SetInteraction(false);
            dialog.SetActive(true);
            settings.GetComponent<CanvasGroup>().interactable = false;
        }
        public void Decide()
        {
            if (!dialog.activeSelf) return;
            Back();
            if (reset) Current.Defaults();
            else if (!Application.isEditor) Application.Quit();
        }
        private void Update()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Back();
        }
        public void Back()
        {
            if (!flow || flow.Busy || welcome.activeSelf || flow.Current.CameraRig.Animating) return;
            var view = flow.Current;
            if (dialog.activeSelf)
            {
                dialog.SetActive(false);
                settings.GetComponent<CanvasGroup>().interactable = true;
                if (!settings.activeSelf) view.SetInteraction(true);
            }
            else if (settings.activeSelf) { settings.SetActive(false); view.SetInteraction(true); }
            else if (flow.ErrorVisible) flow.DismissError();
            else if (view.Directory.Visible && view.Directory.FiltersVisible) view.Directory.ToggleFilters();
            else if (view.Directory.Visible) view.Directory.Close();
            else if (view is CampusView campus)
            {
                if (campus.MessageVisible) campus.DismissMessage();
                else Ask(false);
            }
            else if (view is BuildingView building)
            {
                var navigation = building.GetComponent<BuildingNavigation>();
                if (navigation.presentation.HandleBack()) return;
                if (navigation.Session.Mode != SelectionMode.None) navigation.Cancel();
                else if (!building.IsOverview) building.ShowOverview();
                else building.BackToCampus();
            }
        }
        public void Language() => Current.Choose(!Current.Turkish);
        public void Haptic() => Current.ToggleHaptics();
        public void Buildings() => Current.ToggleBuildings();
        public void Rooms() => Current.ToggleRooms();
        public void Speed() => Current.Speed(Current.Sensitivity >= 2 ? .5f : Current.Sensitivity + .25f);
        public void Style() => Current.Route((RouteStyle)(((int)Current.Style + 1) % 3),Current.Motion);
        public void Motion() => Current.Route(Current.Style,!Current.Motion);
        private static string Toggle(bool value) => Text(value ? "on" : "off");
        public void Refresh()
        {
            language.text = Current.Turkish ? "Türkçe" : "English";
            haptics.text = Toggle(Current.Haptics);
            buildings.text = Toggle(Current.Buildings);
            rooms.text = Toggle(Current.Rooms);
            speed.text = Current.Sensitivity.ToString("0.##") + "×";
            style.text = Text(Current.Style.ToString());
            motion.text = Toggle(Current.Motion);
            foreach (var toggle in switches) toggle.Refresh();
            performance.text = Text("fps",Application.targetFrameRate);
        }
    }
}
