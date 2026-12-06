using UnityEngine;

[CreateAssetMenu(fileName = "NewBuff", menuName = "Game/Buff Data")]
public class BuffData : ScriptableObject
{
    [Header("Основное")]
    public string buffName = "Скорость";
    public Sprite icon;
    public Color iconColor = Color.white;

    [Header("Уровни")]
    public int maxLevel = 5;

    [Header("Механика")]
    public string mechanicType = "Speed";
    [TextArea] public string description = "+10% скорости за уровень";

    [Header("Значения по уровням")]
    public float[] valuesPerLevel = new float[] { 10f, 20f, 30f, 40f, 50f };

    public float GetValueAtLevel(int level)
    {
        if (valuesPerLevel == null || valuesPerLevel.Length == 0) return 0f;
        int index = Mathf.Clamp(level, 0, valuesPerLevel.Length - 1);
        return valuesPerLevel[index];
    }
}