using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using WayGuide.Navigation;
using WayGuide.Data;

namespace WayGuide.Core
{
    /// <summary>One settings owner on Bootstrap. Direct table references keep both locales available offline.</summary>
    [DefaultExecutionOrder(-500)]
    public sealed class AppSettings : MonoBehaviour
    {
        public const string Prefix = "WayGuide.";
        public static AppSettings Current { get; private set; }
        public Locale english, turkish;
        public StringTable englishText, turkishText;
        public UI.MobileTheme theme;
        public event Action Changed;
        public bool Turkish { get; private set; }
        public bool Chosen { get; private set; }
        public bool Haptics { get; private set; }
        public bool Buildings { get; private set; }
        public bool Rooms { get; private set; }
        public float Sensitivity { get; private set; }
        public RouteStyle Style { get; private set; }
        public bool Motion { get; private set; }
        public Locale ActiveLocale => Turkish ? turkish : english;

        private void Awake()
        {
            Current = this;
            Load();
        }
        private void OnDestroy() { if (Current == this) Current = null; }
        private static bool Flag(string key, bool fallback) => PlayerPrefs.GetInt(Prefix + key,-1) switch
        { 1 => true, 0 => false, _ => fallback };

        public void Load()
        {
            string code = PlayerPrefs.GetString(Prefix + "Language","");
            Chosen = Flag("LanguageChosen",false) && (code == "tr" || code == "en");
            Turkish = Chosen && code == "tr";
            Haptics = Flag("Haptics",true);
            Buildings = Flag("BuildingLabels",true);
            Rooms = Flag("RoomLabels",true);
            Sensitivity = Bound(PlayerPrefs.GetFloat(Prefix + "Sensitivity",1));
            // Reuse both M2 keys so existing installs retain the user's route appearance.
            int style = PlayerPrefs.GetInt(Prefix + "RouteStyle",0);
            Style = style >= 0 && style <= 2 ? (RouteStyle)style : RouteStyle.Solid;
            Motion = Flag("RouteAnimation",false);
            Changed?.Invoke();
        }

        public static float Bound(float value) => float.IsFinite(value) ? Mathf.Clamp(value,.5f,2f) : 1;
        public void Choose(bool tr) { Chosen = true; Turkish = tr; Save(); }
        public void ToggleHaptics() { Haptics = !Haptics; Save(); }
        public void ToggleBuildings() { Buildings = !Buildings; Save(); }
        public void ToggleRooms() { Rooms = !Rooms; Save(); }
        public void Speed(float amount) { Sensitivity = Bound(amount); Save(); }
        public void Route(RouteStyle style, bool motion) { Style = style; Motion = motion; Save(); }
        public void Defaults()
        {
            Chosen = Haptics = Buildings = Rooms = true;
            Turkish = Motion = false;
            Style = RouteStyle.Solid;
            Sensitivity = 1;
            Save();
        }

        private void Save()
        {
            PlayerPrefs.SetString(Prefix + "Language",ActiveLocale.Identifier.Code);
            PlayerPrefs.SetInt(Prefix + "LanguageChosen",Chosen ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "Haptics",Haptics ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "BuildingLabels",Buildings ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "RoomLabels",Rooms ? 1 : 0);
            PlayerPrefs.SetFloat(Prefix + "Sensitivity",Sensitivity);
            PlayerPrefs.SetInt(Prefix + "RouteStyle",(int)Style);
            PlayerPrefs.SetInt(Prefix + "RouteAnimation",Motion ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        public static string Text(string key, params object[] args)
        {
            var owner = Current;
            if (!owner) return "WayGuide";
            var value = (owner.Turkish ? owner.turkishText : owner.englishText).GetEntry(key)?.Value;
            if (string.IsNullOrEmpty(value))
            {
                Debug.LogWarning("Missing WayGuide translation " + key);
                value = owner.englishText.GetEntry(key)?.Value ?? "WayGuide";
            }
            return args.Length == 0 ? value : string.Format(value,args);
        }
        public static string Name(string original,string en,string tr)
        {
            string preferred = Current && Current.Turkish ? tr : en;
            if (!string.IsNullOrWhiteSpace(preferred)) return preferred;
            if (!string.IsNullOrWhiteSpace(original)) return original;
            return !string.IsNullOrWhiteSpace(en) ? en : tr;
        }
        public static string RoomName(Poi room) => Name(room.displayName,room.english,room.turkish);
        public static string Category(PoiCategory c) => Name(c.displayName,c.english,c.turkish);
        public static string Building(BuildingDefinition b) => Name(b.DisplayName,b.english,b.turkish);
        public static string Floor(string caption) => caption switch
        {
            "Ground floor" => Text("floor.ground"), "First floor" => Text("floor.first"),
            "Second floor" => Text("floor.second"), "Third floor" => Text("floor.third"), _ => caption
        };
    }

    public static class Feedback
    {
        public static void Confirm()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (AppSettings.Current && AppSettings.Current.Haptics && SystemInfo.supportsVibration) Handheld.Vibrate();
#endif
        }
    }
}
