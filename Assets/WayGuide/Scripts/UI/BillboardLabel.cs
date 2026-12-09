using UnityEngine;

namespace WayGuide.UI
{
    public sealed class BillboardLabel : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera viewCamera;
        private void LateUpdate()
        { if (viewCamera != null) transform.rotation = viewCamera.transform.rotation; }
    }
}
