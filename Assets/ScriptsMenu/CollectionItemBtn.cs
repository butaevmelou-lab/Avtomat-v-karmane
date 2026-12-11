using UnityEngine;
using UnityEngine.UI;

public class CollectionItemBtn : MonoBehaviour
{
    [Header("Данные предмета (заполняется из кода)")]
    public string itemName;
    public string itemDescription;
    public Sprite itemIcon;

    [Header("Настройки кнопки")]
    public Image iconImage;
    public InfoPanelManager infoPanel;

    void Start()
    {
        // Ставим иконку при запуске
        if (itemIcon != null && iconImage != null)
        {
            iconImage.sprite = itemIcon;
        }
    }

    // Вызывается по клику на кнопку
    public void OnClick()
    {
        if (infoPanel == null) return;

        infoPanel.ShowInfo(itemName, itemDescription, itemIcon);
    }
}