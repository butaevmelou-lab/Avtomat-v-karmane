using UnityEngine;

[System.Serializable]
public class PlayerBuff
{
    public BuffData data;
    public int level = 0;
    public float obtainedTime = 0f;

    public float CurrentValue => data != null ? data.GetValueAtLevel(level) : 0f;
}