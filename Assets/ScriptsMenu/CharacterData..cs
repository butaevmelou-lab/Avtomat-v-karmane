using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Game/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Основное")]
    public string characterName;
    [TextArea] public string description;
    public GameObject prefab;

    [Header("Иконка в меню")]
    public Sprite menuIcon;          // иконка на кнопке
    public Sprite normalStateSprite; // подложка обычная
    public Sprite selectedStateSprite; // подложка выбранная

    [Header("Панель информации")]
    public Sprite fullCharacterSprite;   // большая картинка персонажа
    public Sprite weaponSprite;          // картинка оружия

    [Header("Заблокирован")]
    public bool isUnlocked = false;
    public Sprite lockedSilhouetteSprite; // силуэт для заблокированного
    [TextArea] public string unlockDescription; // как разблокировать
}