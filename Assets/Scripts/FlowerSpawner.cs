using UnityEngine;

public class FlowerSpawner : MonoBehaviour
{
    [Header("Префабы")]
    [SerializeField] private GameObject commonFlowerPrefab;
    [SerializeField] private GameObject goldFlowerPrefab;
    [SerializeField] private GameObject poisonFlowerPrefab;

    [Header("Звуки появления")]
    // Поля для аудиофайлов (перетащим их в инспекторе)
    [SerializeField] private AudioClip commonSpawnSound;
    [SerializeField] private AudioClip goldSpawnSound;
    [SerializeField] private AudioClip poisonSpawnSound; // Звук для ядовитого (по желанию)

    [Header("Настройки времени")]
    [SerializeField] private float spawnDelay = 10f;
    [SerializeField] private float goldSpawnInterval = 60f;
    [SerializeField] private float poisonSpawnInterval = 45f; // Интервал появления


    private BoxCollider2D spawnArea;
    private float nextGoldSpawnTime; // Время следующего золотого цветка
    private float nextPoisonSpawnTime; // Время следующего ядовитого цветка

    void Awake()
    {
        spawnArea = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        // 1. Запускаем обычные цветы
        InvokeRepeating(nameof(TrySpawnCommon), 2f, spawnDelay);

        // 2. Ставим время для первого золотого (через минуту)
        nextGoldSpawnTime = Time.time + goldSpawnInterval;

        nextPoisonSpawnTime = Time.time + poisonSpawnInterval;
    }

    void Update()
    {
        // ЗАЩИТА: Если игра на паузе или окончена, сдвигаем таймеры вперед и не спавним
        if ((VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty) || Time.timeScale == 0)
        {
            nextGoldSpawnTime = Time.time + goldSpawnInterval;
            nextPoisonSpawnTime = Time.time + poisonSpawnInterval;
            return;
        }
        // 3. Проверяем: пора ли спавнить золотой?
        if (Time.time >= nextGoldSpawnTime)
        {
            SpawnFlower(goldFlowerPrefab, goldSpawnSound);
            nextGoldSpawnTime = Time.time + goldSpawnInterval; // Сдвигаем время на следующую минуту
        }
        // 4. ПРОПИСАЛИ ТУТ: Проверка для Ядовитого цветка
        if (Time.time >= nextPoisonSpawnTime)
        {
            SpawnFlower(poisonFlowerPrefab, poisonSpawnSound);
            nextPoisonSpawnTime = Time.time + poisonSpawnInterval;
        }
    }

    private void TrySpawnCommon()
    {
        SpawnFlower(commonFlowerPrefab, commonSpawnSound);
    }

    private void SpawnFlower(GameObject prefab, AudioClip spawnSound)
    {
        if (spawnArea == null || prefab == null) return;

        // Генерируем случайную точку
        Vector2 randomPos = GetRandomPointInBounds();

        // СОЗДАЕМ ЦВЕТОК (без лишних проверок, которые всё ломали)
        Instantiate(prefab, randomPos, Quaternion.identity);

        // 2. Воспроизводим звук в той же точке, где появился цветок
        // Метод PlayClipAtPoint создает невидимый объект со звуком, который удалится сам
        if (spawnSound != null)
        {
            AudioSource.PlayClipAtPoint(spawnSound, new Vector3(randomPos.x, randomPos.y, -5f));
            // Мы поставили Z = -5, чтобы звук был ближе к "ушам" камеры
        }

        Debug.Log("Появился цветок: " + prefab.name + " в точке " + randomPos);
    }

    private Vector2 GetRandomPointInBounds()
    {
        Bounds bounds = spawnArea.bounds;
        return new Vector2(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y)
        );
    }
}


