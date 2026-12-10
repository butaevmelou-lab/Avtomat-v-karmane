using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    [Header("Тексты слева")]
    public TextMeshProUGUI locationInfoText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI killsText;

    [Header("Список оружия (слева)")]
    public Transform weaponListContainer;
    public GameObject weaponRowPrefab;

    [Header("Справа")]
    public Image characterIcon;              // <-- НОВОЕ ПОЛЕ (Картинка персонажа)
    public TextMeshProUGUI characterNameText;
    public Transform weaponIconsContainer;
    public Transform buffIconsContainer;
    public GameObject iconPrefab;

    void OnEnable()
    {
        UpdateResults();
    }

    public void UpdateResults()
    {
        if (GameDataManager.Instance == null) return;
        var data = GameDataManager.Instance;

        // --- ЛЕВАЯ КОЛОНКА ---
        if (locationInfoText != null)
            locationInfoText.text = $"{data.locationName}";

        int minutes = Mathf.FloorToInt(data.playTime / 60f);
        int seconds = Mathf.FloorToInt(data.playTime % 60f);
        timeText.text = $"{minutes:00}:{seconds:00}";

        goldText.text = data.goldEarned.ToString();

        int playerLevel = ExperienceManager.Instance != null ? ExperienceManager.Instance.currentLevel : 1;
        levelText.text = playerLevel.ToString();

        killsText.text = data.enemiesKilled.ToString();

        // Список оружия (слева)
        foreach (Transform child in weaponListContainer) Destroy(child.gameObject);
        foreach (var w in data.playerWeapons)
        {
            GameObject row = Instantiate(weaponRowPrefab, weaponListContainer);
            row.GetComponent<ResultWeaponRowUI>().Setup(w);
        }

        // --- ПРАВАЯ КОЛОНКА ---

        // 1. Имя персонажа
        if (characterNameText != null)
            characterNameText.text = data.characterName;

        // 2. Картинка персонажа
        if (characterIcon != null)
        {
            if (data.characterIcon != null)
            {
                characterIcon.sprite = data.characterIcon;
                characterIcon.enabled = true;
            }
            else
            {
                characterIcon.enabled = false; // Если картинки нет, скрываем
            }
        }

        // 3. Иконки оружия и баффов
        foreach (Transform child in weaponIconsContainer) Destroy(child.gameObject);
        foreach (Transform child in buffIconsContainer) Destroy(child.gameObject);

        foreach (var w in data.playerWeapons)
        {
            if (w.data != null && w.data.icon != null)
            {
                GameObject obj = Instantiate(iconPrefab, weaponIconsContainer);
                obj.GetComponent<IconWithLevel>().Setup(w.data.icon, w.upgradeLevel);
            }
        }

        foreach (var b in data.playerBuffs)
        {
            if (b.data != null && b.data.icon != null)
            {
                GameObject obj = Instantiate(iconPrefab, buffIconsContainer);
                obj.GetComponent<IconWithLevel>().Setup(b.data.icon, b.level);
            }
        }
    }
}