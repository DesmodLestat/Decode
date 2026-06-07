using UnityEngine;

// Этот атрибут заставит Unity добавить Rigidbody2D автоматически, если его нет
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    private GameObject owner; // Ссылка на игрока-владельца

    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1; // Добавили переменную урона

    [Header("Эффекты")]
    // Эффект при попадании в стены/предметы
    [SerializeField] private GameObject wallHitEffectPrefab;


    private Rigidbody2D rb;

    // Метод для назначения владельца (вызывается при выстреле)
    public void SetOwner(GameObject shooter) => owner = shooter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Отключаем гравитацию программно, чтобы пуля не падала вниз
        rb.gravityScale = 0;

        // Устанавливаем режим столкновений на "Непрерывный" 
        // Это важно, чтобы быстрые пули не пролетали сквозь стены
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        // УНИЧТОЖЕНИЕ: через 3 секунды пуля исчезнет
        Destroy(gameObject, lifetime);

        // ПОЛЕТ: transform.right — это "вперед" для 2D объекта.
        // Если твоя пуля нарисована горизонтально, она полетит куда надо.
        rb.velocity = transform.right * speed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // // Пытаемся достать компонент здоровья
        // Health targetHealth = collision.GetComponent<Health>();

        // if (targetHealth != null)
        // {
        //     // Наносим урон и передаем позицию для эффекта крови
        //     targetHealth.TakeDamage(1, transform.position);

        //     // Уничтожаем пулю только после успешного попадания
        //     Destroy(gameObject);
        // }
        // else
        // {
        //     // Если попали в объект БЕЗ здоровья (например, стена)
        //     // Важно: физика слоев уже отсекла игрока, так что пуля сюда не зайдет при спавне
        //     if (!collision.isTrigger)
        //     {
        //         Destroy(gameObject);
        //     }
        // }

        // 1. Игнорируем владельца
        if (owner != null && collision.gameObject == owner) return;

        // 2. Игнорируем другие пули (чтобы они не сталкивались в воздухе)
        if (collision.GetComponent<Projectile>() != null) return;

        Health health = collision.GetComponent<Health>();

        if (health != null)
        {
            // ПЕРЕДАЕМ: урон, позицию и ВЛАДЕЛЬЦА пули
            health.TakeDamage(damage, transform.position, owner);
            Destroy(gameObject);
        }
        // 3. Если попали в препятствие (не триггер), например стену
        else if (!collision.isTrigger)
        {
            // Попадание в ОБЪЕКТ (стену, надгробие, дерево)
            SpawnWallEffect();
            Destroy(gameObject);
        }
    }
    private void SpawnWallEffect()
    {
        if (wallHitEffectPrefab != null)
        {
            // Создаем искры в точке, где сейчас находится пуля
            // Instantiate(wallHitEffectPrefab, transform.position, Quaternion.identity);
            if (wallHitEffectPrefab != null)
            {
                // 1. Вычисляем угол: смотрим в сторону, откуда прилетела пуля
                // transform.right - это куда летела пуля. Инвертируем его.
                Vector3 bounceDir = -transform.right;
                float angle = Mathf.Atan2(bounceDir.y, bounceDir.x) * Mathf.Rad2Deg;

                // 2. Создаем эффект с поворотом в сторону "от стены"
                Instantiate(wallHitEffectPrefab, transform.position, Quaternion.Euler(0, 0, angle));
                

            }
            

        }


    }
}
