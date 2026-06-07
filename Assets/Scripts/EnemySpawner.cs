using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    [SerializeField] private GameObject zombiePrefab; // Ссылка на префаб зомби
    [SerializeField] private float spawnInterval = 3f;  // Интервал между спавном (в секундах)
    [SerializeField] private int maxZombies = 15;       // Максимум зомби на арене

    [Header("Точки появления")]
    [SerializeField] private List<Transform> spawnPoints; // Список точек (пустых объектов)

    private int currentZombiesCount = 0;

    void Start()
    {
        // Запускаем бесконечный цикл спавна
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true) // Цикл работает, пока запущена игра
        {
            // Ждем заданное время
            yield return new WaitForSeconds(spawnInterval);

            // Проверяем: не слишком ли много зомби на сцене?
            if (currentZombiesCount < maxZombies && spawnPoints.Count > 0)
            {
                SpawnZombie();
            }
        }
    }

    private void SpawnZombie()
    {
        // Выбираем случайную точку из списка
        int randomIndex = Random.Range(0, spawnPoints.Count);
        Transform point = spawnPoints[randomIndex];

        // Создаем зомби в этой точке
        GameObject newZombie = Instantiate(zombiePrefab, point.position, Quaternion.identity);
        
        currentZombiesCount++;

        // Подписываемся на событие смерти, чтобы уменьшить счетчик
        Health zombieHealth = newZombie.GetComponent<Health>();
        if (zombieHealth != null)
        {
            // Когда зомби умрет, вызовется наш метод OnZombieDeath
            zombieHealth.onDeath.AddListener(OnZombieDeath);
        }
    }

    // Этот метод сработает, когда какой-либо зомби погибнет
    private void OnZombieDeath()
    {
        currentZombiesCount--;
    }
}
