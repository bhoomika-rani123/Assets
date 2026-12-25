using System;
using UnityEngine;

namespace StrikeForce.Core
{
    public enum MatchState
    {
        Waiting,
        Playing,
        Ended
    }

    /// <summary>
    /// Manages 5v5 Team Deathmatch state, match countdown timer, team scores,
    /// and winning team announcement. Works locally now and mirrors cleanly to multiplayer later.
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [Header("Match Rules")]
        [SerializeField] private float matchDurationSeconds = 180f; // 3 minutes
        [SerializeField] private int scoreToWin = 25;
        [SerializeField] private bool autoStartOnAwake = true;

        private MatchState _state = MatchState.Waiting;
        private float _remainingTime;
        private int _alphaScore;
        private int _bravoScore;
        private GameTeam _winningTeam = GameTeam.None;

        public MatchState State => _state;
        public float RemainingTime => _remainingTime;
        public int AlphaScore => _alphaScore;
        public int BravoScore => _bravoScore;
        public int ScoreToWin => scoreToWin;
        public GameTeam WinningTeam => _winningTeam;

        public event Action<int, int> OnScoreChanged;
        public event Action<float> OnTimerChanged;
        public event Action<GameTeam> OnMatchEnded;
        public event Action OnMatchStarted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _remainingTime = matchDurationSeconds;
        }

        private void Start()
        {
            if (autoStartOnAwake)
            {
                StartMatch();
            }
        }

        private void Update()
        {
            if (_state != MatchState.Playing)
            {
                return;
            }

            _remainingTime = Mathf.Max(0f, _remainingTime - Time.deltaTime);
            OnTimerChanged?.Invoke(_remainingTime);

            if (_remainingTime <= 0f)
            {
                EndMatch(DetermineLeadingTeam());
            }
        }

        /// <summary>Resets scores and timer and begins the match.</summary>
        public void StartMatch()
        {
            _alphaScore = 0;
            _bravoScore = 0;
            _remainingTime = matchDurationSeconds;
            _winningTeam = GameTeam.None;
            _state = MatchState.Playing;

            OnScoreChanged?.Invoke(_alphaScore, _bravoScore);
            OnTimerChanged?.Invoke(_remainingTime);
            OnMatchStarted?.Invoke();
        }

        /// <summary>Adds one point to the team that scored an energy-tag elimination.</summary>
        public void RegisterElimination(GameTeam eliminatedTeam)
        {
            if (_state != MatchState.Playing)
            {
                return;
            }

            if (eliminatedTeam == GameTeam.Bravo)
            {
                _alphaScore++;
            }
            else if (eliminatedTeam == GameTeam.Alpha)
            {
                _bravoScore++;
            }

            OnScoreChanged?.Invoke(_alphaScore, _bravoScore);

            if (_alphaScore >= scoreToWin)
            {
                EndMatch(GameTeam.Alpha);
            }
            else if (_bravoScore >= scoreToWin)
            {
                EndMatch(GameTeam.Bravo);
            }
        }

        /// <summary>Allows a network host or local manager to push synced scores and timer.</summary>
        public void ApplySyncedState(int alpha, int bravo, float timeRemaining)
        {
            _alphaScore = alpha;
            _bravoScore = bravo;
            _remainingTime = Mathf.Max(0f, timeRemaining);
            OnScoreChanged?.Invoke(_alphaScore, _bravoScore);
            OnTimerChanged?.Invoke(_remainingTime);
        }

        public GameTeam DetermineLeadingTeam()
        {
            if (_alphaScore > _bravoScore) return GameTeam.Alpha;
            if (_bravoScore > _alphaScore) return GameTeam.Bravo;
            return GameTeam.None;
        }

        private void EndMatch(GameTeam winner)
        {
            _state = MatchState.Ended;
            _winningTeam = winner;
            OnMatchEnded?.Invoke(winner);
        }
    }
}
