using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WayGuide.Core;

namespace WayGuide.UI
{
    /// <summary>Apply a role once. Only translated labels need to observe language changes.</summary>
    public sealed class ThemeBinding : MonoBehaviour
    {
        public enum Role { Body, Heading, Caption, Action, Surface, Background, Input, World, Alert, Section, Icon, Divider, Muted, Accent, Neutral, Ghost, Scrim, Shadow, Strong, Chip, Clear, OnAccent }
        public enum Shape { Card, Small, Pill, Sheet, Flat }
        public Shape shape;
        public Role role;
        public bool standardIcon, standardTarget;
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
            if (standardIcon || standardTarget)
            {
                var rect = (RectTransform)transform;
                rect.sizeDelta = Vector2.one * (standardIcon ? theme.iconSize : theme.touchSize);
            }
            if (TryGetComponent<TMP_Text>(out var label))
            {
                label.font = role is Role.Body or Role.Caption or Role.Input or Role.Muted ? theme.regular : theme.semibold;
                if (role == Role.World) return;
                label.color = role switch {
                    Role.Action => theme.surface, Role.Caption => theme.secondary, Role.Alert => theme.error,
                    Role.Accent or Role.Section => theme.primary, Role.Muted => theme.secondary, Role.Neutral => theme.primary, _ => theme.ink };
                label.fontSize = role switch {
                    Role.Heading => theme.heading, Role.Action or Role.Neutral => theme.control, Role.Caption => theme.small, _ => theme.body };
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
                Role.Shadow => theme.elevation, Role.Scrim => new Color(.05f,.06f,.1f,.35f),
                Role.Icon => theme.ink, Role.Accent => theme.primary, Role.Muted => theme.secondary,
                Role.Clear => Color.clear, Role.Chip => theme.tint, Role.Ghost => theme.background, Role.Divider => theme.border, Role.Action => theme.primary, Role.Background => theme.background, Role.Input => theme.border, _ => theme.surface };
            if (shape != Shape.Flat && role is Role.Action or Role.Surface or Role.Input or Role.Ghost or Role.Chip or Role.Shadow or Role.Neutral)
            {
                image.sprite = role == Role.Shadow ? theme.shadow : theme.rounded;
                float radius = shape switch {
                    Shape.Small => theme.smallRadius, Shape.Pill => theme.pillRadius,
                    Shape.Sheet => theme.sheetRadius, _ => theme.cardRadius };
                // The authored nine-slice has a 56 texel radius. Its centre stretches.
                if (role != Role.Shadow && image.rectTransform.rect.height > 0)
                    radius = Mathf.Min(radius,image.rectTransform.rect.height*.5f);
                image.pixelsPerUnitMultiplier = 56 / Mathf.Max(1,radius);
                image.type = Image.Type.Sliced;
            }
            if (!TryGetComponent<Selectable>(out var control)) return;
            var colors = ColorBlock.defaultColorBlock;
            colors.fadeDuration = theme.feedbackSeconds;
            // Selectable multiplies the image tint. Target the configured dark shade.
            colors.pressedColor = role == Role.Action ?
                new Color(theme.dark.r / Mathf.Max(.01f,theme.primary.r), theme.dark.g / Mathf.Max(.01f,theme.primary.g),
                    theme.dark.b / Mathf.Max(.01f,theme.primary.b)) : theme.selected;
            colors.selectedColor = Color.white;
            colors.highlightedColor = new Color(.97f,.97f,.98f);
            colors.disabledColor = theme.disabled;
            control.colors = colors;
        }
    }
}
