using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using StrikeForce.Core;
using StrikeForce.Player;

namespace StrikeForce.UI
{
    /// <summary>
    /// Connects mobile touch controls, health display, team scores, match timer,
    /// and the winning team announcement panel.
    /// </summary>
    public class MobileHUDController : MonoBehaviour
    {
        [Header("Player References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private EnergyTagger energyTagger;

        [Header("Mobile Controls")]
        [SerializeField] private MobileJoystick movementJoystick;

        [Header("HUD Text")]
        [SerializeField] private Text healthText;
        [SerializeField] private Image healthFillBar;
        [SerializeField] private Text alphaScoreText;
        [SerializeField] private Text bravoScoreText;
        [SerializeField] private Text timerText;

        [Header("Match Results Panel")]
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private Text winnerText;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += UpdateHealthUI;
            }

            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.OnScoreChanged += UpdateScoreUI;
                MatchManager.Instance.OnTimerChanged += UpdateTimerUI;
                MatchManager.Instance.OnMatchEnded += ShowResults;
                MatchManager.Instance.OnMatchStarted += HideResults;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= UpdateHealthUI;
            }

            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.OnScoreChanged -= UpdateScoreUI;
                MatchManager.Instance.OnTimerChanged -= UpdateTimerUI;
                MatchManager.Instance.OnMatchEnded -= ShowResults;
                MatchManager.Instance.OnMatchStarted -= HideResults;
            }
        }

        private void Start()
        {
            HideResults();
            if (playerHealth != null)
            {
                UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
            }
            if (MatchManager.Instance != null)
            {
                UpdateScoreUI(MatchManager.Instance.AlphaScore, MatchManager.Instance.BravoScore);
                UpdateTimerUI(MatchManager.Instance.RemainingTime);
            }
        }

        private void Update()
        {
            if (playerController != null && movementJoystick != null)
            {
                playerController.SetMoveInput(movementJoystick.InputVector);
            }
        }

        // Hook these directly to mobile UI buttons:
        public void OnJumpPressed()
        {
            if (playerController != null) playerController.RequestJump();
        }

        public void OnCrouchPressed()
        {
            if (playerController != null) playerController.ToggleCrouch();
        }

        public void OnActionPressed()
        {
            if (energyTagger != null) energyTagger.TriggerTag();
        }

        public void OnRestartMatchPressed()
        {
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.StartMatch();
            }
            if (playerHealth != null)
            {
                playerHealth.RespawnNow();
            }
        }

        public void OnReturnToMenuPressed()
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }

        private void UpdateHealthUI(int current, int max)
        {
            if (healthText != null)
            {
                healthText.text = $"HP {current}";
            }

            if (healthFillBar != null && max > 0)
            {
                healthFillBar.fillAmount = (float)current / max;
            }
        }

        private void UpdateScoreUI(int alpha, int bravo)
        {
            if (alphaScoreText != null) alphaScoreText.text = alpha.ToString();
            if (bravoScoreText != null) bravoScoreText.text = bravo.ToString();
        }

        private void UpdateTimerUI(float secondsRemaining)
        {
            if (timerText == null) return;

            int totalSeconds = Mathf.CeilToInt(secondsRemaining);
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            timerText.text = $"{mins:00}:{secs:00}";
        }

        private void ShowResults(GameTeam winner)
        {
            if (resultsPanel != null) resultsPanel.SetActive(true);
            if (winnerText != null)
            {
                winnerText.text = winner == GameTeam.None
                    ? "MATCH DRAW"
                    : $"{TeamUtility.GetDisplayName(winner)} TEAM WINS";
                winnerText.color = TeamUtility.GetColor(winner);
            }
        }

        private void HideResults()
        {
            if (resultsPanel != null) resultsPanel.SetActive(false);
        }
    }
}
