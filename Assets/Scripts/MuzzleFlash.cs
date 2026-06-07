using UnityEngine;

public class MuzzleFlash : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.1f; // Как долго видна вспышка

    void Start()
    {
        // Вспышка появляется и через мгновение исчезает
        Destroy(gameObject, lifetime);
    }
}
