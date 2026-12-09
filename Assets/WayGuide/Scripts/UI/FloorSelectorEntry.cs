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
        private Action selected;
        private void Awake() { button.onClick.AddListener(Select); }
        private void Select() => selected?.Invoke();
        public void Bind(string name, Action action) { label.text = name; selected = action; }
        public void SetSelected(bool active)
        { button.image.color = active ? activeColor : Color.white; label.color = active ? Color.white : new Color(.125f, .129f, .141f); }
    }
}
