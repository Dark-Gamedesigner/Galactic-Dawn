using System;
using UnityEngine;
using FishNet.Object;
using UnityEngine.InputSystem;

public class PlayerInputReader : NetworkBehaviour, InputSystem_Actions.IPlayerActions
{
     public Vector2 MoveInput { get; private set; }
     public Vector2 LookInput { get; private set; }
     private InputSystem_Actions _inputActions;

     public event Action OnAttackTriggered;

     public override void OnStartClient()
     {
          base.OnStartClient();
          if (!IsOwner) return;

          _inputActions = new();
          _inputActions.Player.AddCallbacks(this);
          _inputActions.Player.Enable();
     }
     public override void OnStopClient()
     {
          base.OnStopClient();
          if (_inputActions == null) return;
          _inputActions.Player.RemoveCallbacks(this);
          _inputActions.Player.Disable();
          _inputActions.Dispose();
     }

     #region InputActions
     public void OnLook(InputAction.CallbackContext context)
     {
          LookInput = context.ReadValue<Vector2>();
     }

     public void OnMove(InputAction.CallbackContext context)
     {
          MoveInput = context.ReadValue<Vector2>();
     }
     public void OnAttack(InputAction.CallbackContext context)
     {
          if (context.performed) OnAttackTriggered?.Invoke();
     }

     public void OnInteract(InputAction.CallbackContext context)
     {

     }

     public void OnCrouch(InputAction.CallbackContext context)
     {

     }

     public void OnJump(InputAction.CallbackContext context)
     {

     }

     public void OnPrevious(InputAction.CallbackContext context)
     {

     }

     public void OnNext(InputAction.CallbackContext context)
     {

     }

     public void OnSprint(InputAction.CallbackContext context)
     {

     }
     #endregion
}