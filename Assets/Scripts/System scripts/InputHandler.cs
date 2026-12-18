using System;
using UnityEngine;

[Serializable]
public struct PlayerInput
{
    public Vector2 Move;

    public Vector2 AimDirection;

    public bool JumpPressed;

    public bool JumpHeld;

    public bool JumpReleased;

    public bool Throw;

    public bool DashPressed;

    public bool AimButton;

    public bool RecallPressed;

    public bool InventoryButtonPressed;
}

public class InputHandler : MonoBehaviour
{
    PlayerActions _inputActions;

    public bool UsingKeyBoard;

    [SerializeField] float leftStickDeadZone = 0.6f;
    [SerializeField] float rightStickDeadZone = 0.1f;

    void Start()
    {
        _inputActions = new PlayerActions();
        _inputActions.Enable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    public PlayerInput GetPlayerInput()
    {
        PlayerActions.GamePlayActions input = _inputActions.GamePlay;

        PlayerInput playerInput = new PlayerInput()
        {
            Move = input.Move.ReadValue<Vector2>(),

            JumpPressed = input.Jump.WasPressedThisFrame(),
            JumpHeld = input.Jump.IsPressed(),
            JumpReleased = input.Jump.WasReleasedThisFrame(),

            Throw = input.Throw.WasPressedThisFrame(),
            DashPressed = input.Dash.WasPressedThisFrame(),
            AimDirection = input.AimDirection.ReadValue<Vector2>(),
            InventoryButtonPressed = input.Inventory.WasPressedThisFrame(),

            RecallPressed = input.Recall.WasPressedThisFrame(),

            AimButton = input.AimButton.IsPressed(),
        };


        if (playerInput.Move.sqrMagnitude < leftStickDeadZone)
        {
            playerInput.Move = Vector2.zero;
        }

        if (playerInput.AimDirection.sqrMagnitude < rightStickDeadZone)
        {
            playerInput.AimDirection = Vector2.zero;
        }

        return playerInput;
    }
}
