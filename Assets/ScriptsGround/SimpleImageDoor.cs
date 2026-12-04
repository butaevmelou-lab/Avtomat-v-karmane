using UnityEngine;

public class SimpleImageDoor : MonoBehaviour
{
    // Сюда перетащите картинку открытой двери из папки Project
    public Sprite openDoorSprite;

    // Время, на которое дверь открывается (в секундах)
    public float openTime = 3f;

    private SpriteRenderer spriteRenderer;
    private Sprite closedDoorSprite; // Запоминаем, как выглядела закрытая дверь
    private Collider2D doorCollider;
    private bool isOpen = false;

    void Start()
    {
        // Получаем компоненты
        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();

        // Запоминаем изначальный спрайт (закрытую дверь)
        closedDoorSprite = spriteRenderer.sprite;
    }

    // Когда игрок заходит в зону
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isOpen)
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        isOpen = true;

        // Меняем картинку на открытую
        spriteRenderer.sprite = openDoorSprite;

        // Отключаем коллайдер, чтобы можно было пройти
        if (doorCollider != null) doorCollider.enabled = false;

        // Запускаем таймер (корутину) на закрытие
        Invoke("CloseDoor", openTime);
    }

    void CloseDoor()
    {
        // Возвращаем закрытую картинку
        spriteRenderer.sprite = closedDoorSprite;

        // Включаем коллайдер обратно
        if (doorCollider != null) doorCollider.enabled = true;

        isOpen = false;
    }
}