using UnityEngine;

namespace Lab04
{
    public class EnvironmentEffectFollower : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 12f, 0f);
        [SerializeField] private bool _followY;

        private float _initialY;

        private void Start()
        {
            _initialY = transform.position.y;

            if (_target == null)
            {
                FirstPersonController player = FindFirstObjectByType<FirstPersonController>();
                if (player != null) _target = player.transform;
            }
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            float posY = _followY ? (_target.position.y + _offset.y) : _initialY;
            transform.position = new Vector3(
                _target.position.x + _offset.x,
                posY,
                _target.position.z + _offset.z
            );
        }
    }
}