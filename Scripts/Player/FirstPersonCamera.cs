using UnityEngine;

namespace StrikeForce.Player
{
    /// <summary>
    /// First-person camera controller. Handles yaw on the player body, clamped pitch on the camera,
    /// and smooth eye-height adjustment when crouching. Exposes AddLookInput for mobile touch drag.
    /// </summary>
    public class FirstPersonCamera : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform playerBody;
        [SerializeField] private PlayerController playerController;

        [Header("Look Settings")]
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private float touchSensitivity = 0.15f;
        [SerializeField] private float minPitch = -80f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Eye Height")]
        [SerializeField] private float standingEyeHeight = 1.6f;
        [SerializeField] private float crouchEyeHeight = 0.85f;
        [SerializeField] private float heightLerpSpeed = 12f;

        [Header("Input")]
        [SerializeField] private bool useMouseInput = true;
        [SerializeField] private bool lockCursorOnStart = true;

        private float _pitch;
        private Vector2 _pendingTouchLook;

        private void Start()
        {
            if (playerBody == null && transform.parent != null)
            {
                playerBody = transform.parent;
            }

            if (playerController == null && playerBody != null)
            {
                playerController = playerBody.GetComponent<PlayerController>();
            }

            if (useMouseInput && lockCursorOnStart)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void LateUpdate()
        {
            Vector2 lookDelta = Vector2.zero;

            if (useMouseInput)
            {
                HandleCursorToggle();

                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    lookDelta.x += Input.GetAxis("Mouse X") * mouseSensitivity;
                    lookDelta.y += Input.GetAxis("Mouse Y") * mouseSensitivity;
                }
            }

            if (_pendingTouchLook.sqrMagnitude > 0f)
            {
                lookDelta += _pendingTouchLook * touchSensitivity;
                _pendingTouchLook = Vector2.zero;
            }

            ApplyRotation(lookDelta);
            UpdateEyeHeight();
        }

        private void ApplyRotation(Vector2 lookDelta)
        {
            _pitch -= lookDelta.y;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

            if (playerBody != null)
            {
                playerBody.Rotate(Vector3.up * lookDelta.x);
            }
        }

        private void UpdateEyeHeight()
        {
            float targetY = (playerController != null && playerController.IsCrouching)
                ? crouchEyeHeight
                : standingEyeHeight;

            Vector3 localPos = transform.localPosition;
            localPos.y = Mathf.Lerp(localPos.y, targetY, heightLerpSpeed * Time.deltaTime);
            transform.localPosition = localPos;
        }

        private void HandleCursorToggle()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        /// <summary>Adds touch drag delta from the right-side camera control area.</summary>
        public void AddLookInput(Vector2 delta)
        {
            _pendingTouchLook += delta;
        }

        /// <summary>Resets camera pitch (used on respawn).</summary>
        public void ResetLook()
        {
            _pitch = 0f;
            _pendingTouchLook = Vector2.zero;
            transform.localRotation = Quaternion.identity;
        }
    }
}
