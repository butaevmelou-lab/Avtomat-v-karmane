using UnityEngine;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    public TextMeshProUGUI totalCoinsText;

    void Start()
    {
        UpdateCoinsUI();
    }

    public void UpdateCoinsUI()
    {
        if (totalCoinsText != null)
        {
            int coins = SaveManager.GetTotalCoins();
            totalCoinsText.text = $"Монеты: {coins}";
        }
    }
}