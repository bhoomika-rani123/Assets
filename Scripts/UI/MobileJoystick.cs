using UnityEngine;
using UnityEngine.EventSystems;

namespace StrikeForce.UI
{
    /// <summary>
    /// Lightweight touchscreen virtual joystick using Unity's built-in EventSystem.
    /// Attach to the circular joystick background UI Image.
    /// </summary>
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 60f;

        private RectTransform _background;
        private Vector2 _inputVector;

        public Vector2 InputVector => _inputVector;

        private void Awake()
        {
            _background = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_background == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 normalized = Vector2.ClampMagnitude(localPoint / handleRange, 1f);
                _inputVector = normalized;

                if (handle != null)
                {
                    handle.anchoredPosition = normalized * handleRange;
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _inputVector = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }
    }
}
