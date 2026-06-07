using UnityEngine;

public class PlayerEconomy : MonoBehaviour
{
    private PlayerStats stats;
    private Health health;
    private PlayerInputHandler input;

    [Header("Звуки")]
    [SerializeField] private AudioClip healSound; // Файл звука лечения
    [SerializeField] private AudioSource economyAudioSource; // Добавь это поле!   
    private AudioSource audioSource;

    // Флаги для защиты от многократного срабатывания в одном кадре
    private bool healthProcessedThisFrame = false;
    private bool ammoProcessedThisFrame = false;

    void Awake()
    {
        // Собираем все нужные компоненты с игрока
        stats = GetComponent<PlayerStats>();
        health = GetComponent<Health>();
        input = GetComponent<PlayerInputHandler>();

        // Берем ВСЕ источники звука и выбираем тот, который НЕ зациклен (не Loop)
        // AudioSource[] sources = GetComponents<AudioSource>();
        // foreach (var s in sources)
        // {
        //     if (!s.loop) audioSource = s;
        // }
    }

    void Update()
    {
        // --- ЗАЩИТА ОТ ДЕЙСТВИЙ ПОСЛЕ МАТЧА ИЛИ В ПАУЗЕ ---
        if ((VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty) || Time.timeScale == 0)
        {
            return;
        }
        // Сбрасываем флаги в начале каждого кадра
        healthProcessedThisFrame = false;
        ammoProcessedThisFrame = false;
        // Проверка нажатия кнопки лечения (E для P1, O для P2)
        if (input.BuyHealthJustPressed && !healthProcessedThisFrame)
        {
            healthProcessedThisFrame = true;
            // 1. Сначала просто смотрим: есть ли у нас хотя бы 1 сфера?
            if (stats.GetCurrentSpheres() >= 1)
            {
                // 2. Пытаемся полечиться. 
                // Если здоровье УЖЕ полное, метод Heal вернет false.
                if (health.Heal(1))
                {
                    // 3. И только если лечение СРАБОТАЛО, забираем оплату
                    stats.SpendSpheres(1);
                    // Используем строго назначенный источник
                    if (healSound != null && economyAudioSource != null)
                    {
                        economyAudioSource.PlayOneShot(healSound);
                        Debug.Log("Звук хила запущен!");
                    }
                }
            }
            // ПОСЛЕ ОБРАБОТКИ сбрасываем кнопку
            input.ConsumeBuyHealth();
        }

        // 2. Покупка патронов (сделаем логику позже, пока просто заготовка)
        if (input.BuyAmmoJustPressed && !ammoProcessedThisFrame)
        {
            ammoProcessedThisFrame = true;

            // Сначала ищем скрипт оружия на игроке
            WeaponShooting weapon = GetComponentInChildren<WeaponShooting>();

            if (weapon != null && stats.GetCurrentSpheres() >= 1)
            {
                // Пытаемся добавить 2 патрона
                if (weapon.AddAmmo(2))
                {
                    stats.SpendSpheres(1); // Тратим 1 сферу
                    Debug.Log("Патроны куплены!");
                }
            }
            input.ConsumeBuyAmmo();
        }
    }
}

