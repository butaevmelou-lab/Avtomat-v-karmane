using UnityEngine;

public class KnifeWeapon : MonoBehaviour
{
    [Header("Настройки оружия")]
    public WeaponData knifeData;
    public GameObject knifePrefab;
    public float fireRate = 1.2f;

    private float nextFireTime = 0f;
    private Vector2 lastMoveDirection = Vector2.down;

    void Update()
    {
        if (GameDataManager.Instance == null) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        if (moveX != 0 || moveY != 0)
        {
            lastMoveDirection = new Vector2(moveX, moveY).normalized;
        }

        PlayerWeapon currentKnife = GameDataManager.Instance.GetWeapon(knifeData);
        if (currentKnife == null) return;

        if (Time.time >= nextFireTime)
        {
            Shoot(currentKnife);
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot(PlayerWeapon weapon)
    {
        int level = weapon.upgradeLevel;
        int knifeCount = 1;
        float damageMultiplier = 1f;

        switch (level)
        {
            case 0: knifeCount = 1; break;
            case 1: knifeCount = 2; break;
            case 2: knifeCount = 2; damageMultiplier = 1.1f; break;
            case 3: knifeCount = 3; damageMultiplier = 1.1f; break;
            case 4: knifeCount = 3; damageMultiplier = 1.2f; break;
        }

        float spreadAngle = 15f;
        float startAngle = -(spreadAngle * (knifeCount - 1)) / 2f;

        for (int i = 0; i < knifeCount; i++)
        {
            float currentAngle = startAngle + (spreadAngle * i);
            Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);
            Vector3 shootDirection = rotation * lastMoveDirection;

            // Спавним кинжал
            GameObject knife = Instantiate(knifePrefab, transform.position, Quaternion.identity);

            KnifeProjectile proj = knife.GetComponent<KnifeProjectile>();
            if (proj != null)
            {
                proj.damage = Mathf.RoundToInt(weapon.CurrentDamage * damageMultiplier);
            }

            // 1. ПОВОРАЧИВАЕМ СПРАЙТ
            float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
            knife.transform.rotation = Quaternion.Euler(0, 0, angle);

            // 2. СОХРАНЯЕМ ТВОЙ МАСШТАБ 0.3!
            // Вместо Vector3.one ставим твой масштаб. 
            // Если летим влево (x < 0), отражаем по Y, чтобы кинжал не был вверх ногами
            if (shootDirection.x < 0)
                knife.transform.localScale = new Vector3(0.3f, -0.3f, 0.3f);
            else
                knife.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

            // 3. ЗАДАЕМ СКОРОСТЬ ЧЕРЕЗ RIGIDBODY
            Rigidbody2D rb = knife.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Умножаем вектор направления на скорость. 
                // Это самый надежный способ, он не зависит от поворота объекта.
                rb.linearVelocity = new Vector2(shootDirection.x * proj.speed, shootDirection.y * proj.speed);
            }
        }
    }
}