using UnityEngine;
using System.Collections;

public class SimpleFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color flashColor = Color.white; // Цвет мигания
    [SerializeField] private float duration = 0.1f;         // Длительность мигания

    private Color originalColor;
    private Coroutine flashCoroutine;

    void Awake()
    {
        // Запоминаем изначальный цвет спрайта (обычно белый)
        if (spriteRenderer != null) originalColor = spriteRenderer.color;
    }

    // Метод, который мы будем вызывать при получении урона
    public void Flash()
    {
        // Если уже мигаем — останавливаем старое мигание и начинаем заново
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // Меняем цвет на цвет вспышки
        spriteRenderer.color = flashColor;

        // Ждем долю секунды
        yield return new WaitForSeconds(duration);

        // Возвращаем как было
        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }
}

