using System;
using UnityEngine;

public class ExperienceManager : MonoBehaviour
{
    public static ExperienceManager Instance;

    [Header("Настройки опыта")]
    public int currentXP = 0;
    public int currentLevel = 1;
    public int xpToNextLevel = 10;   // Опыт, нужный для 2-го уровня
    public float xpMultiplier = 1.5f; // Насколько сложнее каждый следующий уровень

    // Событие: вызывается при повышении уровня
    public event Action OnLevelUp;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        // Проверка: не достигли ли мы нового уровня
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLevel++;

            // Увеличиваем требуемый опыт для следующего уровня
            xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);

            // Вызываем событие (на него подпишется окно выбора)
            OnLevelUp?.Invoke();
        }
    }

    // Для отладки: добавить опыт по нажатию клавиши (например, P)
    void Update()
    {
     #if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.P))
        {
            AddXP(5);
        }
     #endif
    }
}