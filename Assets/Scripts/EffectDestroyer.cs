using UnityEngine;

public class EffectDestroyer : MonoBehaviour
{
    [Header("Через сколько секунд удалить эффект?")]
    [SerializeField] private float lifetime = 0.5f; 

    void Start()
    {
        // Эта команда уничтожит объект через указанное время
        Destroy(gameObject, lifetime);
    }
}
