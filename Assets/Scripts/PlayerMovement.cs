using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputHandler))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private SpriteRenderer characterSprite;
    [SerializeField] private Animator animator;

    [Header("Звук шагов")]
    [SerializeField] private AudioSource stepAudioSource; // Ссылка на AudioSource (с включенным Loop!)

    private Rigidbody2D rb;
    private PlayerInputHandler playerInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInputHandler>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;

        if (characterSprite == null) characterSprite = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        // Если забыли назначить в инспекторе, ищем на самом игроке
        if (stepAudioSource == null) stepAudioSource = GetComponent<AudioSource>();
    }

    void Update()
    {

        // ПРОБЛЕМА: Если игра окончена, обнуляем визуальные параметры и выходим
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty)
        {
            if (animator != null) animator.SetFloat("Speed", 0);
            if (stepAudioSource != null && stepAudioSource.isPlaying) stepAudioSource.Stop();
            return;
        }
        HandleVisuals();
        HandleStepSounds(); // Запускаем проверку звука
    }

    void FixedUpdate()
    {
        rb.velocity = playerInput.MoveDirection * moveSpeed;
    }

    private void HandleVisuals()
    {
        // Если игра окончена — не позволяем менять flipX спрайта
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty)
        {
            return;
        }
        Vector2 dir = playerInput.MoveDirection;
        animator.SetFloat("Speed", dir.sqrMagnitude);

        // Зеркалим ТОЛЬКО спрайт тела, не трогая WeaponPivot
        if (dir.x > 0.1f)
        {
            characterSprite.flipX = false;
        }
        else if (dir.x < -0.1f)
        {
            characterSprite.flipX = true;
        }
    }


    // МАКСИМАЛЬНО ПРОСТОЙ ЗВУК ШАГОВ
    private void HandleStepSounds()
    {
        // Проверяем, нажимает ли игрок на кнопки движения
        if (playerInput.MoveDirection.sqrMagnitude > 0.01f)
        {
            // Если звук еще не играет — включаем его
            if (!stepAudioSource.isPlaying)
            {
                stepAudioSource.Play();
            }
        }
        else
        {
            // Если игрок на месте — выключаем звук
            stepAudioSource.Stop();
        }
    }
    // Этот метод вызывается автоматически, когда скрипт выключается (enabled = false)
    private void OnDisable()
    {
        // Если ссылка на звук есть, выключаем его
        if (stepAudioSource != null)
        {
            stepAudioSource.Stop();
        }
    }
}
