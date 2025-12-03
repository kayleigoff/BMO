using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 3f;      // seconds between spawns
    public float spawnDistance = 10f; // how far from player enemies spawn
    public float spawnRange = 5f;     // radius around the spawn point

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        InvokeRepeating("SpawnEnemy", 2f, spawnRate);
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        // Pick a random direction
        Vector2 randomDir = Random.insideUnitCircle.normalized;

        // Base spawn position far from player
        Vector2 basePos = (Vector2)player.position + randomDir * spawnDistance;

        // Random offset so all enemies don't spawn in a line
        Vector2 randomOffset = Random.insideUnitCircle * spawnRange;

        Vector2 finalPos = basePos + randomOffset;

        Instantiate(enemyPrefab, finalPos, Quaternion.identity);
    }
}
