using System;
using System.Collections;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Hand-placed collectible or hazard tile with a trigger collider.
    /// Hides itself after pickup and reappears after respawnTime seconds.
    /// </summary>
    public class PowerUpPickup : MonoBehaviour
    {
        [SerializeField] private PowerUpType powerUpType = PowerUpType.Nitro;
        [SerializeField, Min(0f)] private float respawnTime = 8f;

        private Collider area;
        private Renderer visual;
        private bool available = true;

        public PowerUpType Type => powerUpType;
        public event Action<PowerUpState, PowerUpType> PickedUp;

        private void Awake()
        {
            area = GetComponent<Collider>();
            visual = GetComponentInChildren<Renderer>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!available)
                return;

            PowerUpState state = other.GetComponentInParent<PowerUpState>();
            if (state == null)
                return;

            // A shielded car blocks a Slow Trap: the tile stays armed for the other player.
            if (!state.Apply(powerUpType))
                return;

            PickedUp?.Invoke(state, powerUpType);

            if (respawnTime > 0f)
                StartCoroutine(RespawnAfterDelay());
            else
                SetAvailable(false);
        }

        private IEnumerator RespawnAfterDelay()
        {
            SetAvailable(false);
            yield return new WaitForSeconds(respawnTime);
            SetAvailable(true);
        }

        private void SetAvailable(bool value)
        {
            available = value;
            if (area != null) area.enabled = value;
            if (visual != null) visual.enabled = value;
        }
    }
}
