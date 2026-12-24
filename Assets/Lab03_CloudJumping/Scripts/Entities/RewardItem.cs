using DG.Tweening;
using Lab02;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Collider))]
    public class RewardItem : MonoBehaviour, ICollectable
    {
        [SerializeField] private RewardType _rewardType = RewardType.Coin;
        [SerializeField] protected int _Amount = 1;
        [SerializeField] private AudioClip _collectClip;

        private bool _isCollected;

        private void Start()
        {
            transform.DORotate(new Vector3(0f, 360f, 0f), 2.5f, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart);
        }

        public void Collect(GameObject collector)
        {
            if (_isCollected) return;
            _isCollected = true;

            PlayerStats stats = collector.GetComponent<PlayerStats>();

            switch (_rewardType)
            {
                case RewardType.Health:
                    stats?.Heal(_Amount);
                    break;
                case RewardType.Coin:
                    CloudGameManager.Instance?.AddCoins(_Amount);
                    break;
                case RewardType.Energy:
                    stats?.RestoreEnergy(_Amount);
                    break;
            }

            if (_collectClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(_collectClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(_collectClip, transform.position);
                }
            }

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}