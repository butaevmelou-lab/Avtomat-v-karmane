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

        // Возвращаем всё в исходное состояние
        if (bottomBar != null) bottomBar.SetActive(true);
        if (block1WeaponsBuffs != null) block1WeaponsBuffs.SetActive(true);
        if (block2Stats != null) block2Stats.SetActive(true);
        if (block4Results != null) block4Results.SetActive(false);

        if (btnSettings != null) btnSettings.SetActive(true);
        if (btnExit != null) btnExit.SetActive(false);

        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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