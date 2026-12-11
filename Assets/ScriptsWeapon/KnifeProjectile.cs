using UnityEngine;

public class KnifeProjectile : MonoBehaviour
{
    public int damage = 10;
    public float speed = 10f;
    public float lifetime = 2f; // Кинжал исчезнет через 2 секунды

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

        void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        // Проверяем, не попали ли мы в сундук
        BreakableObject chest = other.GetComponent<BreakableObject>();
        if (chest != null)
        {
            chest.Break(); // Ломаем сундук
            Destroy(gameObject); // Уничтожаем кинжал
            return;
        }

        // Твоя старая проверка на врага...
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}