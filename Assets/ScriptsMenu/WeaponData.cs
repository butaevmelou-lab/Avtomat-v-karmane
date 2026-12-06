using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Основное")]
    public string weaponName = "Пистолет";
    public Sprite icon;
    public GameObject weaponPrefab;

    [Header("Характеристики")]
    public int baseDamage = 10;
    public int maxUpgradeLevel = 5;

    [Header("Механика")]
    [TextArea] public string description = "Обычный пистолет. Стреляет одиночными.";
    public string mechanicType = "Single Shot";
}