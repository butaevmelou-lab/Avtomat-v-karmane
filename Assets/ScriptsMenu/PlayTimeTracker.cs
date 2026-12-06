using UnityEngine;

public class PlayTimeTracker : MonoBehaviour
{
    void Update()
    {
        if (GameDataManager.Instance == null) return;
        if (!GameDataManager.Instance.isGameActive) return;
        if (Time.timeScale <= 0f) return;

        GameDataManager.Instance.playTime += Time.deltaTime;
    }
}