using UnityEngine;

namespace WayGuide.UI
{
    /// <summary>Normalized full-camera viewport still visible between the safe-area controls.</summary>
    public sealed class MapContentArea : MonoBehaviour
    {
        public RectTransform safe, header, rail, browse;
        public BottomSheet sheet;
        [Min(0), Tooltip("Clearance between the UI and projected map bounds in Canvas units.")]
        public float clearance = 16;

        public static Rect Available(Rect bounds, Vector2 size, float top, float bottom, float right)
        {
            if (!(size.x > 0 && size.y > 0 && bounds.width > 0 && bounds.height > 0))
                return new Rect(0,0,1,1);
            // Bound pathological inputs so a transient zero-size layout cannot invert projection.
            float Fraction(float length,float dimension) =>
                float.IsFinite(length) ? Mathf.Clamp(length/dimension,0,.45f) : 0;
            return Rect.MinMaxRect(bounds.xMin,bounds.yMin + bounds.height*Fraction(bottom,size.y),
                bounds.xMax - bounds.width*Fraction(right,size.x),bounds.yMax - bounds.height*Fraction(top,size.y));
        }

        // A newly activated Canvas can report raw pixels for one frame before the scaler runs.
        public bool Scaled => ((RectTransform)safe.parent).rect.height >=
            safe.parent.GetComponent<UnityEngine.UI.CanvasScaler>().referenceResolution.y - 1;

        public Rect Visible
        {
            get
            {
                var size = safe.rect.size;
                var bounds = Rect.MinMaxRect(safe.anchorMin.x,safe.anchorMin.y,safe.anchorMax.x,safe.anchorMax.y);
                // Header is top anchored, sheet bottom anchored and rail right anchored.
                float top = -header.anchoredPosition.y - header.rect.yMin;
                float bottom = sheet && sheet.panel.gameObject.activeSelf ? sheet.Height : 0;
                // The directions pill overlaps the bottom floor's right-hand rooms.
                if (browse && browse.gameObject.activeSelf && (!rail || !rail.gameObject.activeInHierarchy))
                    bottom = browse.anchoredPosition.y + browse.rect.yMax;
                float right = rail && rail.gameObject.activeInHierarchy ? -rail.anchoredPosition.x - rail.rect.xMin : 0;
                return Available(bounds,size,top + clearance,bottom + clearance,right + clearance);
            }
        }
    }
}
