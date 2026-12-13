using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] List<Enemy> _enemyPrefabs;                          // all enemy types
    [SerializeField] float _spawnCooldown = 1f;                          // seconds between enemies
    [SerializeField] float _spawnCooldownReductionMultiplier = 0.99f;    // must be between 0 and 1
    [SerializeField] Tilemap _groundTiles;

    float _nextSpawnTime;
    List<Vector3> _spawnPositions = new();

    void Start()
    {
        SetEnemySpawnPositions();
        // every second the game gets a bit harder
        InvokeRepeating(nameof(HandleGameDifficultyIncrease), 1f, 1f);
    }

    void Update()
    {
        HandleEnemySpawning();
    }

    // remember the center of every painted ground tile
    void SetEnemySpawnPositions()
    {
        foreach (Vector3Int position in _groundTiles.cellBounds.allPositionsWithin)
        {
            if (_groundTiles.HasTile(position))
            {
                _spawnPositions.Add(_groundTiles.GetCellCenterWorld(position));
            }
        }
    }

    void HandleEnemySpawning()
    {
        if (Time.time < _nextSpawnTime) return; // not time yet

        _nextSpawnTime = Time.time + _spawnCooldown;
        SpawnEnemyToRandomLocation();
    }

    void SpawnEnemyToRandomLocation()
    {
        Instantiate(GetRandomEnemy(), GetRandomPosition(), Quaternion.identity);
    }

    // pick one enemy type from the list
    Enemy GetRandomEnemy()
    {
        return _enemyPrefabs[Random.Range(0, _enemyPrefabs.Count)];
    }

    Vector3 GetRandomPosition()
    {
        return _spawnPositions[Random.Range(0, _spawnPositions.Count)];
    }

    void HandleGameDifficultyIncrease()
    {
        _spawnCooldown *= _spawnCooldownReductionMultiplier; // shorter pause = more enemies
    }
}