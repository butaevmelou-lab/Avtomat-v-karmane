using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseCanvas;

    [Header("Панели для сброса при открытии")]
    public GameObject bottomBar;
    public GameObject block1WeaponsBuffs;
    public GameObject block2Stats;
    public GameObject block4Results;

    [Header("Кнопки для сброса")]
    public GameObject btnSettings;
    public GameObject btnExit;

    [Header("Списки предметов в паузе")]
    public Transform weaponContainer; // Контейнер для оружия (с Vertical Layout Group)
    public Transform buffContainer;   // Контейнер для баффов
    public GameObject itemRowPrefab;  // Наш PauseItemRowTemplate   

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseCanvas.SetActive(true);

        // Сброс кнопок
        if (btnSettings != null) btnSettings.SetActive(true);
        if (btnExit != null) btnExit.SetActive(false);

        // ОБНОВЛЯЕМ СПИСКИ
        UpdatePauseLists();

        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void UpdatePauseLists()
    {
        if (GameDataManager.Instance == null) return;

        // Очищаем старые строки
        foreach (Transform child in weaponContainer) Destroy(child.gameObject);
        foreach (Transform child in buffContainer) Destroy(child.gameObject);

        // Добавляем оружие
        foreach (var w in GameDataManager.Instance.playerWeapons)
        {
            GameObject row = Instantiate(itemRowPrefab, weaponContainer);
            row.GetComponent<PauseItemRowUI>().SetupWeapon(w);
        }

        // Добавляем баффы
        foreach (var b in GameDataManager.Instance.playerBuffs)
        {
            GameObject row = Instantiate(itemRowPrefab, buffContainer);
            row.GetComponent<PauseItemRowUI>().SetupBuff(b);
        }
    }

    public void ResumeGame()
    {
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void GoToMainMenu()
    {
        if (GameDataManager.Instance != null)
        {
            GameDataManager.Instance.isGameActive = false;

            // СОХРАНЯЕМ ЗАРАБОТАННЫЕ МОНЕТЫ
            if (GameDataManager.Instance.goldEarned > 0)
            {
                SaveManager.AddCoins(GameDataManager.Instance.goldEarned);
            }
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }
}