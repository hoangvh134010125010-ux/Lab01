using System.Collections.Generic;
using Lab02;
using Lab03;
using UnityEngine;

namespace Lab04
{
    public class BulletProjectile : MonoBehaviour
    {
        [SerializeField] private LayerMask _hitMask = ~0;

        private WeaponSO _weaponData;
        private Vector3 _velocity;
        private float _elapsedTime;
        private bool _isSpent;
        private TrailRenderer _trail;

        private void Awake()
        {
            _trail = GetComponentInChildren<TrailRenderer>();
        }

        public void Initialize(WeaponSO weaponData, Vector3 direction)
        {
            _weaponData = weaponData;
            _velocity = direction.normalized * weaponData.BulletSpeed;
            _elapsedTime = 0f;
            _isSpent = false;

            if (_trail != null)
            {
                _trail.Clear();
            }
        }

        private void Update()
        {
            if (_isSpent || _weaponData == null) return;

            float dt = Time.deltaTime;
            _elapsedTime += dt;

            if (_elapsedTime >= _weaponData.BulletLifeTime)
            {
                ReturnToPool();
                return;
            }

            if (_weaponData.UseGravity)
            {
                _velocity += Physics.gravity * dt;
            }

            Vector3 step = _velocity * dt;
            float distance = step.magnitude;

            if (distance > 0.0001f)
            {
                if (Physics.Raycast(transform.position, step / distance, out RaycastHit hit, distance, _hitMask, QueryTriggerInteraction.Ignore))
                {
                    HandleImpact(hit);
                    return;
                }

                transform.position += step;
                transform.rotation = Quaternion.LookRotation(_velocity);
            }
        }

        private void HandleImpact(RaycastHit hit)
        {
            _isSpent = true;

            if (_weaponData.IsExplosive)
            {
                ApplyAreaDamage(hit.point);
            }
            else
            {
                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
                damageable?.TakeDamage(_weaponData.Damage);
            }

            if (_weaponData.HitEffectPrefab != null && PoolManager.Instance != null)
            {
                Quaternion surfaceRotation = Quaternion.LookRotation(hit.normal);
                PoolManager.Instance.Spawn(_weaponData.HitEffectPrefab, hit.point + hit.normal * 0.02f, surfaceRotation);
            }

            if (_weaponData.HitClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(_weaponData.HitClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(_weaponData.HitClip, hit.point);
                }
            }

            ReturnToPool();
        }

        private void ApplyAreaDamage(Vector3 center)
        {
            Collider[] hits = Physics.OverlapSphere(center, _weaponData.ExplosionRadius, _hitMask, QueryTriggerInteraction.Ignore);
            HashSet<IDamageable> damagedTargets = new();

            foreach (Collider col in hits)
            {
                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target != null && !damagedTargets.Contains(target))
                {
                    damagedTargets.Add(target);
                    target.TakeDamage(_weaponData.Damage);
                }
            }
        }

        private void ReturnToPool()
        {
            _isSpent = true;
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Despawn(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}