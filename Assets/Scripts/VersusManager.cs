using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class VersusManager : MonoBehaviour
{
    public static VersusManager Instance;

    [Header("Настройки правил")]
    [SerializeField] private int maxDeaths = 3;
    [SerializeField] private int spheresToWin = 35;

    [Header("UI элементы")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private GameObject pausePanel;

    [Header("Счетчики смертей")]
    [SerializeField] private TMP_Text p1DeathsUI;
    [SerializeField] private TMP_Text p2DeathsUI;

    // Простые переменные для счета
    private int p1Deaths = 0;
    private int p2Deaths = 0;

    private Dictionary<int, int> playerDeaths = new Dictionary<int, int>();
    private bool isPaused = false;
    private bool gameEnded = false;

    // Это позволит другим скриптам подсмотреть значение переменной gameEnded
    public bool IsGameEndedProperty => gameEnded;

    void Awake()
    {
        // Если уже есть другой экземпляр — удаляем этот (защита от дублей)
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !gameEnded)
        {
            TogglePause();
        }
    }

    // Мы добавили второй параметр - номер игрока, чтобы не зависеть от имен
    public void RegisterDeath(GameObject deadPlayer, int playerNum)
    {
        if (gameEnded) return;

        if (playerNum == 1)
        {
            p1Deaths++;
            if (p1DeathsUI != null) p1DeathsUI.text = " : " + p1Deaths;
            Debug.Log("P1 Смертей: " + p1Deaths);

            if (p1Deaths >= maxDeaths) EndGame("Player 2 Wins!");
        }
        else if (playerNum == 2)
        {
            p2Deaths++;
            if (p2DeathsUI != null) p2DeathsUI.text = p2Deaths + " : ";
            Debug.Log("P2 Смертей: " + p2Deaths);

            if (p2Deaths >= maxDeaths) EndGame("Player 1 Wins!");
        }
    }



    public void CheckSpheres(string playerName, int currentSpheres)
    {
        if (gameEnded) return;

        if (currentSpheres >= spheresToWin)
        {
            EndGame(playerName + " СОБРАЛ ВСЕ СФЕРЫ И СВОБОДЕН!");
        }
    }

    // Измени метод EndGame на этот:
    private void EndGame(string message)
    {
        if (gameEnded) return;
        gameEnded = true;

        // Запускаем корутину, чтобы подождать завершения анимации смерти
        StartCoroutine(EndGameWithDelay(message));
    }
    private IEnumerator EndGameWithDelay(string message)
    {
        // Ждем 2 секунды (время анимации смерти + немного пафоса)
        // Используем WaitForSecondsRealtime, так как это надежнее
        yield return new WaitForSecondsRealtime(2f);

        winPanel.SetActive(true);
        winText.text = message;

        // Только теперь останавливаем время
        Time.timeScale = 0f;
    }
    private void StopPhysics()
    {
        Time.timeScale = 0f;
    }

    private string GetOpponentName(GameObject deadPlayer)
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (var p in players)
        {
            if (p != deadPlayer) return p.name;
        }
        return "ВРАГ";
    }
    public void GoToMenu()
    {
        Time.timeScale = 1f; // ОБЯЗАТЕЛЬНО возвращаем время в норму
        SceneManager.LoadScene("MainMenu"); // Название твоей сцены с меню
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
