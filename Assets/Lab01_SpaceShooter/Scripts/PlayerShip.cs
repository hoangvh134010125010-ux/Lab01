using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine.EventSystems;


namespace Lab01
{
    public class PlayerShip : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private float _moveSpeed = 5f;
        [Header("Shooting")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 0.2f;
        [SerializeField] private AudioClip _shootClip;
        [Header("Combat")]
        [SerializeField] private float _hitRadius = 1f;
        [SerializeField] private float _invincibleDuration = 1f;
        [SerializeField] private GameObject _explosionPrefab;
        [SerializeField] private AudioClip _explosionClip;
        private Camera _mainCamera;
        private Renderer[] _renderers;
        private float _nextFireTime;
        private bool _isInvincible;

        public float HitRadius => _hitRadius;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _renderers = GetComponentsInChildren<Renderer>();
        }
        private void Update()
        {
            if (GameManager.Instance.IsGameOver || GameManager.Instance == null || Time.timeScale == 0) return;

            HandleMovement();
            HandleAiming();
            HandleShooting();
        }
        private void HandleMovement()
        {
            if (_moveAction == null) return;
            Vector2 input = _moveAction.action.ReadValue<Vector2>();
            Vector3 direction = new Vector3(input.x, 0f, input.y).normalized;
            Vector3 nextPosition = transform.position + direction * (_moveSpeed * Time.deltaTime);

            GameManager gm = GameManager.Instance;
            nextPosition.x = Mathf.Clamp(nextPosition.x, gm.MinX, gm.MaxX);
            nextPosition.z = Mathf.Clamp(nextPosition.z, gm.MinZ, gm.MaxZ);

            transform.position = nextPosition;
        }
        private void HandleAiming()
        {
            if (Mouse.current == null || _mainCamera == null) return;
            
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            float distanceToPlane = Mathf.Abs(_mainCamera.transform.position.y - transform.position.y);
            Vector3 mouseWorldPos = _mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, distanceToPlane));
            mouseWorldPos.y = transform.position.y;

            Vector3 lookDirection = mouseWorldPos - transform.position;
            if (lookDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }
        private void HandleShooting()
        {
            if (Mouse.current == null || _bulletPrefab == null || _muzzle == null) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; 

            if (Mouse.current.leftButton.isPressed && Time.time >= _nextFireTime)
            {
                _nextFireTime = Time.time + _fireRate;
                Instantiate(_bulletPrefab, _muzzle.position, _muzzle.rotation);

                if (_shootClip != null)
                {
                    AudioSource.PlayClipAtPoint(_shootClip, transform.position);
                }
            }
        }

        public void TakeHit()
        {
            if (_isInvincible || GameManager.Instance.IsGameOver) return;
            GameManager.Instance.LoseLife();

            if (GameManager.Instance.IsGameOver)
            {
                Explode();
            }
            else
            {
                StartCoroutine(InvincibilityRoutine());
            }
        }
        private IEnumerator InvincibilityRoutine()
        {
            _isInvincible = true;
            float elapsed = 0f;
            const float BLINK_INTERVAL = 0.1f;
            while (elapsed < _invincibleDuration)
            {
                SetRenderersEnabled(false);
                yield return new WaitForSeconds(BLINK_INTERVAL);
                SetRenderersEnabled(true);
                yield return new WaitForSeconds(BLINK_INTERVAL);
                elapsed += BLINK_INTERVAL * 2f;
            }

            SetRenderersEnabled(true);
            _isInvincible = false;
        }
        private void SetRenderersEnabled(bool isEnabled)
        {
            foreach (Renderer r in _renderers)
            {
                r.enabled = isEnabled;
            }
        }
        private void Explode()
        {
            if (_explosionPrefab != null)
            {
                Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            }
            if (_explosionClip != null)
            {
                AudioSource.PlayClipAtPoint(_explosionClip, transform.position);
            }
            gameObject.SetActive(false);
        }
    }
}

