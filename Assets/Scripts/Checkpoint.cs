using UnityEngine;

namespace Racing
{
    /// <summary>
    /// A hand-placed gate on the track. Order 0 is the start/finish line;
    /// intermediate checkpoints are numbered 1, 2, 3, ... in driving direction.
    /// Attach a Box Collider with Is Trigger enabled. The transform's forward
    /// axis must point along the driving direction (used to reject backwards
    /// checkpoint/finish crossings).
    /// </summary>
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private int orderIndex = 0;

        [Tooltip("Optional safe spot to respawn at. Defaults to this gate's transform.")]
        [SerializeField] private Transform respawnPoint;

        [Tooltip("Reject crossings made clearly backwards relative to the gate's forward axis.")]
        [SerializeField] private bool enforceDirection = true;

        [Tooltip("Minimum dot product between the car's facing and the gate forward for a valid crossing.")]
        [SerializeField, Range(-1f, 1f)] private float forwardThreshold = -0.4f;

        public int OrderIndex => orderIndex;
        public Transform RespawnPoint => respawnPoint != null ? respawnPoint : transform;

        private void OnTriggerEnter(Collider other)
        {
            CarProgress progress = other.GetComponentInParent<CarProgress>();
            if (progress == null)
                return;

            if (enforceDirection && IsDrivingBackwards(other))
                return;

            progress.PassCheckpoint(orderIndex, RespawnPoint);
        }

        private bool IsDrivingBackwards(Collider other)
        {
            CarController car = other.GetComponentInParent<CarController>();
            if (car == null)
                return false;

            // Use velocity direction when moving, otherwise the car's facing.
            Vector3 direction = car.Velocity;
            if (direction.sqrMagnitude < 1f)
                direction = car.transform.forward;

            direction.y = 0f;
            Vector3 gateForward = transform.forward;
            gateForward.y = 0f;
            if (direction.sqrMagnitude < 0.01f || gateForward.sqrMagnitude < 0.01f)
                return false;

            return Vector3.Dot(direction.normalized, gateForward.normalized) < forwardThreshold;
        }
    }
}
