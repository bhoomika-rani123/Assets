using System;
using System.Collections;
using UnityEngine;

namespace StrikeForce.Player
{
    /// <summary>
    /// Simple health and respawn system for the STRIKE FORCE player.
    /// Fires events so HUD and game-mode scripts can react without tight coupling.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private int currentHealth = 100;

        [Header("Respawn")]
        [SerializeField] private float respawnDelay = 2f;
        [SerializeField] private Transform respawnPoint;

        [Header("Debug Testing")]
        [SerializeField] private bool allowDebugDamageKey = true;
        [SerializeField] private int debugDamageAmount = 25;
        [SerializeField] private KeyCode debugDamageKey = KeyCode.K;

        private CharacterController _controller;
        private PlayerController _playerController;
        private FirstPersonCamera _firstPersonCamera;
        private Vector3 _initialPosition;
        private Quaternion _initialRotation;
        private bool _isDead;

        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;
        public bool IsDead => _isDead;

        public event Action<int, int> OnHealthChanged;
        public event Action OnDied;
        public event Action OnRespawned;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _playerController = GetComponent<PlayerController>();
            _firstPersonCamera = GetComponentInChildren<FirstPersonCamera>();

            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
            currentHealth = maxHealth;
        }

        private void Start()
        {
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void Update()
        {
            if (allowDebugDamageKey && !_isDead && Input.GetKeyDown(debugDamageKey))
            {
                TakeDamage(debugDamageAmount);
            }
        }

        /// <summary>Applies damage to the player and triggers respawn if health reaches zero.</summary>
        public void TakeDamage(int amount)
        {
            if (_isDead || amount <= 0)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth == 0)
            {
                Die();
            }
        }

        /// <summary>Restores health up to maxHealth.</summary>
        public void Heal(int amount)
        {
            if (_isDead || amount <= 0)
            {
                return;
            }

            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        /// <summary>Sets the transform used when respawning.</summary>
        public void SetRespawnPoint(Transform point)
        {
            respawnPoint = point;
        }

        private void Die()
        {
            _isDead = true;
            if (_playerController != null)
            {
                _playerController.enabled = false;
            }

            OnDied?.Invoke();
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSeconds(respawnDelay);
            RespawnNow();
        }

        /// <summary>Immediately restores health and teleports the player to the spawn point.</summary>
        public void RespawnNow()
        {
            Vector3 targetPos = respawnPoint != null ? respawnPoint.position : _initialPosition;
            Quaternion targetRot = respawnPoint != null ? respawnPoint.rotation : _initialRotation;

            // Disable CharacterController briefly so position changes are not overridden.
            if (_controller != null)
            {
                _controller.enabled = false;
            }

            transform.SetPositionAndRotation(targetPos, targetRot);

            if (_controller != null)
            {
                _controller.enabled = true;
            }

            if (_playerController != null)
            {
                _playerController.SetCrouch(false);
                _playerController.ResetVelocity();
                _playerController.enabled = true;
            }

            if (_firstPersonCamera != null)
            {
                _firstPersonCamera.ResetLook();
            }

            currentHealth = maxHealth;
            _isDead = false;

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnRespawned?.Invoke();
        }
    }
}
