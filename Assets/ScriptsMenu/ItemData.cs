using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Основное")]
    public string itemName = "Новый предмет";
    public Sprite icon;

    [Header("Описание")]
    [TextArea] public string description = "Описание предмета...";
}