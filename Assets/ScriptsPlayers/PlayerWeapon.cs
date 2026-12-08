using UnityEngine;

[System.Serializable]
public class PlayerWeapon
{
    public WeaponData data;
    public int upgradeLevel = 0;
    public float obtainedTime = 0f;

    public int CurrentDamage => data.baseDamage + upgradeLevel * 2;
}