using UnityEngine;
using UnityEngine.UI;

public class CollectionItemBtn : MonoBehaviour
{
    [Header("Данные предмета")]
    public WeaponData weaponData;
    public BuffData buffData;
    public ItemData itemData; // <-- НОВОЕ ПОЛЕ для простых предметов

    [Header("Настройки кнопки")]
    public Image iconImage;
    public InfoPanelManager infoPanel;

    void Start()
    {
        // Автоматически ставим иконку на кнопку при запуске
        if (weaponData != null && iconImage != null)
            iconImage.sprite = weaponData.icon;
        else if (buffData != null && iconImage != null)
            iconImage.sprite = buffData.icon;
        else if (itemData != null && iconImage != null) // <-- Проверка для предмета
            iconImage.sprite = itemData.icon;
    }

    // Вызывается по клику на кнопку
    public void OnClick()
    {
        if (infoPanel == null) return;

        if (weaponData != null)
            infoPanel.ShowInfo(weaponData.weaponName, weaponData.description, weaponData.icon);
        else if (buffData != null)
            infoPanel.ShowInfo(buffData.buffName, buffData.description, buffData.icon);
        else if (itemData != null) // <-- Показ простого предмета
            infoPanel.ShowInfo(itemData.itemName, itemData.description, itemData.icon);
    }
}