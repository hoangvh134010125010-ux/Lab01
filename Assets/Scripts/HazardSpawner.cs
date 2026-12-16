using System.Collections;
using UnityEngine;
namespace Lab01
{
    public class HazardSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] _hazardPrefabs;
        [SerializeField] private float _spawnInterval = 1.5f;
        [SerializeField] private float _minSpawnInterval = 0.5f;
        [SerializeField] private float _intervalDecreaseRate = 0.02f;
        [SerializeField] private float _spawnOffsetZ = 1.5f;

        private void Start()
        {
            StartCoroutine(SpawnRoutine());
        }
        private IEnumerator SpawnRoutine()
        {
            float currentInterval = _spawnInterval;

            while (!GameManager.Instance.IsGameOver)
            {
                SpawnHazard();
                yield return new WaitForSeconds(currentInterval);
                currentInterval = Mathf.Max(_minSpawnInterval, currentInterval - _intervalDecreaseRate);

            }
        }
        private void SpawnHazard()
        {
            if (_hazardPrefabs == null || _hazardPrefabs.Length == 0) return;

            GameManager gm = GameManager.Instance;
            float randomX = Random.Range(gm.MinX, gm.MaxX);
            Vector3 spawnPos = new Vector3(randomX, 0f, gm.MaxZ + _spawnOffsetZ);

            GameObject prefab = _hazardPrefabs[Random.Range(0, _hazardPrefabs.Length)];
            Instantiate(prefab, spawnPos, prefab.transform.rotation);
        }
    }

}

