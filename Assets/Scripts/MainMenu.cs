using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace ClubBlackout {
    public class MainMenu : MonoBehaviour {
        public Button NewGameButton;
        public Button SettingsButton;
        public Button PlayerGuidesButton;
        public Button ExitButton;

        private GameObject _settingsPanel;
        private GameObject _playerGuidesPanel;

        void Start() {
            if (NewGameButton != null) NewGameButton.onClick.AddListener(OnNewGame);
            if (SettingsButton != null) SettingsButton.onClick.AddListener(OnSettings);
            if (PlayerGuidesButton != null) PlayerGuidesButton.onClick.AddListener(OnPlayerGuides);
            if (ExitButton != null) ExitButton.onClick.AddListener(OnExit);
        }

        void OnDestroy() {
            if (NewGameButton != null) NewGameButton.onClick.RemoveListener(OnNewGame);
            if (SettingsButton != null) SettingsButton.onClick.RemoveListener(OnSettings);
            if (PlayerGuidesButton != null) PlayerGuidesButton.onClick.RemoveListener(OnPlayerGuides);
            if (ExitButton != null) ExitButton.onClick.RemoveListener(OnExit);
        }

        void OnNewGame() {
            // Load game setup scene or start role selection
            SceneManager.LoadScene("GameSetup");
        }

        void OnSettings() {
            if (_settingsPanel == null)
            {
                _settingsPanel = GameObject.Find("SettingsPanel");
            }

            if (_settingsPanel != null) _settingsPanel.SetActive(true);
        }

        void OnPlayerGuides() {
            if (_playerGuidesPanel == null)
            {
                _playerGuidesPanel = GameObject.Find("PlayerGuidesPanel");
            }

            if (_playerGuidesPanel != null) _playerGuidesPanel.SetActive(true);
        }

        void OnExit() {
            Application.Quit();
        }
    }
}