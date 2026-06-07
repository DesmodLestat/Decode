using UnityEngine;
using UnityEngine.Events; // ЭТО ВАЖНО: без этой строки UnityEvent не заработает

public class PlayerStats : MonoBehaviour
{
    // Переменная, где хранится текущее количество сфер игрока
    private int collectedSpheres = 0;

    [Header("События")]
    // Это и есть тот самый "синий список", который появится в инспекторе.
    // <int> означает, что событие будет передавать целое число (количество сфер).
    public UnityEvent<int> onSpheresChanged;

    void Start()
    {
        // При старте игры посылаем сигнал "0 сфер", чтобы UI обновился
        onSpheresChanged.Invoke(collectedSpheres);
    }

    // Этот метод мы вызываем из скрипта Health, когда зомби умирает
    public void AddSphere(int amount)
    {
        collectedSpheres += amount; // Прибавляем сферу

        // "Звоним в колокол": передаем новое число сфер всем, кто слушает (UI)
        onSpheresChanged.Invoke(collectedSpheres);

        // Сообщаем менеджеру о новом количестве сфер
        if (VersusManager.Instance != null)
        {
            VersusManager.Instance.CheckSpheres(gameObject.name, collectedSpheres);
        }

        Debug.Log("Сфера получена! Всего: " + collectedSpheres);
    }

    // Позволяет другим скриптам узнать баланс, не тратя сферы
    public int GetCurrentSpheres()
    {
        return collectedSpheres;
    }

    // Метод для траты сфер (пригодится для покупки ХП)
    public bool SpendSpheres(int amount)
    {
        if (collectedSpheres >= amount)
        {
            collectedSpheres -= amount;
            onSpheresChanged.Invoke(collectedSpheres); // Обновляем UI после траты
            return true; // Возвращаем "Да", покупка возможна
        }
        return false; // Возвращаем "Нет", сфер мало

    }
}


