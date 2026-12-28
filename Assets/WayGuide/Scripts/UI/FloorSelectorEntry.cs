using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WayGuide.UI
{
    public sealed class FloorSelectorEntry : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color activeColor = new Color(.525f, .122f, .255f);
        public string FloorId { get; private set; }
        private Action selected;
        private void Awake() { button.onClick.AddListener(Select); }
        private void Select() => selected?.Invoke();
        public void Bind(string floorId, string caption, Action action)
        {
            FloorId = floorId;
            label.text = caption;
            selected = action;
        }
        public void Caption(string value) => label.text = value;
        public void SetSelected(bool active)
        {
            var theme = Core.AppSettings.Current ? Core.AppSettings.Current.theme : null;
            label.fontStyle = active ? FontStyles.Bold : FontStyles.Normal;
            button.image.color = active ? (theme ? theme.primary : activeColor) : (theme ? theme.surface : Color.white);
            label.color = active ? Color.white : (theme ? theme.ink : Color.black);
        }
    }
}
