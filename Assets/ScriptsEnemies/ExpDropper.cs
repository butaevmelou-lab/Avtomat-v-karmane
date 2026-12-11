using UnityEngine;

public class ExpDropper : MonoBehaviour
{
    [Header("Префабы опыта")]
    public GameObject expSmallPrefab;
    public GameObject expMediumPrefab;
    public GameObject expLargePrefab;

    [Header("Шансы выпадения (в сумме 100%)")]
    [Range(0f, 100f)] public float smallChance = 60f;
    [Range(0f, 100f)] public float mediumChance = 30f;
    [Range(0f, 100f)] public float largeChance = 10f;

    public void DropExp()
    {
        float roll = Random.Range(0f, 100f);
        GameObject prefabToDrop = null;

        if (roll <= smallChance)
        {
            prefabToDrop = expSmallPrefab;
        }
        else if (roll <= smallChance + mediumChance)
        {
            prefabToDrop = expMediumPrefab;
        }
        else
        {
            prefabToDrop = expLargePrefab;
        }

        if (prefabToDrop != null)
        {
            // Спавним чуть выше врага
            Vector3 spawnPos = transform.position + new Vector3(0, 0.5f, 0);
            Instantiate(prefabToDrop, spawnPos, Quaternion.identity);
        }
    }
}