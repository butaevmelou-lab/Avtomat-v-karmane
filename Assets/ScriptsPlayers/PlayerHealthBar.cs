using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    [Header("Настройки")]
    public Transform healthBarFill; // Сюда перетаскиваем объект HealthBarFill
    public float fullWidth = 1f;    // Ширина полоски при 100% HP (должна совпадать с Scale X у HealthBarBG)

    void Update()
    {
        // Если игрок или полоска не найдены — ничего не делаем
        if (PlayerHealth.Instance == null || healthBarFill == null) return;

        var hp = PlayerHealth.Instance;

        // Вычисляем процент здоровья (от 0 до 1)
        float percent = hp.currentHealth / hp.maxHealth;

        // Меняем ширину полоски
        Vector3 scale = healthBarFill.localScale;
        scale.x = fullWidth * percent;
        healthBarFill.localScale = scale;
    }
}