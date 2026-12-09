using UnityEngine;
using System.Collections.Generic;

public class VampireSurvivorLoop : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public GameObject chunkPrefab; // Ваш префаб с частью карты

    [Header("Настройки")]
    public int chunkWidth = 20;    // Ширина чанка в юнитах (тайлах)
    public int totalChunks = 2;    // Сколько всего чанков на сцене (для коридора хватит 2 или 3)

    private List<GameObject> chunks = new List<GameObject>();

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;

        // Создаем чанки при старте игры
        for (int i = 0; i < totalChunks; i++)
        {
            GameObject newChunk = Instantiate(chunkPrefab, new Vector3(i * chunkWidth, 0, 0), Quaternion.identity, transform);
            chunks.Add(newChunk);
        }
    }

    void Update()
    {
        if (player == null) return;

        // Проверяем каждый чанк
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            float playerX = player.position.x;
            float chunkX = chunk.transform.position.x;

            // Если игрок ушел далеко ВПРАВО от этого чанка (чанк остался позади)
            if (playerX - chunkX > chunkWidth * 1.5f)
            {
                // Перемещаем этот чанк вперед (в самый конец)
                // Находим самый правый чанк, чтобы поставить новый за ним
                float maxX = float.MinValue;
                foreach (var c in chunks)
                {
                    if (c.transform.position.x > maxX) maxX = c.transform.position.x;
                }
                chunk.transform.position = new Vector3(maxX + chunkWidth, chunk.transform.position.y, chunk.transform.position.z);
            }

            // Если игрок ушел далеко ВЛЕВО от этого чанка (чанк остался впереди)
            else if (chunkX - playerX > chunkWidth * 1.5f)
            {
                // Перемещаем этот чанк назад (в самое начало)
                float minX = float.MaxValue;
                foreach (var c in chunks)
                {
                    if (c.transform.position.x < minX) minX = c.transform.position.x;
                }
                chunk.transform.position = new Vector3(minX - chunkWidth, chunk.transform.position.y, chunk.transform.position.z);
            }
        }
    }
}