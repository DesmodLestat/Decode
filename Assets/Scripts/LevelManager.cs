using UnityEngine;
using System.Collections; // Для работы корутин
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users; // ЭТА СТРОКА УБЕРЕТ ПОДЧЕРКИВАНИЕ InputUser


public class LevelManager : MonoBehaviour
{
    [Header("Префабы")]
    [SerializeField] private GameObject player1Prefab;
    [SerializeField] private GameObject player2Prefab;



    [Header("Интерфейс (Объекты из Иерархии)")]
    // Сюда мы перетащим скрипты UITextUpdate, которые висят на текстах в Canvas
    [SerializeField] private UITextUpdate p1HealthUI;
    [SerializeField] private UITextUpdate p1SpheresUI;
    [SerializeField] private UITextUpdate p2HealthUI;
    [SerializeField] private UITextUpdate p2SpheresUI;
    [SerializeField] private UITextUpdate p1AmmoUI;
    [SerializeField] private UITextUpdate p2AmmoUI;
    [SerializeField] private GameObject p1PoisonIcon;
    [SerializeField] private GameObject p2PoisonIcon;


    [Header("Точки появления")]
    [SerializeField] private Transform spawnPointP1;
    [SerializeField] private Transform spawnPointP2;

    void Start()
    {
        if (GameManager.Instance.currentMode == GameManager.GameMode.SinglePlayer)
        {
            SpawnPlayer1();
            // Скрываем UI второго игрока (просто находим родительский объект и выключаем)
            p2HealthUI.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            SpawnPlayer1();
            SpawnPlayer2();
        }
    }

    void SpawnPlayer1()
    {
        // ПРОВЕРКА: Если игрок уже на сцене, не спавним второго
        if (GameObject.Find("Player 1") != null) return;

        GameObject p1 = Instantiate(player1Prefab, spawnPointP1.position, Quaternion.identity);
        p1.name = "Player 1"; // Имя для проверки выше

        Health h = p1.GetComponent<Health>();
        PlayerStats s = p1.GetComponent<PlayerStats>();
        WeaponShooting w = p1.GetComponentInChildren<WeaponShooting>();

        if (h != null && p1HealthUI != null)
        {
            h.onHealthChanged.AddListener(p1HealthUI.UpdateValue);
            p1HealthUI.UpdateValue(5);
        }

        // --- ИСПРАВЛЕНИЕ ТУТ ---
        if (h != null)
        {
            // Используем надежный способ подписки
            h.onDeath.AddListener(() =>
            {
                Debug.Log("Событие смерти P1 сработало!");
                if (VersusManager.Instance != null)
                {
                    VersusManager.Instance.RegisterDeath(p1, 1);
                }
                RespawnPlayer(1);
            });
        }

        if (s != null && p1SpheresUI != null)
        {
            s.onSpheresChanged.AddListener(p1SpheresUI.UpdateValue);
            p1SpheresUI.UpdateValue(0);
        }

        if (w != null && p1AmmoUI != null)
        {
            w.onAmmoChanged.AddListener(p1AmmoUI.UpdateValue);
            p1AmmoUI.UpdateValue(12);
        }
        // --- НАСТРОЙКА INPUT ДЛЯ PLAYER 1 ---
        UnityEngine.InputSystem.PlayerInput unityInput = p1.GetComponent<UnityEngine.InputSystem.PlayerInput>();
        if (unityInput != null)
        {
            // Просто переключаем на карту Player1
            unityInput.SwitchCurrentActionMap("Player1");

            // НЕ привязываем устройства вручную!
            // Unity сама подставит правильные устройства
            Debug.Log("Player 1 использует карту: Player1");
        }


    }

    void SpawnPlayer2()
    {
        // ПРОВЕРКА: Если игрок уже на сцене, не спавним
        if (GameObject.Find("Player 2") != null) return;

        GameObject p2 = Instantiate(player2Prefab, spawnPointP2.position, Quaternion.identity);
        p2.name = "Player 2"; // ИСПРАВИЛ: тут у тебя в коде было написано "Player 1"

        Health h = p2.GetComponent<Health>();
        PlayerStats s = p2.GetComponent<PlayerStats>();
        WeaponShooting w = p2.GetComponentInChildren<WeaponShooting>();

        if (h != null && p2HealthUI != null)
        {
            h.onHealthChanged.AddListener(p2HealthUI.UpdateValue);
            p2HealthUI.UpdateValue(5);
        }

        // --- ИСПРАВЛЕНИЕ ТУТ ---
        if (h != null)
        {
            h.onDeath.AddListener(() =>
            {
                Debug.Log("Событие смерти P2 сработало!");
                if (VersusManager.Instance != null)
                {
                    VersusManager.Instance.RegisterDeath(p2, 2);
                }
                RespawnPlayer(2);
            });
        }

        if (s != null && p2SpheresUI != null)
        {
            s.onSpheresChanged.AddListener(p2SpheresUI.UpdateValue);
            p2SpheresUI.UpdateValue(0);
        }

        if (w != null && p2AmmoUI != null)
        {
            w.onAmmoChanged.AddListener(p2AmmoUI.UpdateValue);
            p2AmmoUI.UpdateValue(12);
        }
        // --- НАСТРОЙКА INPUT ДЛЯ PLAYER 2 ---
        UnityEngine.InputSystem.PlayerInput unityInput = p2.GetComponent<UnityEngine.InputSystem.PlayerInput>();
        if (unityInput != null)
        {
            // Переключаем на карту Player2
            unityInput.SwitchCurrentActionMap("Player2");

            Debug.Log("Player 2 использует карту: Player2");
        }



    }

    // Метод для запуска возрождения (вызываем его вместо удаления игрока)
    public void RespawnPlayer(int playerNumber)
    {
        StartCoroutine(RespawnRoutine(playerNumber));
    }
    private IEnumerator RespawnRoutine(int playerNumber)
    {
        // Ждем 3 секунды
        yield return new WaitForSeconds(3f);

        // ПРОВЕРКА: Если кто-то уже победил (3 смерти или 35 сфер), 
        // мы НЕ создаем нового игрока
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty)
        {
            Debug.Log("Игра окончена, спавн отменен.");
            yield break; // Выход из корутины
        }

        // Если игра еще идет — спавним
        if (playerNumber == 1) SpawnPlayer1();
        else if (playerNumber == 2) SpawnPlayer2();
    }
    // Добавим публичный метод, чтобы цветок мог спросить: "Где иконка для этого игрока?"
    public GameObject GetPoisonIcon(string playerName)
    {
        if (playerName == "Player 1") return p1PoisonIcon;
        if (playerName == "Player 2") return p2PoisonIcon;
        return null;
    }

}
