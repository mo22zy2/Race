using System;
using System.Collections;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Detects when a car has fallen off the track and returns it to its last
    /// passed checkpoint. Four triggers, any of which respawns the car:
    /// absolute fall below fallThresholdY, dropping fallDropBelowRespawn metres
    /// below the current respawn point while airborne, staying airborne too long
    /// below the respawn height, or a missing respawn transform. A short grace
    /// period after each respawn prevents instant re-triggering.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    [RequireComponent(typeof(CarProgress))]
    public class CarRespawn : MonoBehaviour
    {
        [SerializeField] private Transform startPoint;
        [SerializeField] private float fallThresholdY = -12f;
        [SerializeField, Min(0f)] private float respawnDelay = 0.4f;
        [SerializeField, Min(0f)] private float fallDropBelowRespawn = 8f;
        [SerializeField, Min(0f)] private float maxAirborneTime = 4f;
        [SerializeField, Min(0f)] private float respawnGraceTime = 1.5f;

        private CarController controller;
        private CarProgress progress;
        private SplitScreenFollowCamera followCamera;
        private bool respawning;
        private float airborneTime;
        private float graceTimer;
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

            // A start point assigned to this same transform is not a real fallback.
            if (startPoint == transform)
                startPoint = null;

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

            if (graceTimer > 0f)
                graceTimer -= Time.deltaTime;

            if (controller.IsGrounded)
                airborneTime = 0f;
            else
                airborneTime += Time.deltaTime;

            // Never run fall checks during the post-respawn grace window.
            if (graceTimer > 0f)
                return;

            // Before the first checkpoint, each car returns to its own grid pose
            // (the two cars have separate start positions, not one shared transform).
            bool useOwnGridPose = !progress.HasPassedCheckpoint;
            Transform destination = useOwnGridPose
                ? null
                : (progress.LastRespawnPoint != null ? progress.LastRespawnPoint : startPoint);
            float referenceY = destination != null ? destination.position.y : spawnPosition.y;

            bool fellToVoid = transform.position.y < fallThresholdY;
            bool droppedWhileAirborne = !controller.IsGrounded
                && transform.position.y < referenceY - fallDropBelowRespawn;
            bool airborneTooLong = airborneTime >= maxAirborneTime
                && transform.position.y < referenceY - 2f;

            if (fellToVoid || droppedWhileAirborne || airborneTooLong)
                StartCoroutine(RespawnAfterDelay(destination, useOwnGridPose));
        }

        private IEnumerator RespawnAfterDelay(Transform destination, bool useOwnGridPose)
        {
            respawning = true;
            yield return new WaitForSeconds(respawnDelay);

            if (!useOwnGridPose && destination != null)
                controller.ResetToTransform(destination);
            else
                controller.ResetToPose(spawnPosition, spawnRotation);

            airborneTime = 0f;
            graceTimer = respawnGraceTime;
            followCamera?.SnapToTarget();
            Respawned?.Invoke();
            respawning = false;
        }
    }
}
