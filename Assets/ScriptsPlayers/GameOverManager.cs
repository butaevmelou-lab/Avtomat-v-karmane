using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI")]
    public GameObject gameOverCanvas;
    public GameObject pauseCanvas;       // Ваш Canvas паузы (чтобы включить его для показа результатов)
    public GameObject resultsPanel;      // Сама панель результатов (Block4_Results)
    public GameObject bottomBar;         // Нижняя панель с кнопками (чтобы скрыть)
    public GameObject block1WeaponsBuffs; // Блок оружия (чтобы скрыть)
    public GameObject block2Stats;       // Блок статов (чтобы скрыть)

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        gameOverCanvas.SetActive(true);
        Time.timeScale = 0.0001f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Вызывается по кнопке "Выйти" на экране Game Over
    public void ShowResults()
    {
        // 1. Выключаем экран Game Over
        gameOverCanvas.SetActive(false);

        // 2. Включаем Canvas паузы (он нужен для отображения результатов)
        if (pauseCanvas != null) pauseCanvas.SetActive(true);

        // 3. Скрываем лишние панели паузы
        if (bottomBar != null) bottomBar.SetActive(false);
        if (block1WeaponsBuffs != null) block1WeaponsBuffs.SetActive(false);
        if (block2Stats != null) block2Stats.SetActive(false);

        // 4. Показываем панель результатов
        if (resultsPanel != null) resultsPanel.SetActive(true);

        // Время всё еще на паузе, чтобы игрок не мог двигаться
    }
}