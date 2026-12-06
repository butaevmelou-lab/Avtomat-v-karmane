using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public GameObject loadingScreen;
    public Slider progressBar;
    public float minLoadingTime = 1.5f;

    public void StartGame()
    {
        if (CharacterSelection.Instance == null || !CharacterSelection.Instance.CanStartGame) return;

        // Берем имя сцены из выбранной локации
        string sceneToLoad = CharacterSelection.Instance.locations[CharacterSelection.Instance.SelectedLocationIndex].sceneName;
        StartCoroutine(LoadGameAsync(sceneToLoad));
    }

    IEnumerator LoadGameAsync(string sceneName)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);
        if (progressBar != null) progressBar.value = 0f;

        float startTime = Time.time;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f || Time.time - startTime < minLoadingTime)
        {
            float displayProgress = Mathf.Min(Mathf.Clamp01(operation.progress / 0.9f), Mathf.Clamp01((Time.time - startTime) / minLoadingTime));
            if (progressBar != null) progressBar.value = displayProgress;
            yield return null;
        }

        if (progressBar != null) progressBar.value = 1f;
        yield return new WaitForSeconds(0.2f);
        operation.allowSceneActivation = true;
    }
}