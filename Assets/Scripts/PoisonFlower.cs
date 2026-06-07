using UnityEngine;
using System.Collections;

public class PoisonFlower : MonoBehaviour
{
    [Header("Настройки яда")]
    [SerializeField] private int totalPoisonDamage = 3;
    [SerializeField] private float timeBetweenTicks = 7f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private AudioClip poisonSound;

    [Header("Ссылки")]
    [SerializeField] private Animator animator;

    [Header("Визуальные эффекты")]
    [SerializeField] private GameObject poisonSmokePrefab; // Перетащи сюда префаб частиц в Инспекторе
    [SerializeField] private Vector3 smokeOffset = new Vector3(0f, 0f, 0f); // Новое поле! Настраивай X, Y, Z в инспекторе
    [SerializeField] private Color poisonColor = new Color(0.5f, 1f, 0.5f, 1f); // По умолчанию бледно-зеленый

    private bool isCollected = false;

    void Start()
    {
        StartCoroutine(LifeRoutine());
    }

    IEnumerator LifeRoutine()
    {
        yield return new WaitForSeconds(lifeTime);
        if (!isCollected)
        {
            if (animator != null) animator.SetTrigger("Wither");
            Destroy(gameObject, 1f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;

        if (collision.CompareTag("Player"))
        {
            isCollected = true;

            LevelManager lm = FindObjectOfType<LevelManager>();
            GameObject icon = (lm != null) ? lm.GetPoisonIcon(collision.name) : null;

            PoisonDebuff oldDebuff = collision.GetComponent<PoisonDebuff>();

            if (oldDebuff == null)
            {
                // Если отравлен впервые: передаем offset шестым параметром
                PoisonDebuff debuff = collision.gameObject.AddComponent<PoisonDebuff>();
                debuff.StartPoison(totalPoisonDamage, timeBetweenTicks, icon, poisonSound, poisonSmokePrefab, smokeOffset, poisonColor);
            }
            else
            {
                // --- ИСПРАВЛЕНИЕ ТУТ ---
                // Если отравлен повторно: теперь передаем в RefreshPoison и урон, и наш smokeOffset!
                oldDebuff.RefreshPoison(totalPoisonDamage, smokeOffset, poisonColor);
            }

            Destroy(gameObject);
        }
    }

}

