using UnityEngine;
using System.Collections;

public class DoorSwap : MonoBehaviour
{
    [Header("Перетащите сюда компоненты ДВЕРИ")]
    public SpriteRenderer doorSprite; // Сюда тащим компонент Sprite Renderer с объекта двери
    public Collider2D doorCollider;   // Сюда тащим компонент Box Collider 2D с объекта двери
    public Sprite openDoorSprite;     // Сюда тащим картинку ОТКРЫТОЙ двери из папки Project

    [Header("Настройки")]
    public float closeDelay = 2f;     // Через сколько секунд закроется, когда игрок уйдет

    private Sprite closedDoorSprite;
    private bool isOpen = false;
    private Coroutine closeCoroutine;

    void Start()
    {
        // Запоминаем картинку закрытой двери при старте
        if (doorSprite != null)
        {
            closedDoorSprite = doorSprite.sprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (closeCoroutine != null)
            {
                StopCoroutine(closeCoroutine);
                closeCoroutine = null;
            }

            if (!isOpen)
            {
                OpenDoor();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isOpen && closeCoroutine == null)
            {
                closeCoroutine = StartCoroutine(CloseDoorAfterDelay());
            }
        }
    }

    void OpenDoor()
    {
        isOpen = true;
        if (doorSprite != null) doorSprite.sprite = openDoorSprite; // Меняем картинку
        if (doorCollider != null) doorCollider.enabled = false;      // Выключаем стену
    }

    IEnumerator CloseDoorAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay); // Ждем N секунд

        isOpen = false;
        if (doorSprite != null) doorSprite.sprite = closedDoorSprite; // Возвращаем картинку
        if (doorCollider != null) doorCollider.enabled = true;        // Включаем стену

        closeCoroutine = null;
    }
}