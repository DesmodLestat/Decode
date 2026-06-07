using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ZombieAI : MonoBehaviour
{
    public enum ZombieState { Spawning, Idling, Chasing, Attacking, Stunned }
    [Header("Настройки")]
    [SerializeField] private ZombieState currentState = ZombieState.Spawning;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int damage = 1;

    [Header("Ссылки")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 smoothMovement;

    private Transform targetPlayer;
    private Rigidbody2D rb;
    private bool isAttacking = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // В начале отключаем физику, пока лезем из земли
        rb.simulated = false;
        moveSpeed = Random.Range(1, 1.5f);
    }

    void Start()
    {
        // Запускаем цепочку состояний
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        // 1. Состояние появления (анимация Spawn запустится сама)
        yield return new WaitForSeconds(1.5f); // Время на анимацию вылезания

        // 2. Состояние Idle
        currentState = ZombieState.Idling;
        rb.simulated = true; // Включаем физику
        animator.SetTrigger("Idle"); // Переключаем аниматор

        yield return new WaitForSeconds(2f); // Ждем 2 секунды

        // 3. Переход к преследованию
        currentState = ZombieState.Chasing;
        animator.SetTrigger("Walk");
    }

    void Update()
    {
        // Теперь движение работает только если зомби в состоянии преследования
        // if (currentState == ZombieState.Chasing)
        // {
        //     FindNearestPlayer();
        //     MoveToPlayer();
        // }


        // Если зомби Stunned — мы ничего не делаем в Update, он просто стоит
        // if (currentState == ZombieState.Chasing)
        // {
        //     FindNearestPlayer();
        //     MoveToPlayer();
        // }
        // Если игра завершена или на паузе — полностью останавливаем логику ИИ
        if ((VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty) || Time.timeScale == 0)
        {
            if (rb != null) rb.velocity = Vector2.zero;
            return;
        }

        // Работаем только если зомби в состоянии преследования
        if (currentState == ZombieState.Chasing)
        {
            FindNearestPlayer();

            // ПРОВЕРКА: Если игрок найден, проверяем, жив ли он
            if (targetPlayer != null)
            {
                Health playerHealth = targetPlayer.GetComponent<Health>();

                // Если у игрока нет скрипта Health (вдруг) или он мертв
                if (playerHealth == null || playerHealth.IsDeadProperty)
                {
                    StopChasing(); // Перестаем преследовать
                    return;
                }
            }

            MoveToPlayer();
        }
    }
    // Новый метод для остановки зомби
    private void StopChasing()
    {
        targetPlayer = null; // Сбрасываем цель
        rb.velocity = Vector2.zero; // Останавливаемся
        animator.SetTrigger("Idle"); // Включаем анимацию покоя
    }

    void FindNearestPlayer()
    {
        // Ищем всех игроков на сцене (у них должен быть тег "Player")
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float closestDistance = Mathf.Infinity;
        Transform foundTarget = null;

        foreach (GameObject p in players)
        {
            Health h = p.GetComponent<Health>();
            // ВАЖНО: проверяем, что игрок не только существует, но и ЖИВ
            // float distance = Vector2.Distance(transform.position, p.transform.position);

            // if (distance < closestDistance)
            // {
            //     closestDistance = distance;
            //     targetPlayer = p.transform;
            // }
            if (h != null && !h.IsDeadProperty)
            {
                float distance = Vector2.Distance(transform.position, p.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    foundTarget = p.transform;
                }
            }
        }
        targetPlayer = foundTarget; // Если все мертвы, targetPlayer станет null
    }
    // Старый MoveToPlayer, он не контролировал скученность зомби
    // void MoveToPlayer()
    // {
    //     if (targetPlayer == null || isAttacking)
    //     {
    //         // Если атакуем или нет цели — гасим скорость, чтобы не скользить
    //         rb.velocity = Vector2.Lerp(rb.velocity, Vector2.zero, Time.deltaTime * 5f);
    //         return;
    //     }

    //     float distance = Vector2.Distance(transform.position, targetPlayer.position);

    //     if (distance > attackRange)
    //     {
    //         Vector2 direction = (targetPlayer.position - transform.position).normalized;
    //         rb.velocity = direction * moveSpeed;
    //         spriteRenderer.flipX = direction.x < 0;
    //     }
    //     else
    //     {
    //         rb.velocity = Vector2.zero; // Резкая остановка перед атакой
    //         StartCoroutine(AttackRoutine());
    //     }
    // }
    // Обновленный метод движения в ZombieAI.cs
    void MoveToPlayer()
    {
        if (targetPlayer == null || isAttacking)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(transform.position, targetPlayer.position);

        if (distance > attackRange)
        {
            // 1. Направление к игроку
            Vector2 targetDir = (targetPlayer.position - transform.position).normalized;

            // 2. Направление расталкивания
            Vector2 separationDir = GetSeparationVector();

            // 3. Комбинируем веса (0.9 к игроку, 0.4 от соседей)
            Vector2 desiredDir = (targetDir + separationDir * 0.4f).normalized;

            // 4. СГЛАЖИВАНИЕ (Lerp): 
            // Мы плавно переходим от текущего направления к желаемому. 
            // 5f - это скорость поворота. Чем меньше число, тем зомби "неуклюжее".
            smoothMovement = Vector2.Lerp(smoothMovement, desiredDir, Time.deltaTime * 5f);

            rb.velocity = smoothMovement * moveSpeed;

            // 5. Поворот спрайта с "мертвой зоной"
            // Чтобы зомби не мерцал влево-вправо, меняем flip только при уверенном движении
            if (Mathf.Abs(rb.velocity.x) > 0.1f)
            {
                spriteRenderer.flipX = rb.velocity.x < 0;
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            StartCoroutine(AttackRoutine());
        }
    }

    private Vector2 GetSeparationVector()
    {
        Vector2 separation = Vector2.zero;
        // Увеличим радиус, но уменьшим силу, чтобы было мягче
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, 0.8f);

        foreach (var neighbor in neighbors)
        {
            if (neighbor.gameObject != gameObject && neighbor.CompareTag("Enemy"))
            {
                Vector2 diff = (Vector2)transform.position - (Vector2)neighbor.transform.position;
                // Плавное затухание силы в зависимости от расстояния
                float strength = 1f - (diff.magnitude / 0.8f);
                separation += diff.normalized * strength;
            }
        }
        return separation;
    }


    public void AnimationEvent_DamagePlayer()
    {
        // Рассчитываем точку удара перед зомби
        float direction = spriteRenderer.flipX ? -1f : 1f;
        Vector2 attackPosition = (Vector2)transform.position + new Vector2(direction * 0.8f, 0);

        float attackRadius = 0.7f;
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPosition, attackRadius);

        // Список, чтобы запомнить, кого мы УЖЕ ударили в этом цикле
        List<GameObject> damagedObjects = new List<GameObject>();

        foreach (Collider2D hit in hitPlayers)
        {
            if (hit.CompareTag("Player") && !damagedObjects.Contains(hit.gameObject))
            {
                Health playerHealth = hit.GetComponent<Health>();
                if (playerHealth != null)
                {
                    // ИСПРАВЛЕНИЕ ТУТ: передаем позицию попадания (центр круга атаки)
                    playerHealth.TakeDamage(damage, attackPosition, gameObject);

                    // Добавляем объект в список "уже получили урон"
                    damagedObjects.Add(hit.gameObject);
                }
            }
        }
    }

    // ЭТО ВАЖНО: Рисуем зону удара в редакторе, чтобы ты её видел!
    // void OnDrawGizmosSelected()
    // {
    //     float direction = 1f;
    //     if (spriteRenderer != null) direction = spriteRenderer.flipX ? -1f : 1f;

    //     Vector3 attackPosition = transform.position + new Vector3(direction * 0.2f, 0.5f, 0);
    //     Gizmos.color = Color.red;
    //     Gizmos.DrawWireSphere(attackPosition, 0.3f);
    // }
    // Точная отладка зоны удара в инспекторе (синхронизировано с кодом урона)
    void OnDrawGizmosSelected()
    {
        if (spriteRenderer == null) return;
        float direction = spriteRenderer.flipX ? -1f : 1f;
        Vector3 attackPosition = transform.position + new Vector3(direction * 0.8f, 0, 0);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, 0.7f); // Сфера полностью соответствует реальному урону
    }



    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        currentState = ZombieState.Attacking;
        animator.SetTrigger("Attack");

        // Теперь мы НЕ пишем здесь TakeDamage. 
        // Урон нанесет анимация сама через событие.

        yield return new WaitForSeconds(1.5f); // Длительность всей анимации + отдых

        isAttacking = false;
        currentState = ZombieState.Chasing;
        animator.SetTrigger("Walk");
    }
    // Метод вызывается, когда зомби получает урон
    public void TakeHit()
    {
        if (currentState == ZombieState.Spawning || currentState == ZombieState.Stunned) return;


        StopAllCoroutines(); // Останавливаем атаку, если она шла
        StartCoroutine(HitStunRoutine());
    }

    IEnumerator HitStunRoutine()
    {
        currentState = ZombieState.Stunned; // Меняем состояние на оглушение
        isAttacking = false;
        rb.velocity = Vector2.zero; // Мгновенно останавливаем физику

        animator.SetTrigger("GetHit");

        // Ждем время, пока зомби "приходит в себя" 
        // (подбери время под длительность анимации Hurt, например 0.5 - 1 сек)
        yield return new WaitForSeconds(0.5f);

        if (currentState != ZombieState.Spawning) // Если за это время он не умер
        {
            currentState = ZombieState.Chasing;
            animator.SetTrigger("Walk");
        }
    }


}

