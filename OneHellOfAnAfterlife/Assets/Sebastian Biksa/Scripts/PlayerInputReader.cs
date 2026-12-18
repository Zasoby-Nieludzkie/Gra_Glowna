using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, PlayerInputActions.IPlayerActions
{

    public bool IsSprinting { get;private set; }
    public Vector2 MoveInput{get;private set;}
    public event Action OnJumpPressed;
    
    private PlayerInputActions inputActions;

    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new PlayerInputActions();
            inputActions.Player.SetCallbacks(this);
        }
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions?.Player.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    public void OnSprint(InputAction.CallbackContext cntxt)
    {
        IsSprinting = cntxt.ReadValueAsButton();
    }

    public void OnMovement(InputAction.CallbackContext cntxt)
    
    {
        MoveInput = cntxt.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext cntxt)
    {
        if (cntxt.performed)
        {
            OnJumpPressed?.Invoke();
        }
    }
}
