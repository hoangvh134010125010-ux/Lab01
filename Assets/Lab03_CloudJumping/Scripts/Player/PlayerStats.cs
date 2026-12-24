using UnityEngine;
using Lab02;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
namespace Lab03
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private int _maxHp = 5;
        [SerializeField] private float _maxEnergy = 100f;
        [SerializeField] private float _invincibleDuration = 1.2f;
        [SerializeField] private AudioClip _hurtClip;
        public event Action<int, int> onHpChanged;
        public event Action<float, float> onEnergyChanged;

        public int CurrentHp { get; private set; }
        public int MaxHp => _maxHp;
        public float CurrentEnergy { get; private set; }
        public float MaxEnergy => _maxEnergy;

        private Renderer[] _renderers;
        private bool _isInvincible;

        private void Awake()
        {
            CurrentHp = _maxHp;
            CurrentEnergy = _maxEnergy;
            _renderers = GetComponentsInChildren<Renderer>();
        }
        public void TakeDamage(int amount)
        {
            if (amount <= 0 || _isInvincible) return;
            if (CloudGameManager.Instance != null && CloudGameManager.Instance.IsGameOver) return;

            CurrentHp = Mathf.Max(0, CurrentHp - amount);
            onHpChanged?.Invoke(CurrentHp, _maxHp);
            PlaySound(_hurtClip);

            if (CurrentHp <= 0)
            {
                CloudGameManager.Instance?.TriggerGameOver();
            }
            else
            {
                StartCoroutine(InvincibilityRoutine());
            }
        }
       public void Heal(int amount)
        {
            if (amount <= 0) return;

            CurrentHp = Mathf.Min(_maxHp, CurrentHp + amount);
            onHpChanged?.Invoke(CurrentHp, _maxHp);
        }

        public bool HasEnoughEnergy(float cost)
        {
            return CurrentEnergy >= cost;
        }

        public bool TryUseEnergy(float cost)
        {
            if (CurrentEnergy < cost) return false;

            CurrentEnergy = Mathf.Max(0f, CurrentEnergy - cost);
            onEnergyChanged?.Invoke(CurrentEnergy, _maxEnergy);
            return true;
        }

        public void RestoreEnergy(float amount)
        {
            if (amount <= 0f) return;

            CurrentEnergy = Mathf.Min(_maxEnergy, CurrentEnergy + amount);
            onEnergyChanged?.Invoke(CurrentEnergy, _maxEnergy);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out ICollectable collectable))
            {
                collectable.Collect(gameObject);
            }
        }

        private IEnumerator InvincibilityRoutine()
        {
            _isInvincible = true;
            float elapsed = 0f;
            const float BLINK_STEP = 0.1f;

            while (elapsed < _invincibleDuration)
            {
                SetRenderersVisible(false);
                yield return new WaitForSeconds(BLINK_STEP);
                SetRenderersVisible(true);
                yield return new WaitForSeconds(BLINK_STEP);
                elapsed += BLINK_STEP * 2f;
            }

            SetRenderersVisible(true);
            _isInvincible = false;
        }

        private void SetRenderersVisible(bool isVisible)
        {
            foreach (Renderer r in _renderers)
            {
                r.enabled = isVisible;
            }
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip == null) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(clip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(clip, transform.position);
            }
        }
    }
}


