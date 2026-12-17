using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxEnemies = 5;

    [SerializeField] private float minimumSpawnTime = 1f;
    [SerializeField] private float maximumSpawnTime = 3f;
    [SerializeField] private float spawnRadius = 2f;

    private float _timeUntilSpawn;
    private readonly List<GameObject> _activeEnemies = new List<GameObject>();
    private Collider[] _spawnerColliders;

    private void Awake()
    {
        _spawnerColliders = GetComponentsInChildren<Collider>();
        SetTimeUntilSpawn();
    }

    private void SetTimeUntilSpawn()
    {
        _timeUntilSpawn = Random.Range(minimumSpawnTime, maximumSpawnTime);
    }

    private void Update()
    {
        _activeEnemies.RemoveAll(enemy => enemy == null || !enemy.activeInHierarchy);

        if (_activeEnemies.Count >= maxEnemies)
        {
            return;
        }

        _timeUntilSpawn -= Time.deltaTime;

        if (_timeUntilSpawn <= 0f)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

            GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            // Prevent newly spawned enemies from snagging on any collider attached to the spawner
            Collider[] enemyColliders = newEnemy.GetComponentsInChildren<Collider>();
            foreach (Collider enemyCol in enemyColliders)
            {
                foreach (Collider spawnerCol in _spawnerColliders)
                {
                    if (enemyCol != null && spawnerCol != null)
                    {
                        Physics.IgnoreCollision(enemyCol, spawnerCol, true);
                    }
                }
            }

            _activeEnemies.Add(newEnemy);
            SetTimeUntilSpawn();
        }
    }
}