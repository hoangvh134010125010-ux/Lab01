using Lab02;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class FlyingMonster : MonoBehaviour, IDamageable
    {
        [Header("Stats & Patrol")]
        [SerializeField] private int _maxHp = 2;
        [SerializeField] private int _contactDamage = 1;
        [SerializeField] private float _flySpeed = 3.5f;
        [SerializeField] private float _patrolDistance = 4f;

        [Header("Effects")]
        [SerializeField] private GameObject _deathEffectPrefab;
        [SerializeField] private AudioClip _deathClip;

        private Rigidbody _body;
        private Vector3 _originPos;
        private int _currentHp;
        private int _moveDir = -1;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.useGravity = false;

            _originPos = transform.position;
            _currentHp = _maxHp;
        }

        private void FixedUpdate()
        {
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;

            Vector3 nextPos = _body.position + Vector3.right * (_moveDir * _flySpeed * Time.fixedDeltaTime);
            float offsetX = nextPos.x - _originPos.x;

            if (offsetX <= -_patrolDistance)
            {
                _moveDir = 1;
                UpdateFacing();
            }
            else if (offsetX >= _patrolDistance)
            {
                _moveDir = -1;
                UpdateFacing();
            }

            _body.MovePosition(nextPos);
        }

        private void UpdateFacing()
        {
            float yaw = _moveDir > 0 ? 90f : -90f;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent(out IDamageable playerDamageable))
            {
                playerDamageable.TakeDamage(_contactDamage);
            }
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;

            _currentHp -= amount;
            if (_currentHp <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            if (_deathEffectPrefab != null)
            {
                Instantiate(_deathEffectPrefab, transform.position, Quaternion.identity);
            }

            if (_deathClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(_deathClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(_deathClip, transform.position);
                }
            }

            Destroy(gameObject);
        }
    }
}