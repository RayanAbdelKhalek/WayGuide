using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayGuide.Core;

namespace WayGuide.UI
{
    /// <summary>Apply a role once. Only translated labels need to observe language changes.</summary>
    public sealed class ThemeBinding : MonoBehaviour
    {
        public enum Role { Body, Heading, Caption, Action, Surface, Background, Input, World, Alert, Section, Icon, Divider }
        public Role role;
        public string key;
        public MobileTheme theme;
        private void Awake() { if (enabled) Apply(); }
        private void OnEnable()
        {
            if (string.IsNullOrEmpty(key) || !AppSettings.Current) return;
            AppSettings.Current.Changed += Translate;
            Translate();
        }
        private void OnDisable() { if (AppSettings.Current) AppSettings.Current.Changed -= Translate; }
        private void Translate() => GetComponent<TMP_Text>().text = AppSettings.Text(key);

        [ContextMenu("Preview theme")]
        public void Apply()
        {
            if (TryGetComponent<TMP_Text>(out var label))
            {
                label.font = role is Role.Body or Role.Caption or Role.Input ? theme.regular : theme.semibold;
                if (role == Role.World) return;
                label.color = role switch {
                    Role.Action => theme.surface, Role.Caption => theme.secondary, Role.Alert => theme.error,
                    Role.Heading or Role.Section => theme.primary, _ => theme.ink };
                label.fontSize = role switch {
                    Role.Heading => theme.heading, Role.Action => theme.control, Role.Caption => theme.small, _ => theme.body };
                if (role != Role.Input)
                {
                    label.enableAutoSizing = true;
                    label.fontSizeMax = label.fontSize;
                    label.fontSizeMin = Mathf.Min(20,label.fontSize);
                }
                if (role == Role.Action) label.margin = new Vector4(theme.padding,0,theme.padding,0);
                return;
            }
            if (TryGetComponent<HorizontalOrVerticalLayoutGroup>(out var layout)) layout.spacing = theme.gap;
            if (!TryGetComponent<Image>(out var image)) return;
            image.color = role switch {
                Role.Divider => theme.border, Role.Action => theme.primary, Role.Background => theme.background, Role.Input => theme.border, _ => theme.surface };
            if (role is Role.Action or Role.Surface or Role.Input)
            {
                image.sprite = theme.rounded;
                image.type = Image.Type.Sliced;
            }
            if (!TryGetComponent<Selectable>(out var control)) return;
            var colors = ColorBlock.defaultColorBlock;
            colors.fadeDuration = .08f;
            // Selectable multiplies the image tint. Target the configured dark shade.
            colors.pressedColor = role == Role.Action ?
                new Color(theme.dark.r / Mathf.Max(.01f,theme.primary.r), theme.dark.g / Mathf.Max(.01f,theme.primary.g),
                    theme.dark.b / Mathf.Max(.01f,theme.primary.b)) : theme.selected;
            colors.selectedColor = role == Role.Input ? theme.selected : Color.white;
            colors.disabledColor = theme.disabled;
            control.colors = colors;
        }
    }
}
