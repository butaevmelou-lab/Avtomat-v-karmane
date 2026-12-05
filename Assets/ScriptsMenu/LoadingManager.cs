using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject loadingScreen;
    public Slider progressBar;

    [Header("Настройки")]
    public string gameSceneName = "GameScene";
    [Tooltip("Минимальное время показа экрана загрузки (сек)")]
    public float minLoadingTime = 1.5f;

    public void StartGame()
    {
        if (CharacterSelection.Instance == null || !CharacterSelection.Instance.CanStartGame)
        {
            Debug.LogWarning("Нельзя начать игру: не выбрана локация или персонаж!");
            return;
        }

        string sceneToLoad = CharacterSelection.Instance.locations[CharacterSelection.Instance.SelectedLocationIndex].sceneName;
        StartCoroutine(LoadGameAsync(sceneToLoad));
    }

    IEnumerator LoadGameAsync(string sceneName)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);
        if (progressBar != null) progressBar.value = 0f;

        float startTime = Time.time;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false; // не переключать сцену сразу

        // Крутим прогресс, пока не выполним два условия:
        // 1) сцена загружена (progress >= 0.9)
        // 2) прошло minLoadingTime секунд
        while (operation.progress < 0.9f || Time.time - startTime < minLoadingTime)
        {
            float loadProgress = Mathf.Clamp01(operation.progress / 0.9f);
            float timeProgress = Mathf.Clamp01((Time.time - startTime) / minLoadingTime);
            float displayProgress = Mathf.Min(loadProgress, timeProgress);

            if (progressBar != null) progressBar.value = displayProgress;

            yield return null;
        }

        // Финальный рывок до 100%
        if (progressBar != null) progressBar.value = 1f;
        yield return new WaitForSeconds(0.2f);

        operation.allowSceneActivation = true; // теперь переключаем сцену
    }
}