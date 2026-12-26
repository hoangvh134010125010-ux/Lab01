using System;
using DG.Tweening;
using Lab02;
using Lab03;
using UnityEngine;

namespace Lab04
{
    [RequireComponent(typeof(Collider))]
    public class TargetCrate : MonoBehaviour, IDamageable
    {
        [Header("Stats")]
        [SerializeField] private int _maxHp = 50;

        [Header("Break Effects")]
        [SerializeField] private GameObject _breakEffectPrefab;
        [SerializeField] private AudioClip _breakClip;

        public event Action<TargetCrate> onDestroyed;

        private int _currentHp;
        private bool _isDestroyed;

        private void Awake()
        {
            _currentHp = _maxHp;
        }

        public void TakeDamage(int amount)
        {
            if (_isDestroyed || amount <= 0) return;

            _currentHp -= amount;

            if (_currentHp <= 0)
            {
                BreakCrate();
            }
            else
            {
                transform.DOKill();
                transform.DOShakeScale(0.12f, 0.12f, 8, 90f);
            }
        }

        private void BreakCrate()
        {
            _isDestroyed = true;

            if (_breakEffectPrefab != null)
            {
                if (PoolManager.Instance != null)
                {
                    PoolManager.Instance.Spawn(_breakEffectPrefab, transform.position, Quaternion.identity);
                }
                else
                {
                    Instantiate(_breakEffectPrefab, transform.position, Quaternion.identity);
                }
            }

            if (_breakClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(_breakClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(_breakClip, transform.position);
                }
            }

            onDestroyed?.Invoke(this);
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}