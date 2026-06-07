using UnityEngine;
using UnityEngine.SceneManagement; // Нужно для переключения сцен

public class GameManager : MonoBehaviour
{
    // Статическая ссылка, чтобы любой скрипт мог найти GameManager
    public static GameManager Instance;

    // Режимы игры
    public enum GameMode { SinglePlayer, Versus }
    public GameMode currentMode;

    void Awake()
    {
        // Делаем так, чтобы объект не удалялся при переходе между сценами
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Если случайно создали второй — удаляем
        }
    }

    // Методы для кнопок меню
    public void StartSinglePlayer()
    {
        Debug.Log("Кнопка Solo нажата!"); // ДОБАВЬ ЭТО
        Time.timeScale = 1f; // СБРОС ПАУЗЫ
        currentMode = GameMode.SinglePlayer;
        SceneManager.LoadScene("GameScene"); // Напиши тут имя своей боевой сцены
    }

    public void StartVersus()
    {
        Time.timeScale = 1f; // СБРОС ПАУЗЫ
        currentMode = GameMode.Versus;
        SceneManager.LoadScene("GameScene");
    }
    // Совет: добавь этот метод здесь, чтобы кнопка "В меню" 
    // тоже сбрасывала время через GameManager
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}

