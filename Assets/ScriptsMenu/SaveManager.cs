using UnityEngine;

public static class SaveManager
{
    private const string COINS_KEY = "TotalCoins";

    // Получить общее количество монет
    public static int GetTotalCoins()
    {
        return PlayerPrefs.GetInt(COINS_KEY, 0);
    }

    // Добавить монеты к общему счету и сохранить
    public static void AddCoins(int amount)
    {
        int current = GetTotalCoins();
        PlayerPrefs.SetInt(COINS_KEY, current + amount);
        PlayerPrefs.Save(); // Принудительно сохраняем на диск
    }

    // Сбросить монеты (для тестов)
    public static void ResetCoins()
    {
        PlayerPrefs.SetInt(COINS_KEY, 0);
        PlayerPrefs.Save();
    }
}