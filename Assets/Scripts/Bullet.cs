using UnityEngine;

namespace Lab01
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 15f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _hitRadius = 0.25f;
        [SerializeField] private bool _isPlayerBullet = true;

        private PlayerShip _player;
        private void Start()
        {
            if (!_isPlayerBullet)
            {
                _player = FindFirstObjectByType<PlayerShip>();
            }
        }
        private void Update()
        {
            transform.Translate(Vector3.forward * (_speed * Time.deltaTime), Space.Self);

            if (IsOutOfBounds())
            {
                Destroy(gameObject);
                return;
            }
            CheckCollision();
        }
        private void CheckCollision()
        {
            if (_isPlayerBullet)
            {
                Hazard[] hazards = FindObjectsByType<Hazard>(FindObjectsSortMode.None);
                for (int i = hazards.Length - 1; i >= 0; i--)
                {
                    Hazard hazard = hazards[i];
                    if (hazard == null) continue;

                    float dist = Vector3.Distance(transform.position, hazard.transform.position);
                    if (dist <= _hitRadius + hazard.HitRadius)
                    {
                        hazard.TakeHit(_damage);
                        Destroy(gameObject);
                        return;
                    }
                }
            }
            else if (_player != null && _player.gameObject.activeInHierarchy)
            {
                float dist = Vector3.Distance(transform.position, _player.transform.position);
                if (dist <= _hitRadius + _player.HitRadius)
                {
                    _player.TakeHit();
                    Destroy(gameObject);
                }
            }
        }
        private bool IsOutOfBounds()
        {
            GameManager gm = GameManager.Instance;
            const float MARGIN = 2f;
            Vector3 pos = transform.position;

            return pos.x < gm.MinX - MARGIN || pos.x > gm.MaxX + MARGIN || pos.z < gm.MinZ - MARGIN || pos.z > gm.MaxZ + MARGIN;
        }
    }
}

