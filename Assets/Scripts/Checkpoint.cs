using UnityEngine;

namespace Racing
{
    /// <summary>
    /// A hand-placed gate on the track. Order 0 is the start/finish line;
    /// intermediate checkpoints are numbered 1, 2, 3, ... in driving direction.
    /// Attach a Box Collider with Is Trigger enabled.
    /// </summary>
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private int orderIndex = 0;

        [Tooltip("Optional safe spot to respawn at. Defaults to this gate's transform.")]
        [SerializeField] private Transform respawnPoint;

        public int OrderIndex => orderIndex;
        public Transform RespawnPoint => respawnPoint != null ? respawnPoint : transform;

        private void OnTriggerEnter(Collider other)
        {
            CarProgress progress = other.GetComponentInParent<CarProgress>();
            if (progress != null)
                progress.PassCheckpoint(orderIndex, RespawnPoint);
        }
    }
}
