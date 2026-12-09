using UnityEngine;
using System.Collections.Generic;

public class InfiniteChunkManager : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public GameObject chunkPrefab; // Префаб, содержащий все Tilemap

    [Header("Настройки")]
    public int chunkSize = 20;      // Размер плитки в юнитах
    public int viewRadius = 2;      // Радиус видимости (сколько плиток вокруг игрока)

    private Dictionary<Vector2Int, GameObject> activeChunks = new Dictionary<Vector2Int, GameObject>();

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        UpdateChunks(true);
    }

    void Update()
    {
        // Каждый кадр проверяем, не изменилась ли плиточная координата игрока
        Vector2Int playerChunk = GetChunkCoord(player.position);
        UpdateChunks(false);
    }

    Vector2Int GetChunkCoord(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPos.x / chunkSize),
            Mathf.FloorToInt(worldPos.y / chunkSize)
        );
    }

    void UpdateChunks(bool force)
    {
        Vector2Int center = GetChunkCoord(player.position);
        HashSet<Vector2Int> needed = new HashSet<Vector2Int>();

        // Вычисляем, какие плитки должны существовать вокруг игрока
        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int y = -viewRadius; y <= viewRadius; y++)
            {
                needed.Add(new Vector2Int(center.x + x, center.y + y));
            }
        }

        // 1. Переиспользуем существующие плитки: находим плитки, которые не нужны, и перемещаем их в новые позиции
        List<Vector2Int> toRemove = new List<Vector2Int>();
        foreach (var kvp in activeChunks)
        {
            if (!needed.Contains(kvp.Key))
            {
                toRemove.Add(kvp.Key);
            }
        }

        // 2. Для каждой нужной, но не существующей позиции берём одну из старых плиток и перемещаем её
        foreach (var coord in needed)
        {
            if (!activeChunks.ContainsKey(coord))
            {
                if (toRemove.Count > 0)
                {
                    // Переиспользуем старую плитку
                    Vector2Int oldCoord = toRemove[0];
                    toRemove.RemoveAt(0);
                    GameObject chunk = activeChunks[oldCoord];
                    activeChunks.Remove(oldCoord);

                    // Перемещаем её в новую позицию
                    chunk.transform.position = new Vector3(coord.x * chunkSize, coord.y * chunkSize, 0);
                    activeChunks[coord] = chunk;

                    // При необходимости здесь можно перерисовать Tilemap
                }
                else
                {
                    // Если старых плиток нет (например, в начале игры), создаём новую
                    GameObject newChunk = Instantiate(chunkPrefab,
                        new Vector3(coord.x * chunkSize, coord.y * chunkSize, 0),
                        Quaternion.identity, transform);
                    activeChunks[coord] = newChunk;
                }
            }
        }

        // 3. Удаляем действительно избыточные плитки (если toRemove всё ещё содержит элементы)
        foreach (var coord in toRemove)
        {
            Destroy(activeChunks[coord]);
            activeChunks.Remove(coord);
        }
    }
}