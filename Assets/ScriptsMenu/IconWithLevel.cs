using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IconWithLevel : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI levelText;

    public void Setup(Sprite sprite, int level)
    {
        icon.sprite = sprite;
        levelText.text = level.ToString();
    }
}