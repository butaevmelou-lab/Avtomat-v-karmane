using UnityEngine;

[CreateAssetMenu(fileName = "LocationData", menuName = "Game/Location Data")]
public class LocationData : ScriptableObject
{
    [Header("Основное")]
    public string locationName;
    [TextArea] public string description;

    [Header("Сцена")]
    public string sceneName; // Точное имя сцены для загрузки (например, "ForestScene")

    [Header("UI")]
    public Sprite menuIcon;          // Иконка локации на кнопке
    public Sprite backgroundSprite;  // Большая картинка для панели

    [Header("Заблокирована")]
    public bool isUnlocked = true;
    public string unlockDescription;
}