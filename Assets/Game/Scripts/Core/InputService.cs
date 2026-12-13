using System;
using Game.Scripts.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class InputService : IInputService, IInitializable, IDisposable
{
    private readonly InputActions input = new();

    private Vector2 direction;
    private bool isUsing;

    public event Action JumpPressed;
    public event Action<Vector2> LookPerformed;
    public event Action UseToolPressed;
    public event Action UseObjPressed; // Реализовали недостающее событие из интерфейса

    public Vector2 Direction => direction;
    public bool IsUsing => isUsing;

    private void SubscribeToEvents()
    {
        input.Enable();

        input.Player.Walking.started += OnMove;
        input.Player.Walking.performed += OnMove;
        input.Player.Walking.canceled += OnMove;
        input.Player.Jump.started += OnJump;
        input.Player.UseTool.started += OnUse;
        input.Player.UseTool.canceled += OnUse;
        input.Player.Look.performed += OnLook;
        input.Player.UseObj.started += OnUseObj; // Подписка на экшен взаимодействия
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        JumpPressed?.Invoke();
    }

    private void OnUse(InputAction.CallbackContext context)
    {
        isUsing = context.ReadValueAsButton();

        if (context.started)
        {
            UseToolPressed?.Invoke();
        }
    }

    private void OnUseObj(InputAction.CallbackContext context)
    {
        UseObjPressed?.Invoke();
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        LookPerformed?.Invoke(context.ReadValue<Vector2>());
    }

    private void UnsubscribeFromEvents()
    {
        input.Player.Walking.started -= OnMove;
        input.Player.Walking.performed -= OnMove;
        input.Player.Walking.canceled -= OnMove;
        input.Player.Jump.started -= OnJump;
        input.Player.UseTool.started -= OnUse;
        input.Player.UseTool.canceled -= OnUse;
        input.Player.Look.performed -= OnLook;
        input.Player.UseObj.started -= OnUseObj; // Обязательно отписываемся

        input.Disable();
    }

    public void Dispose()
    {
        UnsubscribeFromEvents();
    }

    public void Initialize()
    {
        Cursor.lockState = CursorLockMode.Locked;
        SubscribeToEvents();
    }
}
