using UnityEngine;
using TMPro;

public class UITextUpdate : MonoBehaviour
{
    // Создаем список типов UI
    public enum UIType { Health, Spheres, Ammo }

    [Header("Настройки типа")]
    [SerializeField] private UIType type; // Выпадающий список в инспекторе
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private string prefix = ""; 

    [Header("Цвета")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color criticalHealthColor = Color.red;
    [SerializeField] private Color goldWinColor = new Color(1f, 0.84f, 0f);

    public void UpdateValue(int newValue)
    {
        if (targetText == null) return;

        // 1. Всегда обновляем текст
        targetText.text = prefix + newValue.ToString();

        // 2. Логика смены цвета через switch (самый быстрый и чистый вариант)
        switch (type)
        {
            case UIType.Health:
                // Красим в красный только если это ХП и их мало
                targetText.color = (newValue <= 1) ? criticalHealthColor : normalColor;
                break;

            case UIType.Spheres:
                // Красим в золотой только если это сферы и их много
                targetText.color = (newValue >= 30) ? goldWinColor : normalColor;
                break;

            case UIType.Ammo:
                // Патроны всегда обычного цвета (или добавь свою логику)
                targetText.color = normalColor;
                break;
        }
    }
}


