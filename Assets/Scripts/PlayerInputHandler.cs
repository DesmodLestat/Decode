using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public enum PlayerNumber { Player1, Player2 }
    public PlayerNumber playerNumber;

    public Vector2 MoveDirection { get; private set; }
    public bool IsShooting { get; private set; }

    // ЭТИ ПЕРЕМЕННЫЕ ТЕПЕРЬ ОДНОРАЗОВЫЕ (сбрасываются после использования)
    public bool BuyHealthJustPressed { get; private set; }
    public bool BuyAmmoJustPressed { get; private set; }

    // Служебные флаги для защиты от многократного срабатывания
    private bool buyHealthConsumed = true;
    private bool buyAmmoConsumed = true;

    void Update()
    {
        // Проверяем, закончена ли игра или на паузе (через Time.timeScale)
        // Если да — принудительно обнуляем направление движения и стрельбу
        if ((VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty) || Time.timeScale == 0)
        {
            MoveDirection = Vector2.zero;
            IsShooting = false;
            BuyHealthJustPressed = false;
            BuyAmmoJustPressed = false;
            return;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // ЕСЛИ ИГРА ОКОНЧЕНА — ИГНОРИРУЕМ ЛЮБЫЕ НАЖАТИЯ И СТИКИ
        if (VersusManager.Instance != null && VersusManager.Instance.IsGameEndedProperty)
        {
            MoveDirection = Vector2.zero;
            return;
        }
        MoveDirection = context.ReadValue<Vector2>();
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed) IsShooting = true;
        if (context.canceled) IsShooting = false;
    }

    public void OnBuyHealth(InputAction.CallbackContext context)
    {
        // context.started срабатывает ТОЛЬКО в момент нажатия (один раз!)
        if (context.started)
        {
            BuyHealthJustPressed = true;
            buyHealthConsumed = false;
        }
    }

    public void OnBuyAmmo(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            BuyAmmoJustPressed = true;
            buyAmmoConsumed = false;
        }
    }

    // Этот метод нужно вызывать ПОСЛЕ того, как ты использовал кнопку
    public void ConsumeBuyHealth()
    {
        if (!buyHealthConsumed)
        {
            BuyHealthJustPressed = false;
            buyHealthConsumed = true;
        }
    }

    public void ConsumeBuyAmmo()
    {
        if (!buyAmmoConsumed)
        {
            BuyAmmoJustPressed = false;
            buyAmmoConsumed = true;
        }
    }

    // Защита: на всякий случай сбрасываем в конце кадра
    private void LateUpdate()
    {
        if (buyHealthConsumed) BuyHealthJustPressed = false;
        if (buyAmmoConsumed) BuyAmmoJustPressed = false;
    }
}