using System;
using System.Collections;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Detects when a car falls off the track and returns it to its last passed checkpoint.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    [RequireComponent(typeof(CarProgress))]
    public class CarRespawn : MonoBehaviour
    {
        [SerializeField] private Transform startPoint;
        [SerializeField] private float fallThresholdY = -25f;
        [SerializeField] private float respawnDelay = 0.5f;

        private CarController controller;
        private CarProgress progress;
        private SplitScreenFollowCamera followCamera;
        private bool respawning;

        /// <summary>Raised after the car is placed back on the track (for Dev B's SFX).</summary>
        public event Action Respawned;

        private void Awake()
        {
            controller = GetComponent<CarController>();
            progress = GetComponent<CarProgress>();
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
            if (respawning || progress.Finished || transform.position.y >= fallThresholdY)
                return;

            StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            respawning = true;
            yield return new WaitForSeconds(respawnDelay);

            Transform destination = progress.LastRespawnPoint != null ? progress.LastRespawnPoint : startPoint;
            if (destination != null)
            {
                controller.ResetToTransform(destination);
                followCamera?.SnapToTarget();
                Respawned?.Invoke();
            }

            respawning = false;
        }
    }
}
