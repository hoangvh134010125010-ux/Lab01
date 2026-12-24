using Lab02;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 7f;
        [SerializeField] private float _normalAcceleration = 55f;
        [SerializeField] private float _normalDeceleration = 60f;
        [SerializeField] private float _slipperyAcceleration = 18f;
        [SerializeField] private float _jumpHeight = 3.2f;

        [Header("Ground Detection")]
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private float _groundCheckRadius = 0.35f;
        [SerializeField] private LayerMask _cloudMask;

        [Header("Visual & Audio")]
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private AudioClip _jumpClip;

        public bool IsGrounded { get; private set; }
        public int FacingDirection { get; private set; } = 1;

        private Rigidbody _body;
        private float _horizontalInput;
        private bool _hasJumpRequest;
        private bool _isOnSlipperyCloud;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;

            if (_visualRoot == null)
            {
                _visualRoot = transform;
            }
        }

        private void Update()
        {
            if (Time.timeScale == 0f || (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver))
            {
                _horizontalInput = 0f;
                return;
            }

            ReadInput();
            UpdateFacingDirection();
        }

        private void FixedUpdate()
        {
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;

            CheckGround();
            ApplyHorizontalMovement();
            ApplyJump();
        }

        private void ReadInput()
        {
            if (_moveAction != null)
            {
                _horizontalInput = _moveAction.action.ReadValue<Vector2>().x;
            }
            else if (Keyboard.current != null)
            {
                float left = (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) ? -1f : 0f;
                float right = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) ? 1f : 0f;
                _horizontalInput = left + right;
            }

            bool isJumpPressed = _jumpAction != null
                ? _jumpAction.action.WasPressedThisFrame()
                : (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

            if (isJumpPressed && IsGrounded)
            {
                _hasJumpRequest = true;
            }
        }

        private void UpdateFacingDirection()
        {
            if (Mathf.Abs(_horizontalInput) < 0.05f) return;

            FacingDirection = _horizontalInput > 0f ? 1 : -1;
            float targetYaw = FacingDirection > 0 ? 90f : -90f;
            _visualRoot.localRotation = Quaternion.Euler(0f, targetYaw, 0f);
        }

        private void CheckGround()
        {
            if (_groundCheck == null)
            {
                IsGrounded = false;
                _isOnSlipperyCloud = false;
                return;
            }

            Collider[] hits = Physics.OverlapSphere(_groundCheck.position, _groundCheckRadius, _cloudMask);
            IsGrounded = hits.Length > 0;
            _isOnSlipperyCloud = false;

            foreach (Collider hit in hits)
            {
                CloudPlatform cloud = hit.GetComponentInParent<CloudPlatform>();
                if (cloud != null && cloud.Type == CloudType.Slippery)
                {
                    _isOnSlipperyCloud = true;
                    break;
                }
            }
        }

        private void ApplyHorizontalMovement()
        {
            float currentVelX = _body.linearVelocity.x;
            float targetVelX = _horizontalInput * _moveSpeed;

            if (Mathf.Abs(_horizontalInput) > 0.05f)
            {
                float accel = _isOnSlipperyCloud ? _slipperyAcceleration : _normalAcceleration;
                float forceX = (targetVelX - currentVelX) * accel;
                _body.AddForce(new Vector3(forceX, 0f, 0f), ForceMode.Acceleration);
            }
            else if (IsGrounded && !_isOnSlipperyCloud)
            {
                // Chỉ phanh nhanh trên mây thường / mây đặc biệt; trên mây trơn thả phím vẫn trượt theo quán tính
                float stopForceX = -currentVelX * _normalDeceleration;
                _body.AddForce(new Vector3(stopForceX, 0f, 0f), ForceMode.Acceleration);
            }

            Vector3 clampedVel = _body.linearVelocity;
            clampedVel.x = Mathf.Clamp(clampedVel.x, -_moveSpeed, _moveSpeed);
            _body.linearVelocity = clampedVel;
        }

        private void ApplyJump()
        {
            if (!_hasJumpRequest) return;
            _hasJumpRequest = false;

            if (!IsGrounded) return;

            Vector3 vel = _body.linearVelocity;
            vel.y = 0f;
            _body.linearVelocity = vel;

            float jumpSpeed = Mathf.Sqrt(2f * Mathf.Abs(Physics.gravity.y) * _jumpHeight);
            _body.AddForce(Vector3.up * jumpSpeed, ForceMode.VelocityChange);
            PlayJumpSound();
        }

        public void ResetVelocity()
        {
            _body.linearVelocity = Vector3.zero;
        }

        private void PlayJumpSound()
        {
            if (_jumpClip == null) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(_jumpClip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(_jumpClip, transform.position);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        }
    }
}