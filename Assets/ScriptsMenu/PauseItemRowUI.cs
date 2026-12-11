using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseItemRowUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;

    // Для оружия
    public void SetupWeapon(PlayerWeapon weapon)
    {
        if (weapon == null || weapon.data == null) return;

        icon.sprite = weapon.data.icon;
        icon.enabled = (weapon.data.icon != null);

        nameText.text = weapon.data.weaponName;
        levelText.text = $"Ур. {weapon.upgradeLevel + 1}"; // +1, чтобы уровень начинался с 1
    }

    // Для баффа
    public void SetupBuff(PlayerBuff buff)
    {
        if (buff == null || buff.data == null) return;

        icon.sprite = buff.data.icon;
        icon.color = buff.data.iconColor;
        icon.enabled = (buff.data.icon != null);

        nameText.text = buff.data.buffName;
        levelText.text = $"{buff.level + 1}";
    }
}