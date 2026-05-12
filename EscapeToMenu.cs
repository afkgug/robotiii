using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeToMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string menuSceneName = "ManuScene"; // Имя вашей сцены меню
    [SerializeField] private bool showConfirmation = true;       // Показывать подтверждение выхода?

    private bool _isPaused = false;

    private void Update()
    {
        // Реагируем только на нажатие ESC (не удержание!)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (showConfirmation && !_isPaused)
            {
                // Показываем паузу/подтверждение
                TogglePause();
            }
            else if (showConfirmation && _isPaused)
            {
                // Если уже на паузе — выходим в меню
                ReturnToMenu();
            }
            else
            {
                // Без подтверждения — сразу в меню
                ReturnToMenu();
            }
        }
    }

    /// <summary>
    /// Мгновенный возврат в меню
    /// </summary>
    public void ReturnToMenu()
    {
        Debug.Log("Возврат в меню...");

        // Проверка: есть ли сцена в билде
        if (SceneUtility.GetBuildIndexByScenePath(menuSceneName + ".unity") == -1)
        {
            Debug.LogError($"Сцена '{menuSceneName}' не добавлена в Build Settings!");
            return;
        }

        // Загружаем меню
        SceneManager.LoadScene(menuSceneName);
    }

    /// <summary>
    /// Переключение паузы (если включено подтверждение)
    /// </summary>
    private void TogglePause()
    {
        _isPaused = !_isPaused;
        Time.timeScale = _isPaused ? 0f : 1f; // Останавливаем/возобновляем время

        // Здесь можно активировать/деактивировать панель паузы в UI
        // pausePanel.SetActive(_isPaused);

        Debug.Log(_isPaused ? "Игра на паузе. Нажмите ESC ещё раз для выхода в меню." : "Игра продолжена");
    }

    // Важно: восстанавливаем время при уничтожении объекта
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}