using UnityEngine;
using System.Collections;
using TMPro;

public class PoisonDebuff : MonoBehaviour
{
    private int damageRemaining;
    private float tickInterval;
    private Health health;
    private GameObject iconUI;
    private TMP_Text countText;
    private AudioSource audioSource;
    private AudioClip poisonTickSound;

    // --- НОВЫЕ ПЕРЕМЕННЫЕ ДЛЯ ДЫМА ---
    private GameObject smokePrefab;       // Шаблон эффекта
    private GameObject currentSmokeObject; // Живой объект дыма на игроке

    // --- НОВЫЕ ПЕРЕМЕННЫЕ ДЛЯ СМЕНЫ ЦВЕТА ---
    private SpriteRenderer characterSprite; // Ссылка на компонент спрайта игрока
    private Color originalColor = Color.white; // Сюда запомним исходный цвет персонажа

    // --- ПЕРЕМЕННЫЕ ДЛЯ ПОСТОЯННОГО УДЕРЖАНИЯ ЦВЕТА ---
    private Color activePoisonColor;       // Запоминаем текущий цвет яда, чтобы красить им каждый кадр
    private bool isPoisonActive = false;   // Флаг, который показывает, активен ли сейчас яд


    // Поправленный метод: теперь он принимает пятый параметр — префаб дыма
    public void StartPoison(int totalDamage, float interval, GameObject icon, AudioClip sound, GameObject smokeFX, Vector3 offset, Color targetColor)
    {
        health = GetComponent<Health>();
        audioSource = GetComponent<AudioSource>();
        damageRemaining = totalDamage;
        tickInterval = interval;
        iconUI = icon;
        poisonTickSound = sound;
        smokePrefab = smokeFX; // Запоминаем префаб

        // Запоминаем выбранный цвет и активируем флаг отравления для метода Update
        activePoisonColor = targetColor;
        isPoisonActive = true;

        // --- ЛОГИКА СМЕНЫ ЦВЕТА ПРИ СТАРТЕ ---
        // Ищем SpriteRenderer на игроке или в его дочерних объектах (обычно висит на визуале)
        characterSprite = GetComponentInChildren<SpriteRenderer>();
        if (characterSprite != null)
        {
            originalColor = characterSprite.color; // Запоминаем старый цвет (чтобы вернуть его потом)
            characterSprite.color = targetColor;   // Красим в ядовитый цвет!
        }

        if (iconUI != null)
        {
            iconUI.SetActive(true);
            countText = iconUI.GetComponentInChildren<TMP_Text>();
            UpdateUI();
        }

        // --- СОЗДАНИЕ ДЫМА ПРИ СТАРТЕ ---
        if (smokePrefab != null)
        {
            // Спавним дым в точке игрока и делаем его дочерним (передаем transform в конец)
            currentSmokeObject = Instantiate(smokePrefab, transform.position, Quaternion.identity, transform);

            // Теперь позиция берется из настроек цветка, а не из жесткого кода!
            currentSmokeObject.transform.localPosition = offset;
        }

        StartCoroutine(PoisonTickRoutine());
    }

    // --- МЕТОД ОБНОВЛЕНИЯ ЯДА ---
    // Вызывается из цветка, если игрок наступил на яд повторно
    public void RefreshPoison(int totalDamage, Vector3 offset, Color targetColor)
    {
        damageRemaining = totalDamage;
        UpdateUI();

        // Если игрок наступил на новый яд, обновляем сохраненный цвет
        activePoisonColor = targetColor;

        // Если игрок наступил на яд другого цвета, обновляем цвет спрайта
        if (characterSprite != null)
        {
            characterSprite.color = targetColor;
        }

        // Если дым почему-то пропал, возвращаем его
        if (currentSmokeObject == null && smokePrefab != null)
        {
            currentSmokeObject = Instantiate(smokePrefab, transform.position, Quaternion.identity, transform);
            // currentSmokeObject.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            currentSmokeObject.transform.localPosition = offset;
        }
    }

    // --- МЕТОД UPDATE ДЛЯ ПОБЕДЫ НАД АНИМАТОРОМ ---
    // Этот метод вызывается каждый кадр. Он принудительно возвращает спрайту ядовитый цвет,
    // если аниматор Unity пытается сбросить его обратно в белый во время ходьбы или покоя.
    void Update()
    {
        // Если игрок отравлен и игра не на паузе — принудительно удерживаем цвет яда
        if (isPoisonActive && Time.timeScale > 0)
        {
            if (characterSprite != null)
            {
                characterSprite.color = activePoisonColor;
            }
        }
    }

    IEnumerator PoisonTickRoutine()
    {
        while (damageRemaining > 0)
        {
            yield return new WaitForSeconds(tickInterval);

            // ЗАЩИТА: Если игра на паузе — урон не наносим, ждем дальше
            if (Time.timeScale == 0) continue;

            if (health != null && !health.IsDeadProperty)
            {
                health.TakeDamage(1, transform.position, gameObject);
                damageRemaining--;
                UpdateUI();

                if (audioSource != null && poisonTickSound != null)
                    audioSource.PlayOneShot(poisonTickSound);
            }
            else
            {
                // Если игрок погиб от других причин — выходим из цикла
                break;
            }
        }

        // Эффект закончился — убираем всё за собой
        CleanUp();
    }

    void UpdateUI()
    {
        if (countText != null) countText.text = damageRemaining.ToString();
    }

    // --- МЕТОД ОЧИСТКИ ЭФФЕКТОВ ---
    private void CleanUp()
    {
        // Выключаем флаг удержания цвета в Update, чтобы игрок мог снова стать белым
        isPoisonActive = false;

        if (iconUI != null) iconUI.SetActive(false);

        // Мгновенно удаляем дым с игрока, как только он исцелился
        if (currentSmokeObject != null)
        {
            Destroy(currentSmokeObject);
        }
        // --- ВОЗВРАЩАЕМ ЦВЕТ СПРАЙТА НАЗАД ---
        if (characterSprite != null)
        {
            characterSprite.color = originalColor; // Становится снова чистым и белым
        }

        Destroy(this);
    }

    // ЖЕЛЕЗНАЯ ЗАЩИТА: Если игрока удалит LevelManager при респавне, 
    // этот метод принудительно выключит иконку черепа на UI, чтобы она не зависла
    private void OnDestroy()
    {
        // Выключаем удержание цвета при уничтожении дебаффа
        isPoisonActive = false;

        if (iconUI != null) iconUI.SetActive(false);
        if (currentSmokeObject != null) Destroy(currentSmokeObject);
        // Подстраховка: возвращаем цвет, если дебафф удалился аварийно (например, при респавне)
        if (characterSprite != null)
        {
            characterSprite.color = originalColor;
        }
    }
}
