using UnityEngine;
using StrikeForce.Player;

namespace StrikeForce.Core
{
    /// <summary>
    /// Tracks which team a player or training target belongs to and reports eliminations to MatchManager.
    /// </summary>
    public class TeamMember : MonoBehaviour
    {
        [SerializeField] private GameTeam team = GameTeam.Alpha;
        [SerializeField] private string playerName = "Operative";
        [SerializeField] private bool reportEliminationsToMatch = true;

        private PlayerHealth _health;

        public GameTeam Team => team;
        public string PlayerName => playerName;

        private void Awake()
        {
            _health = GetComponent<PlayerHealth>();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDied += HandleDied;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDied -= HandleDied;
            }
        }

        public void SetTeam(GameTeam newTeam, string displayName = null)
        {
            team = newTeam;
            if (!string.IsNullOrEmpty(displayName))
            {
                playerName = displayName;
            }
        }

        private void HandleDied()
        {
            if (reportEliminationsToMatch && MatchManager.Instance != null)
            {
                MatchManager.Instance.RegisterElimination(team);
            }
        }
    }
}
