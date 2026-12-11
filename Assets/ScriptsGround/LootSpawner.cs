using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    [Header("Префабы лута")]
    public GameObject[] lootPrefabs; // Сюда кидаем префабы сундуков, кристаллов и т.д.

    [Header("Настройки спавна")]
    public float spawnChance = 0.3f; // Шанс (30%), что в чанке появится лут
    public float minX = -15f;        // Границы внутри чанка, где может появиться лут
    public float maxX = 15f;
    public float minY = -5f;
    public float maxY = 5f;

    // Ссылка на ваш скрипт, который двигает чанки
    private VampireSurvivorLoop chunkManager;

    void Start()
    {
        chunkManager = FindObjectOfType<VampireSurvivorLoop>();
        if (chunkManager == null)
        {
            chunkManager.OnChunkMoved += OnChunkMoved;
            Debug.LogError("Не найден скрипт VampireSurvivorLoop на сцене!");
            return;
        }

        // Подписываемся на событие перестановки чанка
        // (Нам нужно будет добавить это событие в скрипт чанков)
        // Пока просто заспавним лут в стартовых чанках
    }

    // Этот метод будет вызываться из скрипта чанков при перестановке
    public void OnChunkMoved(GameObject chunk)
    {
        // Проверяем шанс спавна
        if (Random.value > spawnChance) return;

        // Выбираем случайный префаб из списка
        GameObject prefabToSpawn = lootPrefabs[Random.Range(0, lootPrefabs.Length)];

        // Генерируем случайную позицию ВНУТРИ координат чанка
        // Но так как нам нужно, чтобы лут двигался вместе с чанком,
        // мы делаем его ДОЧЕРНИМ объектом чанка!
        Vector3 localSpawnPos = new Vector3(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY),
            0
        );

        // Спавним лут и делаем его ребенком чанка
        GameObject newLoot = Instantiate(prefabToSpawn, chunk.transform);

        // Ставим его на локальную позицию внутри чанка
        newLoot.transform.localPosition = localSpawnPos;

        Debug.Log($"Заспавнили {newLoot.name} в чанке {chunk.name}");
    }
    void OnDestroy()
    {
        if (chunkManager != null)
            chunkManager.OnChunkMoved -= OnChunkMoved;
    }
}