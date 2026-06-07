using UnityEngine;
using System.Collections;

public class CemeteryFlower : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int sphereReward = 4;
    [SerializeField] private float lifeTime = 5f;

    [Header("Ссылки")]
    [SerializeField] private Animator animator;

    private bool isCollected = false;

    void Start()
    {
        // При появлении анимация "Grow" должна стоять первой в Аниматоре
        StartCoroutine(LifeRoutine());
    }

    IEnumerator LifeRoutine()
    {
        // Ждем время жизни (минус время на анимацию увядания)
        yield return new WaitForSeconds(lifeTime);

        if (!isCollected)
        {
            animator.SetTrigger("Wither"); // Анимация увядания
            Destroy(gameObject, 1f); // Удаляем через секунду после начала увядания
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            PlayerStats stats = collision.GetComponentInParent<PlayerStats>();
            if (stats != null)
            {
                isCollected = true;
                stats.AddSphere(sphereReward);
                
                // Можешь добавить звук подбора или эффект частиц
                Destroy(gameObject);
            }
        }
    }
}

