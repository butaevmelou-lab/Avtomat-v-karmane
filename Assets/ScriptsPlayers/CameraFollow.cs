using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Сюда мы перетащим нашего игрока
    public float smoothSpeed = 0.125f; // Плавность движения камеры
    public Vector3 offset; // Смещение камеры относительно игрока (обычно Z = -10)

    void LateUpdate()
    {
        // Если цель (игрок) не назначена, камера не двигается
        if (target == null) return;

        // Вычисляем позицию, где должна быть камера
        Vector3 desiredPosition = target.position + offset;

        // Плавно интерполируем (сглаживаем) движение от текущей позиции к желаемой
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Применяем новую позицию
        transform.position = smoothedPosition;
    }
}