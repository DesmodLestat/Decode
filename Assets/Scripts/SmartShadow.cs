using UnityEngine;

public class SmartShadow : MonoBehaviour
{
    [SerializeField] private Transform owner; // Кто хозяин тени (игрок или зомби)
    [SerializeField] private Vector3 offset = new Vector3(0, -0.1f, 0); // Смещение тени к ногам

    void LateUpdate() // LateUpdate работает после того, как персонаж передвинулся
    {
        if (owner != null)
        {
            // Тень всегда следует за позицией хозяина, но сохраняет свой поворот
            transform.position = owner.position + offset;
            transform.rotation = Quaternion.identity; // Тень никогда не вращается
        }
    }

    public void HideShadow() => gameObject.SetActive(false); // Метод, чтобы спрятать тень
}

