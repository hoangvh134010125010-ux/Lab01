using UnityEngine;
namespace Lab01
{
    public class EnemyShip : Hazard
    {
        [Header("Enemy Shooting")]
        [SerializeField] private GameObject _enemyBulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireInterval = 1.5f;

        protected override void Start()
        {
            base.Start();
            InvokeRepeating(nameof(ShootAtPlayer), _fireInterval, _fireInterval);
        }
        private void ShootAtPlayer()
        {
            if (GameManager.Instance.IsGameOver) return;
            if (_Player == null || !_Player.gameObject.activeInHierarchy) return;
            if (_enemyBulletPrefab == null) return;

            Vector3 spawnPos = _muzzle != null ? _muzzle.position : transform.position;
            Vector3 direction = _Player.transform.position - spawnPos;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion rotation = Quaternion.LookRotation(direction);
                Instantiate(_enemyBulletPrefab, spawnPos, rotation);
            }
        }
    }


}

