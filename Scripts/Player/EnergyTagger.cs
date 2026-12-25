using System;
using UnityEngine;
using StrikeForce.Core;

namespace StrikeForce.Player
{
    /// <summary>
    /// Simple fictional energy-tag action for the player.
    /// Casts a ray from the center of the camera, ignores teammates, and applies tag damage.
    /// Triggered by the mobile Action button or Left Mouse / F in the Editor.
    /// </summary>
    public class EnergyTagger : MonoBehaviour
    {
        [Header("Tag Settings")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float range = 60f;
        [SerializeField] private int tagDamage = 34;
        [SerializeField] private float cooldownSeconds = 0.25f;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Visual Pulse (Optional)")]
        [SerializeField] private LineRenderer pulseLine;
        [SerializeField] private float pulseDuration = 0.08f;

        [Header("Editor Input")]
        [SerializeField] private bool allowEditorFireInput = true;

        private TeamMember _ownerTeam;
        private PlayerHealth _ownerHealth;
        private float _nextFireTime;
        private float _pulseHideTime;

        public event Action<bool> OnTagFired; // true if hit an opponent

        private void Awake()
        {
            _ownerTeam = GetComponent<TeamMember>();
            _ownerHealth = GetComponent<PlayerHealth>();

            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }

            if (pulseLine != null)
            {
                pulseLine.enabled = false;
            }
        }

        private void Update()
        {
            if (pulseLine != null && pulseLine.enabled && Time.time >= _pulseHideTime)
            {
                pulseLine.enabled = false;
            }

            if (allowEditorFireInput && Input.GetMouseButtonDown(0))
            {
                TriggerTag();
            }
        }

        /// <summary>Fires a single fictional energy-tag pulse forward from the camera.</summary>
        public void TriggerTag()
        {
            if (playerCamera == null) return;
            if (_ownerHealth != null && _ownerHealth.IsDead) return;
            if (MatchManager.Instance != null && MatchManager.Instance.State != MatchState.Playing) return;
            if (Time.time < _nextFireTime) return;

            _nextFireTime = Time.time + cooldownSeconds;

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            bool hitOpponent = false;
            Vector3 endPoint = ray.origin + ray.direction * range;

            if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;

                TeamMember targetTeam = hit.collider.GetComponentInParent<TeamMember>();
                PlayerHealth targetHealth = hit.collider.GetComponentInParent<PlayerHealth>();

                bool isFriendly = _ownerTeam != null && targetTeam != null && targetTeam.Team == _ownerTeam.Team;
                bool isSelf = targetHealth == _ownerHealth;

                if (targetHealth != null && !isFriendly && !isSelf)
                {
                    targetHealth.TakeDamage(tagDamage);
                    hitOpponent = true;
                }
            }

            ShowPulse(ray.origin + ray.direction * 0.6f, endPoint);
            OnTagFired?.Invoke(hitOpponent);
        }

        private void ShowPulse(Vector3 start, Vector3 end)
        {
            if (pulseLine == null) return;

            pulseLine.SetPosition(0, start);
            pulseLine.SetPosition(1, end);
            pulseLine.enabled = true;
            _pulseHideTime = Time.time + pulseDuration;
        }
    }
}
