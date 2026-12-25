using UnityEngine;

namespace StrikeForce.Player
{
    /// <summary>
    /// Lightweight first-person player movement controller using Unity's CharacterController.
    /// Supports keyboard testing in the Editor and exposes input methods for mobile UI controls.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float crouchSpeed = 3.2f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private float gravity = -19.62f;

        [Header("Crouch")]
        [SerializeField] private float standHeight = 2f;
        [SerializeField] private float crouchHeight = 1.1f;
        [SerializeField] private float crouchTransitionSpeed = 12f;

        [Header("Input")]
        [SerializeField] private bool useKeyboardInput = true;

        private CharacterController _controller;
        private Vector2 _externalMoveInput;
        private Vector3 _velocity;
        private bool _jumpRequested;
        private bool _isCrouching;
        private bool _isGrounded;

        public bool IsCrouching => _isCrouching;
        public bool IsGrounded => _isGrounded;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _controller.height = standHeight;
            _controller.center = new Vector3(0f, standHeight * 0.5f, 0f);
        }

        private void Update()
        {
            _isGrounded = _controller.isGrounded;

            if (_isGrounded && _velocity.y < 0f)
            {
                _velocity.y = -2f;
            }

            Vector2 moveInput = GetMoveInput();
            float speed = _isCrouching ? crouchSpeed : moveSpeed;

            Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
            if (moveDirection.sqrMagnitude > 1f)
            {
                moveDirection.Normalize();
            }

            _controller.Move(moveDirection * (speed * Time.deltaTime));

            if (useKeyboardInput && Input.GetButtonDown("Jump"))
            {
                _jumpRequested = true;
            }

            if (_jumpRequested && _isGrounded && !_isCrouching)
            {
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            _jumpRequested = false;

            if (useKeyboardInput && Input.GetKeyDown(KeyCode.C))
            {
                ToggleCrouch();
            }

            UpdateCrouchHeight();

            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
        }

        private Vector2 GetMoveInput()
        {
            if (useKeyboardInput)
            {
                Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
                if (keyboard.sqrMagnitude > 0.001f)
                {
                    return keyboard;
                }
            }

            return _externalMoveInput;
        }

        private void UpdateCrouchHeight()
        {
            float targetHeight = _isCrouching ? crouchHeight : standHeight;
            if (Mathf.Abs(_controller.height - targetHeight) < 0.005f)
            {
                return;
            }

            float newHeight = Mathf.Lerp(_controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
            _controller.height = newHeight;
            _controller.center = new Vector3(0f, newHeight * 0.5f, 0f);
        }

        /// <summary>Sets movement input from a mobile joystick (-1 to 1 on both axes).</summary>
        public void SetMoveInput(Vector2 input)
        {
            _externalMoveInput = Vector2.ClampMagnitude(input, 1f);
        }

        /// <summary>Triggers a jump on the next frame if grounded.</summary>
        public void RequestJump()
        {
            _jumpRequested = true;
        }

        /// <summary>Sets the crouch state directly.</summary>
        public void SetCrouch(bool crouch)
        {
            _isCrouching = crouch;
        }

        /// <summary>Toggles between standing and crouching.</summary>
        public void ToggleCrouch()
        {
            _isCrouching = !_isCrouching;
        }

        /// <summary>Clears current vertical/external motion (used on respawn).</summary>
        public void ResetVelocity()
        {
            _velocity = Vector3.zero;
            _externalMoveInput = Vector2.zero;
            _jumpRequested = false;
        }
    }
}
