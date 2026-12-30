using System;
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

        public float RaceTime { get; private set; }
        public bool RaceOver { get; private set; }
        public CarProgress Winner { get; private set; }
        public int TotalLaps => totalLaps;

        public event Action<CarProgress> LapCompleted;
        public event Action<CarProgress> WinnerDecided;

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
        }

        private void Update()
        {
            if (RaceOver || cars == null)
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
