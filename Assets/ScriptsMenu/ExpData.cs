using UnityEngine;

[CreateAssetMenu(fileName = "NewExp", menuName = "Game/Exp Data")]
public class ExpData : ScriptableObject
{
    [Header("Основное")]
    public string expName = "Малый опыт";
    public Sprite icon;

    [Header("Характеристики")]
    public int expAmount = 5; // Сколько опыта дает
}