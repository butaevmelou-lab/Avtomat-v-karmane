using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    [Header("Статистика игрока")]
    public float playTime = 0f;
    public int goldEarned = 0;
    public int enemiesKilled = 0;
    public string characterName = "Игрок";
    public string locationName = "Локация 1";

    [Header("Состояние игры")]
    public bool isGameActive = false;

    [Header("Оружие игрока")]
    public List<PlayerWeapon> playerWeapons = new List<PlayerWeapon>();

    [Header("Баффы игрока")]
    public List<PlayerBuff> playerBuffs = new List<PlayerBuff>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetData()
    {
        playTime = 0f;
        goldEarned = 0;
        enemiesKilled = 0;
        playerWeapons.Clear();
        playerBuffs.Clear();
        isGameActive = false;
    }

    // ---------- ОРУЖИЕ ----------
    public void AddWeapon(WeaponData weapon)
    {
        if (weapon == null) return;

        foreach (var w in playerWeapons)
            if (w.data == weapon) return;

        playerWeapons.Add(new PlayerWeapon
        {
            data = weapon,
            upgradeLevel = 0,
            obtainedTime = playTime
        });
    }

    public void UpgradeWeapon(WeaponData weapon)
    {
        foreach (var w in playerWeapons)
        {
            if (w.data == weapon)
            {
                if (w.upgradeLevel < weapon.maxUpgradeLevel)
                    w.upgradeLevel++;
                return;
            }
        }
    }

    public PlayerWeapon GetWeapon(WeaponData weapon)
    {
        foreach (var w in playerWeapons)
            if (w.data == weapon) return w;
        return null;
    }

    // ---------- БАФФЫ ----------
    public void AddBuff(BuffData buff)
    {
        if (buff == null) return;

        foreach (var b in playerBuffs)
            if (b.data == buff) return;

        PlayerBuff newBuff = new PlayerBuff
        {
            data = buff,
            level = 0,
            obtainedTime = playTime
        };
        playerBuffs.Add(newBuff);

        ApplyBuffEffect(newBuff);
    }

    public void UpgradeBuff(BuffData buff)
    {
        foreach (var b in playerBuffs)
        {
            if (b.data == buff)
            {
                if (b.level < buff.maxLevel)
                {
                    b.level++;
                    ApplyBuffEffect(b);
                }
                return;
            }
        }
    }

    public PlayerBuff GetBuff(BuffData buff)
    {
        foreach (var b in playerBuffs)
            if (b.data == buff) return b;
        return null;
    }

    // Применение эффекта баффа
    private void ApplyBuffEffect(PlayerBuff buff)
    {
        if (buff.data.mechanicType == "Health")
        {
            float delta = buff.DeltaValue;
            if (PlayerHealth.Instance != null)
                PlayerHealth.Instance.IncreaseMaxHealth(delta);
        }
        // Здесь позже добавим другие типы (Damage, Speed и т.д.)
    }
}