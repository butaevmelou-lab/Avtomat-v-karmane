using UnityEngine;

public class PlayerController1 : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("Настройки скорости")]
    public float baseSpeed = 5f; // Базовая скорость (ваша старая speed)
    private float currentSpeed;  // Текущая скорость с учетом баффов

    [Header("Оружия")]
    public Transform weaponTransform; // Перетащите сюда префаб когтей

    // Переменные для запоминания направления
    private float lastMoveX = 0f;
    private float lastMoveY = -1f; // По умолчанию смотрит вниз

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentSpeed = baseSpeed;
    }

    void Update()
    {
        // 1. Пересчитываем скорость (с учетом баффов)
        CalculateSpeed();

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // 2. Движение (используем currentSpeed вместо baseSpeed)
        rb.linearVelocity = new Vector2(moveX * currentSpeed, moveY * currentSpeed);

        // 3. Передаем текущее движение для анимации ходьбы
        animator.SetFloat("MoveX", moveX);
        animator.SetFloat("MoveY", moveY);

        // 4. Проверка: идет герой или стоит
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

        // 5. Передаем последнее направление для состояния Покоя (Idle)
        animator.SetFloat("LastX", lastMoveX);
        animator.SetFloat("LastY", lastMoveY);


        // Если идем вправо
        if (moveX > 0)
        {
            weaponTransform.localScale = new Vector3(1, 1, 1); // Смотрим вправо
            weaponTransform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        // Если идем влево
        else if (moveX < 0)
        {
            weaponTransform.localScale = new Vector3(-1, 1, 1); // Отражаем по X (смотрим влево)
            weaponTransform.localRotation = Quaternion.Euler(0, 0, 0);
        }

        // Если у вас TOP-DOWN (вид сверху) и нужно крутить на 360 градусов:
        /*
        if (moveX != 0 || moveY != 0) {
            float angle = Mathf.Atan2(moveY, moveX) * Mathf.Rad2Deg;
            weaponTransform.rotation = Quaternion.Euler(0, 0, angle);
        }
        */
    }

    // Метод для расчета скорости с учетом баффов
    void CalculateSpeed()
    {
        float speedBonusPercent = 0f;

        // Ищем баффы скорости в GameDataManager
        if (GameDataManager.Instance != null)
        {
            foreach (var buff in GameDataManager.Instance.playerBuffs)
            {
                if (buff.data.mechanicType == "Speed")
                {
                    speedBonusPercent += buff.CurrentValue;
                }
            }
        }

        // Применяем бонус. Если баффов нет, бонус = 0, и скорость = baseSpeed
        currentSpeed = baseSpeed * (1f + speedBonusPercent / 100f);
    }


}