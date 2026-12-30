using UnityEngine;
using UnityEngine.SceneManagement;

namespace Racing
{
    /// <summary>
    /// Wires Main Menu, Track Selection, How to Play and Pause buttons to panels and scenes.
    /// </summary>
    public class MenuNavigation : MonoBehaviour
    {
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject trackSelectPanel;
        [SerializeField] private GameObject howToPlayPanel;
        [SerializeField] private GameObject pausePanel;

        /// <summary>True while the pause menu is active.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>Assigns the hand-built UI panels in the Editor.</summary>
        public void SetPanels(GameObject main, GameObject tracks, GameObject howTo, GameObject pause)
        {
            mainMenuPanel = main;
            trackSelectPanel = tracks;
            howToPlayPanel = howTo;
            pausePanel = pause;
        }

        public void ShowMainMenu() => ShowOnly(mainMenuPanel);
        public void ShowTrackSelection() => ShowOnly(trackSelectPanel);
        public void ShowHowToPlay() => ShowOnly(howToPlayPanel);
        public void ShowPause(bool visible)
        {
            if (pausePanel != null) pausePanel.SetActive(visible);
        }

        public void LoadScene(string sceneName)
        {
            IsPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            ShowPause(paused);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowOnly(GameObject target)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(target == mainMenuPanel);
            if (trackSelectPanel != null) trackSelectPanel.SetActive(target == trackSelectPanel);
            if (howToPlayPanel != null) howToPlayPanel.SetActive(target == howToPlayPanel);
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }
}
