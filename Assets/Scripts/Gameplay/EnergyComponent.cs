using System;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

// TODO Adjust this class after Ship Configs
public class EnergyComponent : NetworkBehaviour
{
     #region Declaration and Initialization
     [Header("DefaultSettings")]
     [SerializeField] private float _defaultMaxEnergy = 100f;
     [SerializeField] private float _defaultRegenPerSecond = 10f;
     [SerializeField] private float _defaultRegenDelay = 1f;

     private readonly SyncVar<float> _currentEnergy = new();

     private float _maxEnergy;
     private float _regenPerSecond;
     private float _regenDelay;
     private float _regenDelayRemaining;
     private float _syncTimer;

     public float MaxEnergy => _maxEnergy;
     public float CurrentEnergy => _currentEnergy.Value;

     public event Action<float, float> OnEnergyChanged;

     private void Awake()
     {
          _maxEnergy = Mathf.Max(0f, _defaultMaxEnergy);
          _regenPerSecond = Mathf.Max(0f, _defaultRegenPerSecond);
          _regenDelay = Mathf.Max(0f, _defaultRegenDelay);
     }

     public void InitializeEnergy(float maxEnergy, float regenPerSecond, float regenDelay)
     {
          _maxEnergy = Mathf.Max(0f, maxEnergy);
          _regenPerSecond = Mathf.Max(0f, regenPerSecond);
          _regenDelay = Mathf.Max(0f, regenDelay);
          _regenDelayRemaining = 0f;
          _syncTimer = 0f;

          if (IsServerInitialized) _currentEnergy.Value = _maxEnergy;
     }
     #endregion


     #region ServerInit
     public override void OnStartServer()
     {
          base.OnStartServer();
          _currentEnergy.Value = _maxEnergy;
          _currentEnergy.OnChange += HandleEnergyChanged;
     }

     public override void OnStopServer()
     {
          base.OnStopServer();
          _currentEnergy.OnChange -= HandleEnergyChanged;
     }

     public override void OnStartClient()
     {
          base.OnStartClient();
          _currentEnergy.OnChange += HandleEnergyChanged;
          OnEnergyChanged?.Invoke(_currentEnergy.Value, _maxEnergy);
     }

     public override void OnStopClient()
     {
          base.OnStopClient();
          _currentEnergy.OnChange -= HandleEnergyChanged;
     }
     #endregion


     #region Handling 
     private void HandleEnergyChanged(float prev, float next, bool asServer)
     {
          OnEnergyChanged?.Invoke(next, _maxEnergy);
     }

     private void Update()
     {
          if (!IsServerInitialized) return;
          if (_maxEnergy <= 0f || _regenPerSecond <= 0f || _currentEnergy.Value >= _maxEnergy) return;

          if (_regenDelayRemaining > 0f)
          {
               _regenDelayRemaining -= Time.deltaTime;
               return;
          }

          _syncTimer += Time.deltaTime;
          if (_syncTimer >= 0.1f)
          {
               float gained = _regenPerSecond * _syncTimer;
               _syncTimer = 0f;
               _currentEnergy.Value = Mathf.Min(_maxEnergy, _currentEnergy.Value + gained);
          }
     }

     public bool TrySpendEnergy(float amount)
     {
          if (!IsServerInitialized) return false;
          if (amount <= 0f) return true;
          if (_currentEnergy.Value < amount) return false;

          _currentEnergy.Value -= amount;
          _regenDelayRemaining = _regenDelay;
          _syncTimer = 0f;
          return true;
     }

     public void RefundEnergy(float amount)
     {
          if (!IsServerInitialized || amount <= 0f) return;
          _currentEnergy.Value = Mathf.Min(_maxEnergy, _currentEnergy.Value + amount);
     }
     #endregion
}