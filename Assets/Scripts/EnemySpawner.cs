using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private const int MinIndex = 0;
    
    [SerializeField] private SpawnPoint[] _spawnPoints;
    [SerializeField] private float _spawnInterval = 2f;
    
    private WaitForSeconds _wait;
    
    private void Start()
    {
        _wait = new WaitForSeconds(_spawnInterval);
        StartCoroutine(SpawnEnemies());
    }
    
    private IEnumerator SpawnEnemies()
    {
        while (enabled)
        {
            SpawnRandomEnemy();
            yield return _wait;
        }
    }
    
    private void SpawnRandomEnemy()
    {
        SpawnPoint spawnPoint = GetRandomSpawnPoint();
        
        Enemy enemy = Instantiate(spawnPoint.EnemyPrefab, spawnPoint.Position, Quaternion.identity);
        enemy.SetTarget(spawnPoint.AssignedTarget.transform);
    }
    
    private SpawnPoint GetRandomSpawnPoint()
    {
        return _spawnPoints[Random.Range(MinIndex, _spawnPoints.Length)];
    }
}
