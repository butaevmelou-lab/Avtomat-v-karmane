using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("Стартовый экран")]
    [SerializeField] private GameObject startScreen;   // Панель с надписью "Нажмите на любую кнопку"

    [Header("Основное меню")]
    [SerializeField] private GameObject mainMenu;      // Панель основного меню

    [Header("Общие элементы (остаются всегда)")]
    [SerializeField] private GameObject gameTitle;     // Название игры
    [SerializeField] private GameObject background;    // Фон

    [Header("Настройки перехода")]
    [SerializeField] private float fadeDuration = 0.5f;

    private bool menuOpened = false;

    private void Start()
    {
        startScreen.SetActive(true);
        mainMenu.SetActive(false);

        if (gameTitle != null) gameTitle.SetActive(true);
        if (background != null) background.SetActive(true);
    }

    private void Update()
    {
        if (!menuOpened && Input.anyKeyDown)
        {
            OpenMenu();
        }
    }

    public void OpenMenu()
    {
        if (menuOpened) return;
        menuOpened = true;
        StartCoroutine(TransitionToMenu());
    }

    private IEnumerator TransitionToMenu()
    {
        // Плавное скрытие стартового экрана
        CanvasGroup startCG = startScreen.GetComponent<CanvasGroup>();
        if (startCG != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / fadeDuration;
                startCG.alpha = 1f - t;
                yield return null;
            }
            startCG.alpha = 1f; // вернуть на случай повторного показа
        }

        startScreen.SetActive(false);
        mainMenu.SetActive(true);

        // Плавное появление меню
        CanvasGroup menuCG = mainMenu.GetComponent<CanvasGroup>();
        if (menuCG != null)
        {
            menuCG.alpha = 0f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / fadeDuration;
                menuCG.alpha = t;
                yield return null;
            }
            menuCG.alpha = 1f;
        }
    }
}