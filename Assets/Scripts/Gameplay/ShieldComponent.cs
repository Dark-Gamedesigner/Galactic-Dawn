using System;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

// TODO Adjust this class after Ship Configs
public class ShieldComponent : NetworkBehaviour
{
     #region Declaration and Initialization
     [Header("DefaultSettings")]
     [SerializeField] private int _defaultMaxShield = 100;
     [SerializeField] private float _defaultRegenDelay = 5f;
     [SerializeField] private float _defaultRegenPerSecond = 10f;

     private readonly SyncVar<int> _currentShield = new();

     private int _maxShield;
     private float _regenDelay;
     private float _regenPerSecond;
     private float _regenAccumulator;
     private float _regenCooldownRemaining;

     public int MaxShield => _maxShield;
     public int CurrentShield => _currentShield.Value;

     public event Action<int, int> OnShieldChanged;

     private void Awake()
     {
          _maxShield = Mathf.Max(0, _defaultMaxShield);
          _regenDelay = Mathf.Max(0f, _defaultRegenDelay);
          _regenPerSecond = Mathf.Max(0f, _defaultRegenPerSecond);
     }

     public void InitializeShield(int maxShield, float regenDelay, float regenPerSecond)
     {
          _maxShield = Mathf.Max(0, maxShield);
          _regenDelay = Mathf.Max(0f, regenDelay);
          _regenPerSecond = Mathf.Max(0f, regenPerSecond);
          _regenAccumulator = 0f;
          _regenCooldownRemaining = 0f;

          if (IsServerInitialized) _currentShield.Value = _maxShield;
     }
     #endregion


     #region ServerInit
     public override void OnStartServer()
     {
          base.OnStartServer();
          _currentShield.Value = _maxShield;
          _currentShield.OnChange += HandleShieldChanged;
     }

     public override void OnStopServer()
     {
          base.OnStopServer();
          _currentShield.OnChange -= HandleShieldChanged;
     }

     public override void OnStartClient()
     {
          base.OnStartClient();
          _currentShield.OnChange += HandleShieldChanged;
          OnShieldChanged?.Invoke(_currentShield.Value, _maxShield);
     }

     public override void OnStopClient()
     {
          base.OnStopClient();
          _currentShield.OnChange -= HandleShieldChanged;
     }
     #endregion


     #region Handling
     private void HandleShieldChanged(int prev, int next, bool asServer)
     {
          OnShieldChanged?.Invoke(next, _maxShield);
     }

     private void Update()
     {
          if (!IsServerInitialized) return;
          if (_maxShield <= 0 || _regenPerSecond <= 0f || _currentShield.Value >= _maxShield) return;

          if (_regenCooldownRemaining > 0f)
          {
               _regenCooldownRemaining -= Time.deltaTime;
               return;
          }

          _regenAccumulator += _regenPerSecond * Time.deltaTime;
          int wholePoints = Mathf.FloorToInt(_regenAccumulator);
          if (wholePoints > 0)
          {
               _regenAccumulator -= wholePoints;
               _currentShield.Value = Mathf.Min(_maxShield, _currentShield.Value + wholePoints);
          }
     }

     public int AbsorbDamage(int incomingDamage)
     {
          if (!IsServerInitialized || incomingDamage <= 0) return incomingDamage;

          _regenCooldownRemaining = _regenDelay;
          _regenAccumulator = 0f;

          int current = _currentShield.Value;
          if (current <= 0) return incomingDamage;

          int absorbed = Mathf.Min(current, incomingDamage);
          _currentShield.Value = current - absorbed;

          return incomingDamage - absorbed;
     }
     #endregion
}