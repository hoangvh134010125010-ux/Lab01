using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab04
{
    [RequireComponent(typeof(Rigidbody))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;

        [Header("Look Settings")]
        [SerializeField] private Transform _cameraRoot;
        [SerializeField] private float _mouseSensitivity = 0.15f;
        [SerializeField] private float _minPitch = -75f;
        [SerializeField] private float _maxPitch = 80f;

        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 7f;
        [SerializeField] private float _jumpHeight = 1.6f;

        [Header("Ground Check")]
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private float _groundCheckRadius = 0.35f;
        [SerializeField] private LayerMask _groundMask = ~0;

        public bool IsGrounded { get; private set; }

        private Rigidbody _body;
        private Vector2 _moveInput;
        private float _pitch;
        private bool _hasJumpRequest;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.freezeRotation = true;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Start()
        {
            SetCursorLocked(true);
        }

        private void Update()
        {
            if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked)
            {
                _moveInput = Vector2.zero;
                return;
            }

            if (LevelManager.Instance != null && LevelManager.Instance.IsFinished)
            {
                _moveInput = Vector2.zero;
                return;
            }

            HandleLook();
            ReadMoveInput();
        }

        private void FixedUpdate()
        {
            if (Time.timeScale == 0f) return;

            CheckGround();
            ApplyMovement();
            ApplyJump();
        }

        private void HandleLook()
        {
            if (Mouse.current == null || _cameraRoot == null) return;

            Vector2 delta = Mouse.current.delta.ReadValue() * _mouseSensitivity;

            transform.Rotate(Vector3.up * delta.x);

            _pitch = Mathf.Clamp(_pitch - delta.y, _minPitch, _maxPitch);
            _cameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void ReadMoveInput()
        {
            if (_moveAction != null)
            {
                _moveInput = _moveAction.action.ReadValue<Vector2>();
            }
            else if (Keyboard.current != null)
            {
                float x = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
                float y = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
                _moveInput = new Vector2(x, y);
            }

            bool isJumpPressed = _jumpAction != null
                ? _jumpAction.action.WasPressedThisFrame()
                : (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

            if (isJumpPressed && IsGrounded)
            {
                _hasJumpRequest = true;
            }
        }

        private void CheckGround()
        {
            if (_groundCheck == null)
            {
                IsGrounded = false;
                return;
            }

            IsGrounded = Physics.CheckSphere(
                _groundCheck.position,
                _groundCheckRadius,
                _groundMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private void ApplyMovement()
        {
            Vector3 moveDir = (transform.right * _moveInput.x + transform.forward * _moveInput.y);
            if (moveDir.sqrMagnitude > 1f)
            {
                moveDir.Normalize();
            }

            Vector3 velocity = _body.linearVelocity;
            velocity.x = moveDir.x * _moveSpeed;
            velocity.z = moveDir.z * _moveSpeed;
            _body.linearVelocity = velocity;
        }

        private void ApplyJump()
        {
            if (!_hasJumpRequest) return;
            _hasJumpRequest = false;

            if (!IsGrounded) return;

            Vector3 velocity = _body.linearVelocity;
            velocity.y = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * _jumpHeight);
            _body.linearVelocity = velocity;
        }

        public void SetCursorLocked(bool isLocked)
        {
            Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isLocked;
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        }
    }
}