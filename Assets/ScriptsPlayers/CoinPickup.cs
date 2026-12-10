using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Header("Данные монеты")]
    public CoinData coinData; // Если используешь старый ассет монет
    public ItemData itemData; // Если монета создана как простой предмет для коллекции

    [Header("Ценность (если не задана в ассете)")]
    public int fallbackValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (GameDataManager.Instance == null) return;

        int value = fallbackValue;

        // Берем ценность из CoinData, если он есть
        if (coinData != null)
            value = coinData.value;
        // Либо, если это простой предмет, берем ценность из fallbackValue (настроим в инспекторе)

        GameDataManager.Instance.goldEarned += value;

        Destroy(gameObject);
    }
}