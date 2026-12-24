using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class CloudPlatform : MonoBehaviour
    {
        [Header("Cloud Settings")]
        [SerializeField] private CloudType _cloudType = CloudType.Normal;
        [SerializeField] private float _fallDelay = 1.0f;
        [SerializeField] private float _fallSpeed = 4.5f;
        [SerializeField] private float _destroyAfterFall = 3f;

        public CloudType Type => _cloudType;

        private Rigidbody _body;
        private bool _hasTriggeredFall;
        private bool _isFalling;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.useGravity = false;
        }

        private void FixedUpdate()
        {
            if (!_isFalling) return;

            Vector3 nextPos = _body.position + Vector3.down * (_fallSpeed * Time.fixedDeltaTime);
            _body.MovePosition(nextPos);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_cloudType == CloudType.Special || _hasTriggeredFall) return;
            if (!collision.gameObject.CompareTag("Player")) return;

            // Chỉ kích hoạt rơi khi người chơi đứng phía trên mặt mây
            if (collision.transform.position.y >= transform.position.y)
            {
                _hasTriggeredFall = true;
                StartCoroutine(FallRoutine());
            }
        }

        private IEnumerator FallRoutine()
        {
            transform.DOShakePosition(_fallDelay, new Vector3(0.08f, 0.04f, 0f), 16, 90f, false, false);
            yield return new WaitForSeconds(_fallDelay);

            _isFalling = true;
            Destroy(gameObject, _destroyAfterFall);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}