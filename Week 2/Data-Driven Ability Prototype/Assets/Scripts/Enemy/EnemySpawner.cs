using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxEnemies = 5;

    [SerializeField] private float minimumSpawnTime = 1f;
    [SerializeField] private float maximumSpawnTime = 3f;

    private float _timeUntilSpawn;
    private readonly List<GameObject> _activeEnemies = new List<GameObject>();

    private void SetTimeUntilSpawn()
    {
        // Sets the time until spawn between the min and max
        _timeUntilSpawn = Random.Range(minimumSpawnTime, maximumSpawnTime);
    }

    private void Awake()
    {
        SetTimeUntilSpawn();
    }

    private void Update()
    {
        // Remove any enemies that have been destroyed
        _activeEnemies.RemoveAll(enemy => enemy == null);

        // Don't count down or spawn while at the instance limit
        if (_activeEnemies.Count >= maxEnemies)
        {
            return;
        }

        // Counts down the time until spawn
        _timeUntilSpawn -= Time.deltaTime;

        if (_timeUntilSpawn <= 0f)
        {
            // Spawns the enemy at the spawner and tracks it
            GameObject newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            _activeEnemies.Add(newEnemy);

            // Restarts the spawn timer
            SetTimeUntilSpawn();
        }
    }
}