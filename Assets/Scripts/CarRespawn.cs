using System;
using System.Collections;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Detects when a car has fallen off the track and returns it to its last
    /// passed checkpoint. Three triggers, any of which respawns the car:
    /// absolute fall below fallThresholdY, dropping fallDropBelowRespawn metres
    /// below the current respawn point (catches landing on debris/flags under
    /// the road), or staying airborne too long below the respawn point's height.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    [RequireComponent(typeof(CarProgress))]
    public class CarRespawn : MonoBehaviour
    {
        [SerializeField] private Transform startPoint;
        [SerializeField] private float fallThresholdY = -25f;
        [SerializeField, Min(0f)] private float respawnDelay = 0.5f;
        [SerializeField, Min(0f)] private float fallDropBelowRespawn = 8f;
        [SerializeField, Min(0f)] private float maxAirborneTime = 4f;

        private CarController controller;
        private CarProgress progress;
        private SplitScreenFollowCamera followCamera;
        private bool respawning;
        private float airborneTime;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;

        /// <summary>Raised after the car is placed back on the track (for SFX).</summary>
        public event Action Respawned;

        private void Awake()
        {
            controller = GetComponent<CarController>();
            progress = GetComponent<CarProgress>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;

            foreach (SplitScreenFollowCamera camera in FindObjectsOfType<SplitScreenFollowCamera>())
            {
                if (camera.PlayerIndex == progress.PlayerIndex)
                {
                    followCamera = camera;
                    break;
                }
            }
        }

        private void Update()
        {
            if (respawning || progress.Finished)
                return;

            if (controller.IsGrounded)
                airborneTime = 0f;
            else
                airborneTime += Time.deltaTime;

            Transform destination = progress.LastRespawnPoint != null ? progress.LastRespawnPoint : startPoint;
            float referenceY = destination != null ? destination.position.y : spawnPosition.y;

            bool fellTooFar = transform.position.y < fallThresholdY;
            bool droppedBelowTrack = transform.position.y < referenceY - fallDropBelowRespawn;
            bool airborneTooLong = airborneTime >= maxAirborneTime
                && transform.position.y < referenceY - 2f;

            if (fellTooFar || droppedBelowTrack || airborneTooLong)
                StartCoroutine(RespawnAfterDelay(destination));
        }

        private IEnumerator RespawnAfterDelay(Transform destination)
        {
            respawning = true;
            yield return new WaitForSeconds(respawnDelay);

            if (destination != null)
                controller.ResetToTransform(destination);
            else
                controller.ResetToPose(spawnPosition, spawnRotation);

            airborneTime = 0f;
            followCamera?.SnapToTarget();
            Respawned?.Invoke();
            respawning = false;
        }
    }
}
