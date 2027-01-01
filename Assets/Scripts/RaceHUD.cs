using TMPro;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Displays one player's speed, lap, position, timer and active power-up.
    /// Placed in its half of the split-screen HUD Canvas.
    /// </summary>
    public class RaceHUD : MonoBehaviour
    {
        [SerializeField, Range(1, 2)]
        private int playerIndex = 1;
        [SerializeField] private TMP_Text speedText;
        [SerializeField] private TMP_Text lapText;
        [SerializeField] private TMP_Text positionText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text powerUpText;
        [SerializeField] private TMP_Text countdownText;

        private CarController controller;
        private CarProgress progress;
        private RaceManager raceManager;
        private PowerUpState powerUps;

        /// <summary>Assigns the hand-built HUD text fields in the Editor.</summary>
        public void SetReferences(int player, TMP_Text speed, TMP_Text lap, TMP_Text position,
            TMP_Text time, TMP_Text powerUp)
        {
            playerIndex = player;
            speedText = speed;
            lapText = lap;
            positionText = position;
            timeText = time;
            powerUpText = powerUp;
        }

        private void Start()
        {
            foreach (CarProgress car in FindObjectsOfType<CarProgress>())
            {
                if (car.PlayerIndex == playerIndex)
                {
                    progress = car;
                    controller = car.GetComponent<CarController>();
                    powerUps = car.GetComponent<PowerUpState>();
                    break;
                }
            }

            raceManager = FindObjectOfType<RaceManager>();
        }

        private void Update()
        {
            if (progress == null || raceManager == null)
                return;

            if (speedText != null && controller != null)
                speedText.text = Mathf.RoundToInt(controller.SpeedKmh) + " km/h";

            if (lapText != null)
                lapText.text = "Lap " + raceManager.GetDisplayLap(progress) + " / " + raceManager.TotalLaps;

            if (positionText != null)
                positionText.text = raceManager.GetPosition(progress) == 1 ? "1st" : "2nd";

            if (timeText != null)
                timeText.text = FormatTime(progress.RaceTime);

            if (powerUpText != null)
                powerUpText.text = ActivePowerUpLabel();

            if (countdownText != null)
            {
                countdownText.text = raceManager.CountdownActive && raceManager.CountdownRemaining > 0
                    ? raceManager.CountdownRemaining.ToString()
                    : string.Empty;
            }
        }

        private string ActivePowerUpLabel()
        {
            if (powerUps == null)
                return string.Empty;

            if (powerUps.NitroActive) return $"Nitro {powerUps.NitroTimeLeft:0.0}s";
            if (powerUps.SpeedPadTimeLeft > 0f) return $"Speed Pad {powerUps.SpeedPadTimeLeft:0.0}s";
            if (powerUps.HasShield) return $"Shield {powerUps.ShieldTimeLeft:0.0}s";
            if (powerUps.SlowTimeLeft > 0f) return $"Slowed {powerUps.SlowTimeLeft:0.0}s";
            if (powerUps.NitroTimeLeft > 0f) return $"Nitro ready {powerUps.NitroTimeLeft:0.0}s";
            return string.Empty;
        }

        private static string FormatTime(float seconds)
        {
            int minutes = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            return minutes.ToString("00") + ":" + secs.ToString("00");
        }
    }
}
