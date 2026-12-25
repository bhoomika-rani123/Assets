using UnityEngine;
using UnityEngine.SceneManagement;

namespace StrikeForce.UI
{
    /// <summary>
    /// Simple main menu controller for STRIKE FORCE (dark military-inspired UI).
    /// Hook each public method to its corresponding UI Button OnClick event.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("Scene Names")]
        [SerializeField] private string gameplaySceneName = "TrainingArena";

        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject multiplayerPanel;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowMainPanel();
        }

        public void OnPlayClicked()
        {
            PlayerPrefs.SetInt("SF_MultiplayerMode", 0);
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void OnMultiplayerClicked()
        {
            if (multiplayerPanel != null)
            {
                SetActivePanels(main: false, settings: false, multiplayer: true);
            }
            else
            {
                PlayerPrefs.SetInt("SF_MultiplayerMode", 1);
                SceneManager.LoadScene(gameplaySceneName);
            }
        }

        public void OnJoinLocalMatchClicked()
        {
            PlayerPrefs.SetInt("SF_MultiplayerMode", 1);
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void OnSettingsClicked()
        {
            SetActivePanels(main: false, settings: true, multiplayer: false);
        }

        public void OnBackClicked()
        {
            ShowMainPanel();
        }

        public void OnExitClicked()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private void ShowMainPanel()
        {
            SetActivePanels(main: true, settings: false, multiplayer: false);
        }

        private void SetActivePanels(bool main, bool settings, bool multiplayer)
        {
            if (mainPanel != null) mainPanel.SetActive(main);
            if (settingsPanel != null) settingsPanel.SetActive(settings);
            if (multiplayerPanel != null) multiplayerPanel.SetActive(multiplayer);
        }
    }
}
