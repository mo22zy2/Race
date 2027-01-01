using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Tracks one car's ordered checkpoint progress, lap count, race time and respawn spot.
    /// Initialized by RaceManager at the start of a race.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    public class CarProgress : MonoBehaviour
    {
        [SerializeField, Min(1)]
        private int playerIndex = 1;

        private Transform[] checkpointTransforms;
        private int lastIntermediateIndex;
        private int totalLaps;
        private int nextExpectedIndex = 1;
        private bool initialized;

        public int PlayerIndex => playerIndex;
        public int LapsCompleted { get; private set; }
        public bool Finished { get; private set; }
        public int FinishPlace { get; private set; }
        public Transform LastRespawnPoint { get; private set; }

        /// <summary>True once any intermediate checkpoint has been accepted this race.</summary>
        public bool HasPassedCheckpoint { get; private set; }
        public float RaceTime { get; set; }

        /// <summary>0 when waiting for checkpoint 1; equals lastIntermediateIndex + 1 when heading to the finish line.</summary>
        public int CurrentStep => nextExpectedIndex == 0 ? lastIntermediateIndex + 1 : nextExpectedIndex - 1;

        /// <summary>Higher value means the car is further ahead in the race.</summary>
        public float ProgressScore => LapsCompleted * (lastIntermediateIndex + 1f) + CurrentStep;

        /// <summary>Distance from the car to the next checkpoint it must pass (tie-breaker for positions).</summary>
        public float DistanceToNextCheckpoint
        {
            get
            {
                if (checkpointTransforms == null || nextExpectedIndex < 0 || nextExpectedIndex >= checkpointTransforms.Length)
                    return float.MaxValue;
                Transform next = checkpointTransforms[nextExpectedIndex];
                return next == null ? float.MaxValue : Vector3.Distance(transform.position, next.position);
            }
        }

        public event Action<CarProgress> LapCompleted;
        public event Action<CarProgress> RaceFinished;

        /// <summary>Called by RaceManager once all hand-placed checkpoints are known.</summary>
        public void Initialize(Transform[] checkpointsByOrder, int laps)
        {
            checkpointTransforms = checkpointsByOrder;
            lastIntermediateIndex = checkpointsByOrder.Length - 1;
            totalLaps = laps;
            initialized = true;
            ResetForRace();
        }

        public void ResetForRace()
        {
            nextExpectedIndex = 1;
            LapsCompleted = 0;
            Finished = false;
            FinishPlace = 0;
            HasPassedCheckpoint = false;
            RaceTime = 0f;
            LastRespawnPoint = checkpointTransforms != null && checkpointTransforms.Length > 0
                ? checkpointTransforms[0]
                : transform;
        }

        /// <summary>Called by Checkpoint.OnTriggerEnter.</summary>
        public void PassCheckpoint(int index, Transform respawnPoint)
        {
            if (!initialized || Finished)
                return;

            // The start/finish gate (order 0) completes a lap only after every checkpoint in that lap.
            if (index == 0 && nextExpectedIndex == 0)
            {
                LastRespawnPoint = respawnPoint;
                LapsCompleted++;
                nextExpectedIndex = 1;

                if (LapsCompleted >= totalLaps)
                {
                    Finished = true;
                    RaceFinished?.Invoke(this);
                }
                else
                {
                    LapCompleted?.Invoke(this);
                }
                return;
            }

            if (index == nextExpectedIndex)
            {
                LastRespawnPoint = respawnPoint;
                if (index > 0)
                    HasPassedCheckpoint = true;
                nextExpectedIndex = index == lastIntermediateIndex ? 0 : index + 1;
            }
        }

        /// <summary>Used by RaceManager when declaring the winner.</summary>
        public void SetFinishPlace(int place)
        {
            FinishPlace = place;
        }
    }
}
