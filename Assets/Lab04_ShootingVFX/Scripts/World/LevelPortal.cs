using Lab02;
using UnityEngine;

namespace Lab04
{
    [RequireComponent(typeof(Collider))]
    public class LevelPortal : MonoBehaviour
    {
        [Header("Portal Flow")]
        [SerializeField] private string _nextSceneName = "Lab04_Level2";
        [SerializeField] private GameObject _portalVisualRoot;
        [SerializeField] private ParticleSystem[] _portalParticles;
        [SerializeField] private AudioClip _portalOpenClip;

        private bool _isOpen;
        private bool _hasTriggered;

        private void Awake()
        {
            SetPortalVisualActive(false);
        }

        public void OpenPortal()
        {
            if (_isOpen) return;

            _isOpen = true;
            SetPortalVisualActive(true);

            if (_portalOpenClip != null)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySfx(_portalOpenClip);
                }
                else
                {
                    AudioSource.PlayClipAtPoint(_portalOpenClip, transform.position);
                }
            }
        }

        private void SetPortalVisualActive(bool isActive)
        {
            if (_portalVisualRoot != null)
            {
                _portalVisualRoot.SetActive(isActive);
            }

            if (_portalParticles == null) return;

            foreach (ParticleSystem ps in _portalParticles)
            {
                if (ps == null) continue;
                if (isActive) ps.Play(true);
                else ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isOpen || _hasTriggered) return;
            if (!other.CompareTag("Player")) return;

            _hasTriggered = true;

            if (LevelManager.Instance != null && LevelManager.Instance.IsFinalLevel)
            {
                LevelManager.Instance.CompleteFinalLevel();
            }
            else if (!string.IsNullOrEmpty(_nextSceneName))
            {
                SceneTransitionManager.LoadSceneDirect(_nextSceneName);
            }
        }
    }
}