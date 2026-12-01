using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public float speed = 5f;

    // Переменные для запоминания направления
    private float lastMoveX = 0f;
    private float lastMoveY = -1f; // По умолчанию смотрит вниз

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // 1. Движение (фикс скольжения вниз)
        rb.linearVelocity = new Vector2(moveX * speed, moveY * speed);

        // 2. Передаем текущее движение для анимации ходьбы
        animator.SetFloat("MoveX", moveX);
        animator.SetFloat("MoveY", moveY);

        // 3. Проверка: идет герой или стоит
        if (moveX != 0 || moveY != 0)
        {
            animator.SetBool("IsWalking", true);

            // Запоминаем последнее направление движения
            lastMoveX = moveX;
            lastMoveY = moveY;
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }

        // 4. Передаем последнее направление для состояния Покоя (Idle)
        animator.SetFloat("LastX", lastMoveX);
        animator.SetFloat("LastY", lastMoveY);

        // 5. Отражение спрайта (если у вас есть анимации влево/вправо, это можно отключить)
       
    }
}