using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Основное")]
    public string characterName;
    [TextArea] public string description;
    public GameObject prefab;
    public WeaponData startingWeapon; // <-- ДОБАВЛЕНО: Стартовое оружие

    [Header("Иконка в меню")]
    public Sprite menuIcon;
    public Sprite normalStateSprite;
    public Sprite selectedStateSprite;

    [Header("Панель информации")]
    public Sprite fullCharacterSprite;
    public Sprite weaponSprite;

    [Header("Заблокирован")]
    public bool isUnlocked = false;
    public Sprite lockedSilhouetteSprite;
    [TextArea] public string unlockDescription;
}