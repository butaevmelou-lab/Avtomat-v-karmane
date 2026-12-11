using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Здоровье")]
    public int maxHealth = 30;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"Враг получил {damage} урона. Осталось: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (GameDataManager.Instance != null)
            GameDataManager.Instance.enemiesKilled++;

        // Выкидываем опыт
        ExpDropper expDropper = GetComponent<ExpDropper>();
        if (expDropper != null)
            expDropper.DropExp();

        Destroy(gameObject);
    }
}