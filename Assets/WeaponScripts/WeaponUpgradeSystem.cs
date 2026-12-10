using UnityEngine;

public class WeaponUpgradeSystem : MonoBehaviour
{
    public WeaponController claws;
    public int currentLevel = 1;

    public void LevelUp()
    {
        currentLevel++;

        switch (currentLevel)
        {
            case 2:
                claws.baseDamage += 5; // +5 к урону
                break;
            case 3:
                claws.attackCooldown = 0.3f; // Быстрее бьем
                break;
            case 4:
                claws.GetComponent<Collider2D>().transform.localScale *= 1.5f; // Больше радиус
                break;
            case 5:
                claws.baseDamage *= 2; // Двойной урон
                break;
        }
        Debug.Log($"Когти прокачаны до уровня {currentLevel}!");
    }
}