using System.Collections;
using UnityEngine;

namespace Lab04
{
    public class PooledVfx : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 1.5f;

        private ParticleSystem[] _particles;
        private Coroutine _despawnRoutine;

        private void Awake()
        {
            _particles = GetComponentsInChildren<ParticleSystem>(true);
        }

        private void OnEnable()
        {
            foreach (ParticleSystem ps in _particles)
            {
                ps.Clear(true);
                ps.Play(true);
            }

            if (_despawnRoutine != null)
            {
                StopCoroutine(_despawnRoutine);
            }

            _despawnRoutine = StartCoroutine(DespawnAfterDelayRoutine());
        }

        private void OnDisable()
        {
            if (_despawnRoutine != null)
            {
                StopCoroutine(_despawnRoutine);
                _despawnRoutine = null;
            }
        }

        private IEnumerator DespawnAfterDelayRoutine()
        {
            yield return new WaitForSeconds(_lifeTime);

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