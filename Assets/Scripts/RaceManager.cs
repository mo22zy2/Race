using System;
using System.Collections;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Owns race state: laps, live positions, race timer and the winner.
    /// Reads the checkpoints and cars that were placed by hand in the Unity Editor.
    /// </summary>
    public class RaceManager : MonoBehaviour
    {
        [SerializeField, Min(1)]
        private int totalLaps = 3;

        [Header("Countdown at race start")]
        [SerializeField] private bool useCountdown = true;
        [SerializeField, Min(0)] private float countdownTime = 3f;

        public float RaceTime { get; private set; }
        public bool RaceOver { get; private set; }
        public bool CountdownActive { get; private set; }

        /// <summary>Seconds left in the start countdown (0 once the race starts).</summary>
        public int CountdownRemaining { get; private set; }
        public CarProgress Winner { get; private set; }
        public int TotalLaps => totalLaps;

        public event Action<CarProgress> LapCompleted;
        public event Action<CarProgress> WinnerDecided;

        /// <summary>Raised each countdown second (3, 2, 1) and with 0 for "GO".</summary>
        public event Action<int> CountdownTick;

        private CarProgress[] cars;
        private Checkpoint[] checkpoints;

        private void Start()
        {
            checkpoints = FindObjectsOfType<Checkpoint>();
            if (checkpoints.Length < 2)
            {
                Debug.LogError("RaceManager needs at least a start/finish gate (order 0) and one intermediate checkpoint.",
                    this);
                return;
            }

            Transform[] byOrder = new Transform[checkpoints.Length];
            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint.OrderIndex < 0 || checkpoint.OrderIndex >= byOrder.Length)
                {
                    Debug.LogError($"Checkpoint '{checkpoint.name}' has an invalid order index {checkpoint.OrderIndex}.",
                        checkpoint);
                    return;
                }

                if (byOrder[checkpoint.OrderIndex] != null)
                {
                    Debug.LogError($"Duplicate checkpoint order index {checkpoint.OrderIndex}.", checkpoint);
                    return;
                }

                byOrder[checkpoint.OrderIndex] = checkpoint.RespawnPoint;
            }

            cars = FindObjectsOfType<CarProgress>();
            foreach (CarProgress car in cars)
            {
                car.Initialize(byOrder, totalLaps);
                car.LapCompleted += OnLapCompleted;
                car.RaceFinished += OnCarFinished;
            }

            if (useCountdown)
                StartCoroutine(RunCountdown());
        }

        private IEnumerator RunCountdown()
        {
            CountdownActive = true;
            foreach (CarController controller in FindObjectsOfType<CarController>())
                controller.ControlsEnabled = false;

            int seconds = Mathf.CeilToInt(countdownTime);
            for (int remaining = seconds; remaining > 0; remaining--)
            {
                CountdownRemaining = remaining;
                CountdownTick?.Invoke(remaining);
                yield return new WaitForSeconds(1f);
            }

            CountdownRemaining = 0;
            CountdownTick?.Invoke(0);

            foreach (CarController controller in FindObjectsOfType<CarController>())
            {
                if (!RaceOver)
                    controller.ControlsEnabled = true;
            }

            CountdownActive = false;
        }

        private void Update()
        {
            if (RaceOver || CountdownActive || cars == null)
                return;

            RaceTime += Time.deltaTime;
            foreach (CarProgress car in cars)
                car.RaceTime = RaceTime;
        }

        /// <summary>Returns 1 for the leading player, 2 for the other player.</summary>
        public int GetPosition(CarProgress car)
        {
            if (cars == null || car == null)
                return 1;

            int position = 1;
            foreach (CarProgress other in cars)
            {
                if (other == car)
                    continue;

                int comparison = other.ProgressScore.CompareTo(car.ProgressScore);
                if (comparison > 0 || (comparison == 0 && other.DistanceToNextCheckpoint < car.DistanceToNextCheckpoint))
                    position++;
            }

            return position;
        }

        /// <summary>Lap number shown on the HUD, starting at 1.</summary>
        public int GetDisplayLap(CarProgress car)
        {
            return car == null ? 1 : Mathf.Min(car.LapsCompleted + 1, totalLaps);
        }

        private void OnLapCompleted(CarProgress car)
        {
            LapCompleted?.Invoke(car);
        }

        private void OnCarFinished(CarProgress car)
        {
            if (RaceOver)
                return;

            RaceOver = true;
            Winner = car;
            car.SetFinishPlace(1);
            foreach (CarProgress other in cars)
                other.SetFinishPlace(other == car ? 1 : 2);

            foreach (CarController controller in FindObjectsOfType<CarController>())
                controller.ControlsEnabled = false;

            WinnerDecided?.Invoke(car);
        }
    }
}
