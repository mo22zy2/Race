using TMPro;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Handles Escape-to-pause and displays the winner panel when a car finishes the race.
    /// The two optional result text fields are the Player 1 / Player 2 rows on the panel;
    /// they are filled with finishing place and final race time.
    /// </summary>
    public class RaceUIController : MonoBehaviour
    {
        [SerializeField] private MenuNavigation menu;
        [SerializeField] private GameObject winnerPanel;
        [SerializeField] private TMP_Text winnerTitle;
        [SerializeField] private TMP_Text player1ResultText;
        [SerializeField] private TMP_Text player2ResultText;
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

            int loserIndex = winner.PlayerIndex == 1 ? 2 : 1;
            if (winnerTitle != null)
                winnerTitle.text = $"Player {winner.PlayerIndex} Wins!\nPlayer {loserIndex} Loses";

            FillResultRows(winner);
        }

        private void FillResultRows(CarProgress winner)
        {
            CarProgress[] cars = FindObjectsOfType<CarProgress>();
            foreach (CarProgress car in cars)
            {
                TMP_Text row = car.PlayerIndex == 1 ? player1ResultText : player2ResultText;
                if (row == null)
                    continue;

                int place = car.Finished ? car.FinishPlace : (car == winner ? 1 : 2);
                string placeText = place == 1 ? "1st" : "2nd";
                row.text = $"Player {car.PlayerIndex}   {placeText}   {FormatTime(car.RaceTime)}";
            }
        }

        /// <summary>Formats seconds as m:ss.t (tenths), e.g. 83.4 -> "1:23.4".</summary>
        public static string FormatTime(float seconds)
        {
            if (seconds < 0f || float.IsNaN(seconds))
                seconds = 0f;
            int minutes = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            int tenths = Mathf.FloorToInt((seconds * 10f) % 10f);
            return minutes + ":" + secs.ToString("00") + "." + tenths;
        }

        private void OnDestroy()
        {
            RaceManager manager = FindObjectOfType<RaceManager>();
            if (manager != null)
                manager.WinnerDecided -= OnWinnerDecided;
        }
    }
}
