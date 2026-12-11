using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    public GameObject enemyPrefab;       // Префаб врага
    public float spawnInterval = 2f;     // Как часто спавнить (2 секунды)
    public float spawnDistance = 15f;    // На каком расстоянии от игрока спавнить (за экраном)
    public int maxEnemies = 50;          // Максимум врагов на сцене (чтобы не лагало)

    private Transform player;
    private float nextSpawnTime = 0f;
    private int currentEnemyCount = 0;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null || enemyPrefab == null) return;

        if (Time.time >= nextSpawnTime && currentEnemyCount < maxEnemies)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        // Выбираем случайный угол (в радиусе 360 градусов)
        float randomAngle = Random.Range(0f, 360f);

        // Переводим угол в радианы для математики
        float radians = randomAngle * Mathf.Deg2Rad;

        // Вычисляем позицию на окружности вокруг игрока
        float spawnX = player.position.x + Mathf.Cos(radians) * spawnDistance;
        float spawnY = player.position.y + Mathf.Sin(radians) * spawnDistance;

        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        // Спавним врага
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        currentEnemyCount++;
    }

    // Метод для вызова, когда враг умирает (чтобы счетчик уменьшался)
    public void OnEnemyDied()
    {
        currentEnemyCount--;
    }
}