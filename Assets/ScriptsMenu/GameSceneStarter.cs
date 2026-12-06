using UnityEngine;

public class GameSceneStarter : MonoBehaviour
{
    void Start()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.playTime = 0f;
            GameDataManager.Instance.isGameActive = true;
        }
    }
}