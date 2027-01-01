using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Hand-placed speed-pad tile with a trigger collider (SkyRoads boost strip).
    /// Unlike PowerUpPickup it does not hide after use: any car entering it gets
    /// the short speed boost from PowerUpState.ApplySpeedPad. Place one trigger
    /// volume flat on the road in the Editor and give it a bright material.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpeedPad : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float retriggerCooldown = 1f;

        private float readyTime;

        /// <summary>Raised when a car is boosted (for boost SFX/VFX).</summary>
        public event Action<PowerUpState> Boosted;

        private void Awake()
        {
            Collider area = GetComponent<Collider>();
            area.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < readyTime)
                return;

            PowerUpState state = other.GetComponentInParent<PowerUpState>();
            if (state == null)
                return;

            state.ApplySpeedPad();
            readyTime = Time.time + retriggerCooldown;
            Boosted?.Invoke(state);
        }
    }
}
