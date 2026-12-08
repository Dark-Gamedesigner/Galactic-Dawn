using System;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

// TODO Adjust this class after Ship Configs
public class HealthComponent : NetworkBehaviour
{
     #region Declaration and Initialization
     [Header("DefaultSettings")]
     [SerializeField] private int _defaultMaxHealth = 100;

     private readonly SyncVar<int> _currentHealth = new();
     private ShieldComponent _shield;
     private bool _isDead;
     private int _maxHealth;

     public int MaxHealth => _maxHealth;
     public int CurrentHealth => _currentHealth.Value;
     public bool IsDead => _isDead;

     public event Action<int, int> OnHealthChanged;
     public event Action OnDied;

     private void Awake()
     {
          _shield = GetComponent<ShieldComponent>();
          _maxHealth = Mathf.Max(1, _defaultMaxHealth);
     }

     public void InitializeHealth(int maxHealth)
     {
          if (maxHealth > 0) _maxHealth = maxHealth;
          if (IsServerInitialized)
          {
               _isDead = false;
               _currentHealth.Value = _maxHealth;
          }
     }
     #endregion


     #region ServerInit
     public override void OnStartServer()
     {
          base.OnStartServer();
          _isDead = false;
          _currentHealth.Value = _maxHealth;
          _currentHealth.OnChange += HandleHealthChanged;
     }

     public override void OnStopServer()
     {
          base.OnStopServer();
          _currentHealth.OnChange -= HandleHealthChanged;
     }

     public override void OnStartClient()
     {
          base.OnStartClient();
          _currentHealth.OnChange += HandleHealthChanged;
          OnHealthChanged?.Invoke(_currentHealth.Value, _maxHealth);
     }

     public override void OnStopClient()
     {
          base.OnStopClient();
          _currentHealth.OnChange -= HandleHealthChanged;
     }
     #endregion


     #region Handling
     private void HandleHealthChanged(int prev, int next, bool asServer)
     {
          OnHealthChanged?.Invoke(next, _maxHealth);
     }

     public void ApplyDamage(int amount)
     {
          if (!IsServerInitialized || _isDead || amount <= 0) return;

          int remaining = amount;
          if (_shield != null && _shield.CurrentShield > 0)
          {
               remaining = _shield.AbsorbDamage(remaining);
               if (remaining <= 0) return;
          }

          _currentHealth.Value = Mathf.Max(0, _currentHealth.Value - remaining);

          if (_currentHealth.Value <= 0)
          {
               _isDead = true;
               OnDied?.Invoke();
          }
     }

     public void Heal(int amount)
     {
          if (!IsServerInitialized || _isDead || amount <= 0) return;
          _currentHealth.Value = Mathf.Min(_maxHealth, _currentHealth.Value + amount);
     }
     #endregion
}