using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    [Header("Здоровье")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Получение урона (с учетом брони)
    public void TakeDamage(float damage)
    {
        // 1. Считаем процент брони
        float armorPercent = 0f;
        if (GameDataManager.Instance != null)
        {
            foreach (var buff in GameDataManager.Instance.playerBuffs)
            {
                if (buff.data.mechanicType == "Armor")
                {
                    armorPercent += buff.CurrentValue;
                }
            }
        }

        // 2. Ограничиваем броню (чтобы урон не стал отрицательным)
        armorPercent = Mathf.Clamp(armorPercent, 0f, 80f); // Максимум 80% снижения урона

        // 3. Вычисляем итоговый урон
        float finalDamage = damage * (1f - armorPercent / 100f);

        // 4. Применяем урон
        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    // Лечение
    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    // Увеличение максимального здоровья
    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount;
    }

    void Die()
    {
        Debug.Log("Игрок умер!");
        if (GameOverManager.Instance != null)
            GameOverManager.Instance.ShowGameOver();
    }
}