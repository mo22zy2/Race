using TMPro;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Handles Escape-to-pause and displays the winner panel when a car finishes the race.
    /// </summary>
    public class RaceUIController : MonoBehaviour
    {
        [SerializeField] private MenuNavigation menu;
        [SerializeField] private GameObject winnerPanel;
        [SerializeField] private TMP_Text winnerTitle;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

        private bool raceOver;

        /// <summary>Assigns the hand-built UI references in the Editor.</summary>
        public void SetReferences(MenuNavigation navigation, GameObject winner, TMP_Text title)
        {
            menu = navigation;
            winnerPanel = winner;
            winnerTitle = title;
        }

        private void Start()
        {
            RaceManager manager = FindObjectOfType<RaceManager>();
            if (manager != null)
                manager.WinnerDecided += OnWinnerDecided;
        }

        private void Update()
        {
            if (raceOver || menu == null)
                return;

            if (Input.GetKeyDown(pauseKey))
                menu.SetPaused(!menu.IsPaused);
        }

        private void OnWinnerDecided(CarProgress winner)
        {
            raceOver = true;
            if (menu != null)
                menu.SetPaused(false);
            if (winnerPanel != null) winnerPanel.SetActive(true);
            if (winnerTitle != null)
            {
                int loserIndex = winner.PlayerIndex == 1 ? 2 : 1;
                winnerTitle.text = $"Player {winner.PlayerIndex} Wins!\nPlayer {loserIndex} Loses";
            }
        }

        private void OnDestroy()
        {
            RaceManager manager = FindObjectOfType<RaceManager>();
            if (manager != null)
                manager.WinnerDecided -= OnWinnerDecided;
        }
    }
}
