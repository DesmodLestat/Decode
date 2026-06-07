using UnityEngine;
using UnityEngine.Events; // Нужно для событий

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;
    private bool isDead = false; // Флаг состояния смерти
    [SerializeField] private bool isPlayer = false; // Отметка: игрок это или нет
    private GameObject lastAttacker; // Запоминаем последнего, кто нанес урон


    [Header("Эффекты")]
    [SerializeField] private GameObject bloodPrefab; // Сюда перетащи префаб крови

    // Событие, которое будет сообщать всем (например, UI), что здоровье изменилось
    public UnityEvent<int> onHealthChanged;
    // Событие для смерти
    public UnityEvent onDeath;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Start()
    {
        currentHealth = maxHealth; // Устанавливаем HP
        onHealthChanged.Invoke(currentHealth); // Сразу говорим UI обновить цифру
        // Сразу обновляем UI при старте
        onHealthChanged.Invoke(currentHealth);
    }
    public void TakeDamage(int damage, Vector2 hitPosition, GameObject attacker)
    {
        // Если мы уже мертвы, выходим из метода и ничего не делаем
        if (isDead) return;

        lastAttacker = attacker; // Запоминаем "автора" пули
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        onHealthChanged.Invoke(currentHealth);

        // Спавним кровь в точке попадания
        if (bloodPrefab != null)
        {
            Instantiate(bloodPrefab, hitPosition, Quaternion.identity);
        }

        if (currentHealth <= 0) Die();
    }
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // СРАЗУ меняем имя, чтобы LevelManager не думал, что игрок еще жив и на сцене
        gameObject.name = "DEAD_" + gameObject.name;

        // Если это не игрок (т.е. зомби) и у нас есть информация об убийце
        if (!isPlayer && lastAttacker != null)
        {
            PlayerStats stats = lastAttacker.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.AddSphere(1); // Начисляем сферу сразу в UI убийцы
            }
        }

        onDeath.Invoke(); // ЭТО ГЛАВНОЕ: этот вызов "скажет" всем скриптам отключиться
                          // Отключаем компоненты, чтобы труп не мешал
                          // GetComponent<Collider2D>().enabled = false;

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.ResetTrigger("GetHit");
            anim.SetTrigger("Die");
        }

        // 1. Базовое отключение управления Игрока
        // Мы выключаем ввод и движение, чтобы он не бегал мертвым
        PlayerInputHandler input = GetComponent<PlayerInputHandler>();
        if (input != null) input.enabled = false;

        PlayerMovement move = GetComponent<PlayerMovement>();
        if (move != null) move.enabled = false;

        // 2. Логика для Зомби (оставляем как было, раз работает хорошо)
        ZombieAI ai = GetComponent<ZombieAI>();
        if (ai != null)
        {
            ai.StopAllCoroutines();
            ai.enabled = false;
        }

        // 3. Отключаем коллайдеры
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders) col.enabled = false;

        // 4. Удаление или Лог
        if (!isPlayer) Destroy(gameObject, 2f);
        else Debug.Log("Игрок погиб, управление заблокировано.");

        // Удаляем объект игрока через 2.5 секунды, чтобы он не копился на сцене
        if (isPlayer) Destroy(gameObject, 2.5f);
    }

    // Это позволит другим скриптам писать: if(health.IsDeadProperty)
    public bool IsDeadProperty
    {
        get { return isDead; }
    }

    // Метод для лечения (пригодится для торговца)
    public bool Heal(int amount)
    {

        // Если игрок уже мертв, не лечим (на всякий случай)
        if (isDead) return false;

        // Если здоровье уже полное, возвращаем false и не тратим сферы
        if (currentHealth >= maxHealth)
        {
            Debug.Log("Здоровье уже полное!");
            return false;
        }

        currentHealth += amount;

        // Ограничиваем, чтобы здоровье не стало больше максимума
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // ВАЖНО: ЭТА СТРОЧКА ОБНОВЛЯЕТ ЦИФРУ НА ЭКРАНЕ
        onHealthChanged.Invoke(currentHealth);

        return true; // Лечение прошло успешно
        // Debug.Log("Здоровье восстановлено. Текущее: " + currentHealth);
    }
}
