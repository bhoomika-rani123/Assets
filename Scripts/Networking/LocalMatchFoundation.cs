using System;
using System.Collections.Generic;
using UnityEngine;
using StrikeForce.Core;

namespace StrikeForce.Networking
{
    [Serializable]
    public class MatchPlayerSlot
    {
        public string PlayerId;
        public string DisplayName;
        public GameTeam Team;
    }

    /// <summary>
    /// Lightweight local 5v5 (10-player) match foundation.
    /// Handles player joining, balanced team assignment, match start, and state sync hooks
    /// with zero external SDK dependencies until Unity Netcode for GameObjects is added.
    /// </summary>
    public class LocalMatchFoundation : MonoBehaviour, IMatchTransport
    {
        public const int DefaultMaxPlayers = 10;
        public const int TeamSize = 5;

        [SerializeField] private int maxPlayers = DefaultMaxPlayers;
        [SerializeField] private bool autoJoinLocalPlayer = true;
        [SerializeField] private string localPlayerName = "Player_1";

        private readonly List<MatchPlayerSlot> _players = new List<MatchPlayerSlot>();

        public bool IsHost => true;
        public int MaxPlayers => maxPlayers;
        public int ConnectedPlayerCount => _players.Count;
        public IReadOnlyList<MatchPlayerSlot> Players => _players;

        public event Action<IReadOnlyList<MatchPlayerSlot>> OnRosterChanged;

        private void Start()
        {
            if (autoJoinLocalPlayer)
            {
                JoinPlayer("local-1", localPlayerName);
            }
        }

        /// <summary>Joins a player and automatically assigns them to the smaller team (max 5 per team).</summary>
        public GameTeam JoinPlayer(string playerId, string displayName)
        {
            if (_players.Count >= maxPlayers)
            {
                Debug.LogWarning("STRIKE FORCE: Match is full (10/10 players).");
                return GameTeam.None;
            }

            MatchPlayerSlot existing = _players.Find(p => p.PlayerId == playerId);
            if (existing != null)
            {
                return existing.Team;
            }

            GameTeam assignedTeam = PickBalancedTeam();
            _players.Add(new MatchPlayerSlot
            {
                PlayerId = playerId,
                DisplayName = string.IsNullOrEmpty(displayName) ? playerId : displayName,
                Team = assignedTeam
            });

            OnRosterChanged?.Invoke(_players);
            return assignedTeam;
        }

        public void LeavePlayer(string playerId)
        {
            int removed = _players.RemoveAll(p => p.PlayerId == playerId);
            if (removed > 0)
            {
                OnRosterChanged?.Invoke(_players);
            }
        }

        public void StartOnlineMatch()
        {
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.StartMatch();
            }
        }

        public void SyncMatchState(int alphaScore, int bravoScore, float remainingTime)
        {
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.ApplySyncedState(alphaScore, bravoScore, remainingTime);
            }
        }

        public int GetTeamCount(GameTeam team)
        {
            int count = 0;
            for (int i = 0; i < _players.Count; i++)
            {
                if (_players[i].Team == team) count++;
            }
            return count;
        }

        private GameTeam PickBalancedTeam()
        {
            int alpha = GetTeamCount(GameTeam.Alpha);
            int bravo = GetTeamCount(GameTeam.Bravo);

            if (alpha <= bravo && alpha < TeamSize) return GameTeam.Alpha;
            if (bravo < TeamSize) return GameTeam.Bravo;
            return GameTeam.None;
        }
    }
}
