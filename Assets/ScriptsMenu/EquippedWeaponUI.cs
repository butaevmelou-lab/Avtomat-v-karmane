using UnityEngine;
using UnityEngine.UI;

public class EquippedWeaponUI : MonoBehaviour
{
    [Header("Контейнеры")]
    public Transform weaponContainer;    // Контейнер для иконок оружия
    public Transform buffContainer;      // Контейнер для иконок баффов

    [Header("Префабы")]
    public GameObject iconPrefab;        // Префаб иконки (UI -> Image)

    private int lastWeaponCount = -1;
    private int lastBuffCount = -1;

    void Update()
    {
        if (GameDataManager.Instance == null) return;

        // Если количество оружия изменилось
        if (GameDataManager.Instance.playerWeapons.Count != lastWeaponCount)
        {
            UpdateWeaponIcons();
            lastWeaponCount = GameDataManager.Instance.playerWeapons.Count;
        }

        // Если количество баффов изменилось
        if (GameDataManager.Instance.playerBuffs.Count != lastBuffCount)
        {
            UpdateBuffIcons();
            lastBuffCount = GameDataManager.Instance.playerBuffs.Count;
        }
    }

    void UpdateWeaponIcons()
    {
        foreach (Transform child in weaponContainer)
            Destroy(child.gameObject);

        foreach (var weapon in GameDataManager.Instance.playerWeapons)
        {
            if (weapon.data != null && weapon.data.icon != null)
            {
                GameObject obj = Instantiate(iconPrefab, weaponContainer);
                obj.GetComponent<Image>().sprite = weapon.data.icon;

                // Принудительно задаем размер
                RectTransform rt = obj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.sizeDelta = new Vector2(40, 40); // 40 на 40 пикселей
                    rt.localScale = Vector3.one;
                }
            }
        }
    }

    void UpdateBuffIcons()
    {
        foreach (Transform child in buffContainer)
            Destroy(child.gameObject);

        foreach (var buff in GameDataManager.Instance.playerBuffs)
        {
            if (buff.data != null && buff.data.icon != null)
            {
                GameObject obj = Instantiate(iconPrefab, buffContainer);
                obj.GetComponent<Image>().sprite = buff.data.icon;

                // Принудительно задаем размер
                RectTransform rt = obj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.sizeDelta = new Vector2(40, 40); // 40 на 40 пикселей
                    rt.localScale = Vector3.one;
                }
            }
        }
    }

}