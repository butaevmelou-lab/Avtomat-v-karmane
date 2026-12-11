using UnityEngine;

public class ExpPickup : MonoBehaviour
{
    [Header("Данные опыта")]
    public ExpData expData;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Даем опыт через ExperienceManager
        if (ExperienceManager.Instance != null && expData != null)
        {
            ExperienceManager.Instance.AddXP(expData.expAmount);
        }

        // Уничтожаем кристалл
        Destroy(gameObject);
    }
}