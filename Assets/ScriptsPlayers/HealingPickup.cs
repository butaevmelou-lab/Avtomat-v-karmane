using UnityEngine;

public class HealingPickup : MonoBehaviour
{
    [Header("Настройки лечения")]
    public float healAmount = 50f; // Сколько HP восстанавливает

    [Header("Эффекты (опционально)")]
    public GameObject pickupEffect; // Партиклы при подборе

    private bool isPickedUp = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, что столкнулись с игроком
        if (isPickedUp) return;
        if (!other.CompareTag("Player")) return;

        // Лечим игрока
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.Heal(healAmount);
            Debug.Log($"Игрок восстановил {healAmount} HP!");
        }

        isPickedUp = true;

        // Показываем эффект (если есть)
        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        // Удаляем бургер со сцены
        Destroy(gameObject);
    }
}