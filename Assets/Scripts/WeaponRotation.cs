using UnityEngine;

public class WeaponRotation : MonoBehaviour
{
    [SerializeField] private Transform weaponPivot; // Точка вращения (центр игрока)
    private PlayerInputHandler playerInput;
    private Vector2 lastMoveDirection = Vector2.right; // Направление по умолчанию

    void Awake()
    {
        playerInput = GetComponentInParent<PlayerInputHandler>();
    }

    void Update()
    {

        // Если VersusManager существует и игра окончена — выходим и ничего не крутим
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty)
        {
            return;
        }
        Vector2 currentDir = playerInput.MoveDirection;

        // Если игрок движется, обновляем последнее направление
        if (currentDir.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = currentDir;
        }

        // Рассчитываем угол поворота в градусах
        float angle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;

        // Поворачиваем Pivot (ось) оружия
        weaponPivot.rotation = Quaternion.Euler(0, 0, angle);

        // ЛОГИКА ОТРАЖЕНИЯ (Flip)
        // Чтобы пушка не оказывалась "вверх ногами", когда смотрим влево
        Vector3 weaponScale = Vector3.one;
        if (angle > 90 || angle < -90)
        {
            weaponScale.y = -1f; // Зеркалим по вертикали
        }
        else
        {
            weaponScale.y = 1f;
        }
        weaponPivot.localScale = weaponScale;
    }
}
