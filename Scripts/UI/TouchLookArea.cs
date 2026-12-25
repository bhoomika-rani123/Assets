using UnityEngine;
using UnityEngine.EventSystems;
using StrikeForce.Player;

namespace StrikeForce.UI
{
    /// <summary>
    /// Right-side touchscreen drag area for rotating the first-person camera.
    /// Attach to a transparent UI Image covering the right half of the screen.
    /// </summary>
    public class TouchLookArea : MonoBehaviour, IDragHandler
    {
        [SerializeField] private FirstPersonCamera targetCamera;

        public void SetTargetCamera(FirstPersonCamera cam)
        {
            targetCamera = cam;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (targetCamera != null)
            {
                targetCamera.AddLookInput(eventData.delta);
            }
        }
    }
}
