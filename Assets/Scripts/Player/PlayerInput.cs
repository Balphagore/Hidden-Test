using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInput : MonoBehaviour, PlayerInputActions.IPlayerActions
{
    private PlayerInputActions _inputActions;
    private bool _isInitialized = false;
    private bool _isActive = false;

    public event Action OnExitPressed;

    public void Initialize()
    {
        if (_isInitialized) return;

        _inputActions = new PlayerInputActions();
        _inputActions.Player.SetCallbacks(this);

        _isInitialized = true;
    }

    public void Activate()
    {
        if (!_isInitialized || _isActive) return;

        _inputActions.Player.Enable();
        _isActive = true;
    }

    public void Deactivate()
    {
        if (!_isActive) return;

        _inputActions.Player.Disable();
        _isActive = false;
    }

    private void OnDestroy()
    {
        Deactivate();
        _inputActions?.Dispose();
    }

    public void OnExit(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            HandleExit();
        }
    }

    private void HandleExit()
    {
        OnExitPressed?.Invoke();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}