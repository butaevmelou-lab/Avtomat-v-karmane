using UnityEngine;

public class PlayerRegen : MonoBehaviour
{
    [Header("Настройки")]
    public float healInterval = 1f; // Как часто лечить (раз в секунду)

    private float timer = 0f;

    void Update()
    {
        if (PlayerHealth.Instance == null || GameDataManager.Instance == null) return;

        timer += Time.deltaTime;

        if (timer >= healInterval)
        {
            timer = 0f;
            ApplyRegen();
        }
    }

    void ApplyRegen()
    {
        float totalHeal = 0f;

        // Ищем все баффы с механикой Regen
        foreach (var buff in GameDataManager.Instance.playerBuffs)
        {
            if (buff.data.mechanicType == "Regen")
            {
                // Суммируем лечение со всех уровней регена
                totalHeal += buff.CurrentValue;
            }
        }

        // Если есть лечение — применяем
        if (totalHeal > 0f)
        {
            PlayerHealth.Instance.Heal(totalHeal);
        }
    }
}