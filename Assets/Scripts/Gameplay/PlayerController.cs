using System;
using UnityEngine;
using FishNet.Object;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(MovementComponent))]
public class PlayerController : NetworkBehaviour
{
     [Header("References")]
     [SerializeField] private PlayerInputReader _inputReader;
     [SerializeField] private MovementComponent _movementComponent;
     [SerializeField] private ShootComponent _shootComponent;

     // Add Component references here
     [SerializeField] private Transform _crosshairTransform;
     [SerializeField] private Transform _cameraTargetTransform;

     [Header("Crosshair Settings")]
     [SerializeField][Range(0f, 1f)] private float _cameraLeadWeight = 0.25f;
     [SerializeField] private float _maxCrosshairDistance = 6f;
     private Camera _mainCamera;

     private void Awake()
     {
          if (_inputReader == null) _inputReader = GetComponent<PlayerInputReader>();
          if (_movementComponent == null) _movementComponent = GetComponent<MovementComponent>();
          if (_shootComponent == null) _shootComponent = GetComponent<ShootComponent>();
     }
     public override void OnStartClient()
     {
          base.OnStartClient();
          if (!IsOwner)
          {
               enabled = false;
               return;
          }
          // Assign camera
          _mainCamera = Camera.main;

          if (_inputReader != null)
          {
               _inputReader.OnAttackTriggered += HandleAttack;
          }
     }
     
     public override void OnStopClient()
     {
          base.OnStopClient();
          if (_inputReader != null) _inputReader.OnAttackTriggered -= HandleAttack;
     }

     private void Update()
     {
          if (!IsOwner || _inputReader == null) return;

          Vector2 moveInput = _inputReader.MoveInput;
          Vector3 aimWorldPos = UpdateCrosshairPosition(_inputReader.LookInput);
          UpdateCameraTarget(aimWorldPos);

          Vector3 aimDirection = aimWorldPos - transform.position;
          aimDirection.z = 0f;
          if (aimDirection.sqrMagnitude >= 0.001f) aimDirection.Normalize();
          else aimDirection = transform.up;

          // Pass on these inputs to movement component once set up
          _movementComponent.SetMoveInput(moveInput);
          _movementComponent.SetAimDirection(aimDirection);
          
     }

     private Vector3 UpdateCrosshairPosition(Vector2 lookInput)
     {
          if (_mainCamera == null) _mainCamera = Camera.main;
          if (_mainCamera == null) return transform.position + transform.up * 5f;

          Plane xyPlane = new(Vector3.forward, new Vector3(0f, 0f, transform.position.z));
          Ray ray = _mainCamera.ScreenPointToRay(new Vector3(lookInput.x, lookInput.y, 0f));

          Vector3 targetPos;
          if (xyPlane.Raycast(ray, out float enterDistance))
          {
               targetPos = ray.GetPoint(enterDistance);
               targetPos.z = transform.position.z;
          }
          else
          {
               targetPos = transform.position + transform.up * 5f;
          }

          if (_crosshairTransform != null) _crosshairTransform.position = targetPos;

          return targetPos;
     }
     private void UpdateCameraTarget(Vector3 aimWorldPos)
     {
          if (_cameraTargetTransform == null) return;

          Vector3 offset = aimWorldPos - transform.position;
          offset.z = 0f;

          if (offset.magnitude > _maxCrosshairDistance) offset = offset.normalized * _maxCrosshairDistance;

          Vector3 targetPos = transform.position + offset * _cameraLeadWeight;
          targetPos.z = _cameraTargetTransform.position.z;
          _cameraTargetTransform.position = targetPos;
     }
     private void HandleAttack()
     {
          _shootComponent.ExecuteShot();
     }

}
