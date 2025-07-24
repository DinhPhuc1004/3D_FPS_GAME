using UnityEngine;

public class GenerateEnemy : MonoBehaviour
{
     [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public int maxEnemies = 10;
    public float spawnInterval = 5f;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;       // Mảng các điểm spawn

    private float timer;
    private int currentEnemyCount;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval && currentEnemyCount < maxEnemies)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;

        // Chọn 1 điểm spawn random
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        currentEnemyCount++;

        // Lắng nghe enemy chết
        EnemyHealth enemyHealth = newEnemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDeath += OnEnemyDeath;
        }
    }

    void OnEnemyDeath()
    {
        currentEnemyCount--;
    }
}
