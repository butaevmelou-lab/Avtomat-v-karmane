using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseSlotUI : MonoBehaviour
{
    public Image itemIcon;
    public TextMeshProUGUI levelText; // <-- ТЕПЕРЬ ТЕКСТ

    public void SetupWeapon(PlayerWeapon weapon)
    {
        if (weapon == null || weapon.data == null) return;
        itemIcon.sprite = weapon.data.icon;
        itemIcon.enabled = (weapon.data.icon != null);
        levelText.text = (weapon.upgradeLevel + 1).ToString(); // +1, чтобы начиналось с 1
    }

    public void SetupBuff(PlayerBuff buff)
    {
        if (buff == null || buff.data == null) return;
        itemIcon.sprite = buff.data.icon;
        itemIcon.enabled = (buff.data.icon != null);
        levelText.text = (buff.level + 1).ToString();
    }
}