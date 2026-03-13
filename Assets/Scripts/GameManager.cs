using System;
using UnityEngine;
using Random = UnityEngine.Random;

public static class EventHandler
{
    internal static Action<float> UpdateTimer;
    internal static Action<Vector3> StartMove;
    internal static Action RespawnEntities;
    internal static Action<long> UpdateScore;
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private Transform enemyPrefab;
    [SerializeField] private PlayerHandler playerPrefab;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private float spawnHeight = 1f;
    [SerializeField] private int scoreIncrement = 10;
    [SerializeField] private float minSpawnDistance = 4f;

    internal Transform enemy;
    private PlayerHandler player;

    private long score;

    private void OnEnable()
    {
        EventHandler.RespawnEntities += RespawnEntities;
    }

    private void OnDisable()
    {
        EventHandler.RespawnEntities -= RespawnEntities;
    }


    void Start()
    {
        Vector3 enemyPos = GetRandomSpawnPosition();
        Vector3 playerPos = GetValidSpawnPosition(enemyPos);

        enemy = Instantiate(enemyPrefab, enemyPos, Quaternion.identity);
        player = Instantiate(playerPrefab, playerPos, Quaternion.identity);

        EventHandler.StartMove?.Invoke(enemy.position);
    }


    private void RespawnEntities()
    {
        UpdateScoreAndNotify();

        enemy.position = GetRandomSpawnPosition();
        player.transform.position = GetValidSpawnPosition(enemy.position);
        EventHandler.StartMove?.Invoke(enemy.position);
    }

    private Vector3 GetValidSpawnPosition(Vector3 existingPosition)
    {
        Vector3 newPosition;
        int maxAttempts = 10;
        int attempts = 0;

        do
        {
            newPosition = GetRandomSpawnPosition();
            attempts++;
        }
        while ((newPosition - existingPosition).sqrMagnitude < minSpawnDistance && attempts < maxAttempts);

        return newPosition;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(-spawnRadius, spawnRadius);
        float z = Random.Range(-spawnRadius, spawnRadius);
        return new Vector3(x, spawnHeight, z);
    }

    private void UpdateScoreAndNotify()
    {
        score += scoreIncrement;
        EventHandler.UpdateScore?.Invoke(score);
    }
}
