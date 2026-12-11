using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    [Header("Что выпадает (префабы)")]
    public GameObject bronzeCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject goldCoinPrefab;

    [Header("Бургеры")]
    public GameObject burgerPrefab1; // Первый вид бургера
    public GameObject burgerPrefab2; // Второй вид бургера

    [Header("Шансы выпадения (от 0 до 100)")]
    [Range(0f, 100f)] public float bronzeChance = 80f;
    [Range(0f, 100f)] public float silverChance = 30f;
    [Range(0f, 100f)] public float goldChance = 10f;
    [Range(0f, 100f)] public float burgerChance = 15f;

    [Header("Ограничения")]
    public int maxDrops = 5;

    private bool isBroken = false;

    public void Break()
    {
        if (isBroken) return;
        isBroken = true;

        int dropsCount = 0;
        bool droppedBronze = false;
        bool droppedSilver = false;
        bool droppedGold = false;
        bool droppedBurger = false; // Флаг, чтобы бургер выпал только один раз

        while (dropsCount < maxDrops)
        {
            bool droppedSomething = false;

            // 1. Проверяем бургеры (если еще ни один не выпал)
            if (!droppedBurger && Random.Range(0f, 100f) <= burgerChance)
            {
                // Рандомно выбираем, какой из двух бургеров выпадет
                GameObject selectedBurger = (Random.value > 0.5f) ? burgerPrefab1 : burgerPrefab2;

                if (selectedBurger != null)
                {
                    SpawnItem(selectedBurger);
                    droppedBurger = true;
                    droppedSomething = true;
                    dropsCount++;
                }
            }

            // 2. Проверяем золото
            if (!droppedGold && goldCoinPrefab != null && Random.Range(0f, 100f) <= goldChance)
            {
                SpawnItem(goldCoinPrefab);
                droppedGold = true;
                droppedSomething = true;
                dropsCount++;
            }

            // 3. Проверяем серебро
            if (!droppedSilver && silverCoinPrefab != null && Random.Range(0f, 100f) <= silverChance)
            {
                SpawnItem(silverCoinPrefab);
                droppedSilver = true;
                droppedSomething = true;
                dropsCount++;
            }

            // 4. Проверяем бронзу
            if (!droppedBronze && bronzeCoinPrefab != null && Random.Range(0f, 100f) <= bronzeChance)
            {
                SpawnItem(bronzeCoinPrefab);
                droppedBronze = true;
                droppedSomething = true;
                dropsCount++;
            }

            if (!droppedSomething) break;
        }

        Destroy(gameObject);
    }

    void SpawnItem(GameObject prefab)
    {
        Vector3 spawnPos = transform.position + new Vector3(0, 0.5f, 0);
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
}