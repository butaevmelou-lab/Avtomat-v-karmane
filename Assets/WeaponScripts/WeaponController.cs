using UnityEngine;
using System.Collections;

public class WeaponController : MonoBehaviour
{
    [Header("Настройки")]
    public float attackCooldown = 0.5f; // Время между ударами
    public float baseDamage = 10f;      // Базовый урон
    public float damageMultiplier = 1f; // Множитель для прокачки

    private float nextAttackTime = 0f;
    private Animator anim;
    private Collider2D hitCollider;
    private bool isAttacking = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        hitCollider = GetComponent<Collider2D>();
        hitCollider.enabled = false; // Выключаем хитбокс в покое
    }

    void Update()
    {
        // Автоматическая атака, если игрок жив и кулдаун прошел
        if (Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        isAttacking = true;

        // Запускаем анимацию
        if (anim != null) anim.SetTrigger("Attack");

        // Включаем коллайдер (наносим урон) и выключаем через 0.2 секунды
        StartCoroutine(EnableHitbox());
    }

    IEnumerator EnableHitbox()
    {
        hitCollider.enabled = true;
        yield return new WaitForSeconds(0.15f); // Время, сколько активен хитбокс
        hitCollider.enabled = false;
        isAttacking = false;
    }

    // Срабатывает, когда хитбокс касается врага
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Наносим урон
            float finalDamage = baseDamage * damageMultiplier;

            // Если у врага есть скрипт здоровья, вызываем урон
            // other.GetComponent<EnemyHealth>()?.TakeDamage(finalDamage);

            Debug.Log($"Попали по врагу! Урон: {finalDamage}");
        }
    }

    // Метод для прокачки
    public void UpgradeDamage(float addMultiplier)
    {
        damageMultiplier += addMultiplier;
        Debug.Log($"Оружие улучшено! Текущий множитель: {damageMultiplier}");
    }
}