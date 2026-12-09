using UnityEngine;
using FishNet.Object;

[RequireComponent(typeof(Rigidbody))]
public class MovementComponent : NetworkBehaviour
{
     [Header("Settings")]
     [SerializeField] private float _acceleration = 18f;
     [SerializeField] private float _maxSpeed = 12f;
     [SerializeField] private float _turnSpeed = 540f;

     private Rigidbody _rb;
     private Vector3 _moveForce;
     private Vector3 _aimDirection;

     private void Awake() 
     {
          _rb = GetComponent<Rigidbody>();
     }

     public void SetMoveInput(Vector2 moveInput)
     {
          Vector2 clamped = Vector2.ClampMagnitude(moveInput, 1f);
          _moveForce = new Vector3(clamped.x, clamped.y, 0f) * _acceleration;
     }
     public void SetAimDirection(Vector3 aimDirection)
     {
          aimDirection.z = 0f;
          if(aimDirection.sqrMagnitude > 0.001f) _aimDirection = aimDirection.normalized;
     }

     public void ServerSetInput(Vector2 moveInput, Vector3 aimDirection)
     {
          if (!IsServerInitialized) return;
          SetMoveInput(moveInput);
          SetAimDirection(aimDirection);   
     }
     private void FixedUpdate()
     {
          if (!IsServerInitialized) return;
          // Adding Force to a ship
          if (_moveForce.sqrMagnitude > 0f) 
               _rb.AddForce(_moveForce, ForceMode.Force);
          // Clamping max Veloctiy
          if (_maxSpeed > 0f && _rb.linearVelocity.sqrMagnitude > _maxSpeed * _maxSpeed) 
               _rb.linearVelocity = _rb.linearVelocity.normalized * _maxSpeed;
          // Set Rotation
          if (_aimDirection.sqrMagnitude > 0f)
          {
               Quaternion targetRot = Quaternion.LookRotation(Vector3.forward, _aimDirection);
               _rb.MoveRotation(Quaternion.RotateTowards(_rb.rotation, targetRot, _turnSpeed * Time.fixedDeltaTime));
          }
     }
}
