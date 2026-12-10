using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingManager : MonoBehaviour
{
    [Header("UI Элементы")]
    public GameObject loadingScreen;     // Панель загрузки
    public TMP_Text loadingText;         // Текст "Загрузка"

    [Header("Настройки")]
    public float minLoadingTime = 2f;    // Минимальное время загрузки

    public void StartGame()
    {
        if (CharacterSelection.Instance == null || !CharacterSelection.Instance.CanStartGame) return;

        // --- СОХРАНЕНИЕ ДАННЫХ ВЫБОРА В GAMEDATAMANAGER ---
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.ResetData();

            int charIndex = CharacterSelection.Instance.SelectedCharacterIndex;
            int locIndex = CharacterSelection.Instance.SelectedLocationIndex;

            if (charIndex >= 0 && charIndex < CharacterSelection.Instance.characters.Length)
            {
                var charData = CharacterSelection.Instance.characters[charIndex];
                GameDataManager.Instance.characterName = charData.characterName;

                // Берем большую картинку персонажа для окна результатов
                GameDataManager.Instance.characterIcon = charData.fullCharacterSprite;
            }

            if (locIndex >= 0 && locIndex < CharacterSelection.Instance.locations.Length)
            {
                var locData = CharacterSelection.Instance.locations[locIndex];
                GameDataManager.Instance.locationName = locData.locationName; // Или locData.name, если поля нет
            }
        }
        // --------------------------------------------------

        string sceneToLoad = CharacterSelection.Instance.locations[CharacterSelection.Instance.SelectedLocationIndex].sceneName;
        StartCoroutine(LoadGameAsync(sceneToLoad));
    }

    IEnumerator LoadGameAsync(string sceneName)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);

        float startTime = Time.time;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        int dotCount = 0;
        float dotTimer = 0f;

        while (operation.progress < 0.9f || Time.time - startTime < minLoadingTime)
        {
            if (loadingText != null)
            {
                dotTimer += Time.deltaTime;
                if (dotTimer >= 0.4f)
                {
                    dotTimer = 0f;
                    dotCount++;
                    if (dotCount > 3) dotCount = 0;

                    string dots = new string('.', dotCount);
                    loadingText.text = "Загрузка" + dots;
                }
            }
            yield return null;
        }

        if (loadingText != null) loadingText.text = "Загрузка...";
        yield return new WaitForSeconds(0.3f);

        operation.allowSceneActivation = true;
    }
}