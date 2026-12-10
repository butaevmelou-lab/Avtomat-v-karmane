using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanelManager : MonoBehaviour
{
    [Header("Элементы окна")]
    public Image itemIcon;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescText;

    void Start()
    {
        // Прячем панель при старте игры
        gameObject.SetActive(false);
    }

    public void ShowInfo(string name, string description, Sprite icon)
    {
        gameObject.SetActive(true);

        if (itemNameText != null) itemNameText.text = name;
        if (itemDescText != null) itemDescText.text = description;

        if (itemIcon != null)
        {
            itemIcon.sprite = icon;
            itemIcon.enabled = (icon != null);
        }
    }

    // Метод для кнопки "Назад", чтобы скрыть панель
    public void HidePanel()
    {
        gameObject.SetActive(false);
    }
}