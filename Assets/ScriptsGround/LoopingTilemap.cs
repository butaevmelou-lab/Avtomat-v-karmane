using UnityEngine;
using UnityEngine.Tilemaps;

public class LoopingTilemaps : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public Tilemap[] tilemaps;   // Все Tilemap, которые нужно двигать

    [Header("Настройки")]
    public float mapWorldWidth = 100f;
    public float mapWorldHeight = 100f;
    public bool loopHorizontally = true;
    public bool loopVertically = false;

    private Vector3 worldOffset = Vector3.zero;   // Накопленный сдвиг

    void Update()
    {
        if (player == null || tilemaps == null || tilemaps.Length == 0) return;

        Vector3 playerPos = player.position;
        Vector3 shift = Vector3.zero;

        if (loopHorizontally)
        {
            float offsetX = playerPos.x - worldOffset.x;
            if (offsetX > mapWorldWidth / 2f)
                shift.x = mapWorldWidth;
            else if (offsetX < -mapWorldWidth / 2f)
                shift.x = -mapWorldWidth;
        }

        if (loopVertically)
        {
            float offsetY = playerPos.y - worldOffset.y;
            if (offsetY > mapWorldHeight / 2f)
                shift.y = mapWorldHeight;
            else if (offsetY < -mapWorldHeight / 2f)
                shift.y = -mapWorldHeight;
        }

        if (shift != Vector3.zero)
        {
            worldOffset += shift;
            foreach (var tm in tilemaps)
                tm.transform.position += shift;
        }
    }
}