using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveSpeed = 3f;       // Скорость врага
    public float damage = 10f;         // Урон игроку
    public float damageCooldown = 1f;  // Как часто бьет (1 удар в секунду)

    private Transform player;
    private float nextDamageTime = 0f;
    private bool isTouchingPlayer = false;

    void Start()
    {
        // Ищем игрока на сцене
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // 1. Движение к игроку
        // Направление от врага к игроку
        Vector3 direction = (player.position - transform.position).normalized;

        // Двигаем врага (не забываем про Z, чтобы он не ушел вглубь)
        transform.position += new Vector3(direction.x, direction.y, 0) * moveSpeed * Time.deltaTime;

        // (Опционально) Поворот врага в сторону движения
        if (direction.x < 0) transform.localScale = new Vector3(-1, 1, 1);
        else if (direction.x > 0) transform.localScale = new Vector3(1, 1, 1);
    }

    // 2. Проверка касания игрока
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                // Наносим урон игроку
                // Здесь предполагается, что у вас есть скрипт PlayerHealth на игроке
                // collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);

                Debug.Log($"Враг укусил игрока на {damage} урона!");
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}