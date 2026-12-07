using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    private System.Action onClickAction;

    public void Setup(Sprite iconSprite, string title, string description, System.Action onSelected)
    {
        if (icon != null)
        {
            icon.sprite = iconSprite;
            icon.enabled = iconSprite != null;
        }

        if (nameText != null)
            nameText.text = title;

        if (descriptionText != null)
            descriptionText.text = description;

        onClickAction = onSelected;

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => onClickAction?.Invoke());
        }
    }
}