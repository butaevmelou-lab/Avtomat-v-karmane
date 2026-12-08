using UnityEngine;

public class HealthBarFollower : MonoBehaviour
{
    public Transform target;        // Игрок
    public Vector3 offset = new Vector3(0, 1.5f, 0); // Смещение над игроком
    public Camera mainCamera;

    void LateUpdate()
    {
        if (target == null || mainCamera == null) return;

        // Переводим позицию игрока в экранные координаты
        Vector3 screenPos = mainCamera.WorldToScreenPoint(target.position + offset);

        // Ставим Canvas в эту точку (если Canvas в режиме Screen Space Overlay)
        transform.position = screenPos;
    }
}