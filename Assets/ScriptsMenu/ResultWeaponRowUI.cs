using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultWeaponRowUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI timeText;

    public void Setup(PlayerWeapon weapon)
    {
        if (weapon == null || weapon.data == null) return;

        if (icon != null)
        {
            icon.sprite = weapon.data.icon;
            icon.enabled = weapon.data.icon != null;
        }

        nameText.text = weapon.data.weaponName;
        levelText.text = weapon.upgradeLevel.ToString();
        damageText.text = weapon.CurrentDamage.ToString();

        // Переводим время получения в формат ММ:СС
        int mins = Mathf.FloorToInt(weapon.obtainedTime / 60f);
        int secs = Mathf.FloorToInt(weapon.obtainedTime % 60f);
        timeText.text = $"{mins:00}:{secs:00}";
    }
}