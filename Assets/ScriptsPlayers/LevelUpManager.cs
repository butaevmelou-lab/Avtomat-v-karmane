using UnityEngine;
using System.Collections.Generic;

public class LevelUpManager : MonoBehaviour
{
    public static LevelUpManager Instance;

    [Header("UI")]
    public GameObject levelUpCanvas;
    public Transform cardsParent;
    public GameObject cardPrefab;

    [Header("Список всех возможных улучшений")]
    public WeaponData[] allWeapons;
    public BuffData[] allBuffs;

    private bool isChoosing = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (ExperienceManager.Instance != null)
            ExperienceManager.Instance.OnLevelUp += ShowLevelUp;
    }

    void OnDestroy()
    {
        if (ExperienceManager.Instance != null)
            ExperienceManager.Instance.OnLevelUp -= ShowLevelUp;
    }

    public void ShowLevelUp()
    {
        if (isChoosing) return;
        isChoosing = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        levelUpCanvas.SetActive(true);

        foreach (Transform child in cardsParent)
            Destroy(child.gameObject);

        List<System.Action> choices = new List<System.Action>();
        List<Sprite> icons = new List<Sprite>();
        List<string> titles = new List<string>();
        List<string> descriptions = new List<string>();

        // Списки для исключения повторов
        List<WeaponData> usedWeapons = new List<WeaponData>();
        List<BuffData> usedBuffs = new List<BuffData>();

        int attempts = 0;
        int maxAttempts = 50; // защита от бесконечного цикла

        while (choices.Count < 3 && attempts < maxAttempts)
        {
            attempts++;
            bool isWeapon = Random.value > 0.5f;

            if (isWeapon && allWeapons.Length > 0)
            {
                var w = allWeapons[Random.Range(0, allWeapons.Length)];

                // Пропускаем, если уже выбрали это оружие
                if (usedWeapons.Contains(w)) continue;
                usedWeapons.Add(w);

                bool alreadyOwned = false;
                if (GameDataManager.Instance != null)
                    alreadyOwned = GameDataManager.Instance.GetWeapon(w) != null;

                if (alreadyOwned)
                {
                    choices.Add(() => GameDataManager.Instance.UpgradeWeapon(w));
                    titles.Add(w.weaponName + " (Улучшение)");
                }
                else
                {
                    choices.Add(() => GameDataManager.Instance.AddWeapon(w));
                    titles.Add(w.weaponName);
                }
                icons.Add(w.icon);
                descriptions.Add(w.description);
            }
            else if (allBuffs.Length > 0)
            {
                var b = allBuffs[Random.Range(0, allBuffs.Length)];

                // Пропускаем, если уже выбрали этот бафф
                if (usedBuffs.Contains(b)) continue;
                usedBuffs.Add(b);

                bool alreadyOwned = false;
                if (GameDataManager.Instance != null)
                    alreadyOwned = GameDataManager.Instance.GetBuff(b) != null;

                if (alreadyOwned)
                {
                    choices.Add(() => GameDataManager.Instance.UpgradeBuff(b));
                    titles.Add(b.buffName + " (Улучшение)");
                }
                else
                {
                    choices.Add(() => GameDataManager.Instance.AddBuff(b));
                    titles.Add(b.buffName);
                }
                icons.Add(b.icon);
                descriptions.Add(b.description);
            }
        }

        for (int i = 0; i < choices.Count; i++)
        {
            GameObject card = Instantiate(cardPrefab, cardsParent);
            UpgradeCardUI cardUI = card.GetComponent<UpgradeCardUI>();

            int index = i;
            cardUI.Setup(icons[index], titles[index], descriptions[index], () =>
            {
                choices[index].Invoke();
                HideLevelUp();
            });
        }
    }

    public void HideLevelUp()
    {
        levelUpCanvas.SetActive(false);
        isChoosing = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}