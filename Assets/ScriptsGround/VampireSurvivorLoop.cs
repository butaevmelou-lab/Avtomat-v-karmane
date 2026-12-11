using UnityEngine;
using System.Collections.Generic;
using System;

public class VampireSurvivorLoop : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public GameObject chunkPrefab;

    [Header("Настройки карты")]
    public float chunkWidth = 1203f; // ВПИШИТЕ СЮДА ВАШЕ РЕАЛЬНОЕ ЧИСЛО ИЗ ЛОГОВ
    public int totalChunks = 3;

    [Header("Настройки спавна")]
    public float bufferDistance = 100f; // Отступ можно сделать побольше

    private List<GameObject> chunks = new List<GameObject>();
    private Camera mainCamera;

    public event Action<GameObject> OnChunkMoved;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null) { Debug.LogError("Нет камеры!"); return; }
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player == null) { Debug.LogError("Нет игрока!"); return; }
        if (chunkPrefab == null) { Debug.LogError("Нет префаба!"); return; }

        for (int i = 0; i < totalChunks; i++)
        {
            // Исправленный спавн: (i - 1) ставит первый чанк СЛЕВА от нуля (игрока)
            GameObject newChunk = Instantiate(chunkPrefab, new Vector3((i - 1) * chunkWidth, 0, 0), Quaternion.identity, transform);
            chunks.Add(newChunk);
        }
    }

    void Update()
    {
        if (mainCamera == null || player == null || chunks.Count == 0) return;

        float rightEdgeOfScreen = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;
        float leftEdgeOfScreen = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x;

        float despawnRight = rightEdgeOfScreen + bufferDistance;
        float despawnLeft = leftEdgeOfScreen - bufferDistance;

        bool chunkMovedThisFrame = false;

        for (int i = 0; i < chunks.Count; i++)
        {
            if (chunkMovedThisFrame) break;

            GameObject chunk = chunks[i];
            float chunkX = chunk.transform.position.x;
            float chunkRightEdge = chunkX + chunkWidth;
            float chunkLeftEdge = chunkX;

            if (chunkRightEdge < despawnLeft)
            {
                float maxX = float.MinValue;
                foreach (var c in chunks) if (c.transform.position.x > maxX) maxX = c.transform.position.x;

                chunk.transform.position = new Vector3(maxX + chunkWidth, chunk.transform.position.y, chunk.transform.position.z);
                OnChunkMoved?.Invoke(chunk);
                chunkMovedThisFrame = true;
                Debug.Log("<color=green>ПЕРЕСТАНОВКА ВПРАВО!</color>");
            }
            else if (chunkLeftEdge > despawnRight)
            {
                float minX = float.MaxValue;
                foreach (var c in chunks) if (c.transform.position.x < minX) minX = c.transform.position.x;

                chunk.transform.position = new Vector3(minX - chunkWidth, chunk.transform.position.y, chunk.transform.position.z);
                OnChunkMoved?.Invoke(chunk);
                chunkMovedThisFrame = true;
                Debug.Log("<color=blue>ПЕРЕСТАНОВКА ВЛЕВО!</color>");
            }
        }
    }
}