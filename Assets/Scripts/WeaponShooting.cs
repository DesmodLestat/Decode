using UnityEngine;
using UnityEngine.Events; // Для передачи данных в UI
using UnityEngine.EventSystems;

public class WeaponShooting : MonoBehaviour
{
    [Header("Ссылки")]
    private PlayerInputHandler playerInput;
    private AudioSource audioSource; // Ссылка на динамик

    [Header("Настройки патронов")]
    [SerializeField] private int maxAmmo = 12;
    private int currentAmmo;

    [Header("Звуки")]
    [SerializeField] private AudioClip emptyClipSound; // Звук пустого клика
    [SerializeField] private AudioClip reloadSound;    // Звук покупки патронов

    // Событие для обновления UI (как у здоровья и сфер)
    public UnityEvent<int> onAmmoChanged;

    [Header("Настройки стрельбы")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;

    [Header("Эффекты")]
    [SerializeField] private GameObject muzzleFlashPrefab; // Префаб вспышки
    [SerializeField] private AudioClip shootSound;        // Файл звука выстрела

    [Header("Эффект отдачи")]
    [SerializeField] private Transform weaponVisual;
    [SerializeField] private float recoilDistance = 0.2f;
    [SerializeField] private float recoilSpeed = 10f;

    private float nextFireTime;
    private Vector3 originalLocalPosition;

    void Awake()
    {
        playerInput = GetComponentInParent<PlayerInputHandler>();
        audioSource = GetComponent<AudioSource>(); // Берем AudioSource с оружия
    }

    void Start()
    {
        currentAmmo = maxAmmo;
        onAmmoChanged.Invoke(currentAmmo); // Обновляем UI при старте

        if (weaponVisual != null) originalLocalPosition = weaponVisual.localPosition;
    }

    void Update()
    {
        // 1. Блокировка при паузе или конце игры
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty) return;

        // Если мы нажали мышкой по кнопке интерфейса — не стрелять!
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (playerInput.IsShooting && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                Shoot();
                currentAmmo--; // Тратим патрон
                onAmmoChanged.Invoke(currentAmmo); // Обновляем UI
                nextFireTime = Time.time + fireRate; // Перенес сюда, чтобы клик без патронов имел свою задержку
            }
            else
            {
                // Если патронов 0 - играем звук "клик"
                if (emptyClipSound != null)
                {
                    audioSource.PlayOneShot(emptyClipSound);
                }
            }
            nextFireTime = Time.time + fireRate;
        }


        if (weaponVisual != null)
        {
            weaponVisual.localPosition = Vector3.Lerp(weaponVisual.localPosition, originalLocalPosition, Time.deltaTime * recoilSpeed);
        }
    }

    // Метод для пополнения патронов (вызывает PlayerEconomy)
    public bool AddAmmo(int amount)
    {
        if (currentAmmo >= maxAmmo) return false; // Магазин полон

        currentAmmo += amount;
        currentAmmo = Mathf.Clamp(currentAmmo, 0, maxAmmo);
        onAmmoChanged.Invoke(currentAmmo);

        // ДОБАВЛЯЕМ ЗВУК ПОКУПКИ:
        if (reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
        return true;
    }

    private void Shoot()
    {
        // 1. Спавн пули
        // Instantiate(bulletPrefab, firePoint.position, transform.rotation);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        Projectile projectileScript = bullet.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            // transform.root.gameObject — это самый верхний объект в иерархии (наш Player)
            projectileScript.SetOwner(transform.root.gameObject);
        }

        // 2. Спавн вспышки (в точке firePoint, как дочерний объект, чтобы она двигалась с пушкой)
        if (muzzleFlashPrefab != null)
        {
            Instantiate(muzzleFlashPrefab, firePoint.position, transform.rotation, firePoint);
        }

        // 3. Звук выстрела
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound); // PlayOneShot позволяет звукам накладываться
        }

        // 4. Отдача
        if (weaponVisual != null)
        {
            weaponVisual.localPosition -= new Vector3(recoilDistance, 0, 0);
        }
    }
}
