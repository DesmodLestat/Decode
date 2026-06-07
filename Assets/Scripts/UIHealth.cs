using UnityEngine;
using TMPro; // Работа с TextMeshPro

public class UIHealth : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;

    // Этот метод мы свяжем со скриптом Health через инспектор
    public void UpdateHealthDisplay(int currentHealth)
    {
        healthText.text = "HP: " + currentHealth.ToString();
    }
}
