using UnityEngine;

[System.Serializable]
public class PlayerBuff
{
    public BuffData data;
    public int level = 0;
    public float obtainedTime = 0f;

    public float CurrentValue => data != null ? data.GetValueAtLevel(level) : 0f;
    public float PreviousValue => data != null && level > 0 ? data.GetValueAtLevel(level - 1) : 0f;
    public float DeltaValue => CurrentValue - PreviousValue;
}