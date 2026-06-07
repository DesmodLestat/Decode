using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float delay = 0.5f; // Длительность анимации крови
    void Start() => Destroy(gameObject, delay);
}
