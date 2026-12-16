using System.Collections.Generic;
using UnityEngine;
namespace Lab01
{
    public class Hazard : MonoBehaviour
    {
        public static readonly List<Hazard> ACTIVE_HAZARD = new();
        [Header("Start")]
        [SerializeField] private int _maxHp = 2;
        [SerializeField] private int _scoreValue = 10;
        [SerializeField] private protected float _MoveSpeed = 3f;
        [SerializeField] private float _hitRadius = 0.7f;

        [Header("Effects")]
        [SerializeField] private GameObject _explosionPrefab;
        [SerializeField] private AudioClip _explosionClip;

        protected PlayerShip _Player;
        private int _currentHp;
        public float HitRadius => _hitRadius;

        private void OnEnable()
        {
            ACTIVE_HAZARD.Add(this);
        }
        private void OnDisable()
        {
            ACTIVE_HAZARD.Remove(this);
        }
        protected virtual void Start()
        {
            _currentHp = _maxHp;
            _Player = FindFirstObjectByType<PlayerShip>();
        }

        protected virtual void Update()
        {
            Move();
            if (IsOutOfBounds())
            {
                Destroy(gameObject);
                return;
            }

            CheckPlayerCollision();
        }
        protected virtual void Move()
        {
            transform.Translate(Vector3.back * (_MoveSpeed * Time.deltaTime), Space.World);
        }
        private void CheckPlayerCollision()
        {
            if (_Player == null || !_Player.gameObject.activeInHierarchy) return;

            float dist = Vector3.Distance(transform.position, _Player.transform.position);
            if (dist <= _hitRadius + _Player.HitRadius)
            {
                _Player.TakeHit();
                Explode(false);
            }
        }
        public void TakeHit(int damage)
        {
            _currentHp -= damage;
            if (_currentHp <= 0)
            {
                Explode(true);
            }
        }
        private void Explode(bool shouldAddScore)
        {
            if (shouldAddScore)
            {
                GameManager.Instance.AddScore(_scoreValue);
            }
            if (_explosionPrefab != null)
            {
                Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            }
            if (_explosionClip != null)
            {
                AudioSource.PlayClipAtPoint(_explosionClip, transform.position);
            }
            Destroy(gameObject);
        }
        private bool IsOutOfBounds()
        {
            const float MARGIN = 2f;
            return transform.position.z < GameManager.Instance.MinZ - MARGIN;
        }
    }
}
