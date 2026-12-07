using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class XPBarUI : MonoBehaviour
{
    public Slider xpSlider;
    public TextMeshProUGUI levelText;

    void Update()
    {
        if (ExperienceManager.Instance == null) return;

        var xp = ExperienceManager.Instance;

        // Обновляем полоску (от 0 до 1)
        float fill = (float)xp.currentXP / xp.xpToNextLevel;
        xpSlider.value = Mathf.Clamp01(fill);

        // Обновляем текст уровня
        levelText.text = $"Ур. {xp.currentLevel}";
    }
}