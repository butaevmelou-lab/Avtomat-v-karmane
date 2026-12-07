using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Ссылки на тексты")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI killsText;
    public TextMeshProUGUI goldText;

    void Update()
    {
        if (GameDataManager.Instance == null) return;

        var data = GameDataManager.Instance;

        // 1. Время (формат ММ:СС)
        int minutes = Mathf.FloorToInt(data.playTime / 60f);
        int seconds = Mathf.FloorToInt(data.playTime % 60f);
        timeText.text = $"{minutes:00}:{seconds:00}";

        // 2. Убийства
        killsText.text = $"{data.enemiesKilled}";

        // 3. Золото
        goldText.text = $"{data.goldEarned}";
    }
}