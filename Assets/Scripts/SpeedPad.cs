using System;
using System.Collections.Generic;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Hand-placed speed-pad tile with a trigger collider (SkyRoads boost strip).
    /// Unlike PowerUpPickup it does not hide after use: any car entering it gets
    /// the short speed boost from PowerUpState.ApplySpeedPad. The retrigger
    /// cooldown is tracked per car so one player crossing never blocks the other.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpeedPad : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float retriggerCooldown = 1f;

        private readonly Dictionary<int, float> nextReadyTime = new Dictionary<int, float>();

        /// <summary>Raised when a car is boosted (for boost SFX/VFX).</summary>
        public event Action<PowerUpState> Boosted;

        private void Awake()
        {
            Collider area = GetComponent<Collider>();
            area.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PowerUpState state = other.GetComponentInParent<PowerUpState>();
            if (state == null)
                return;

            int carId = state.GetInstanceID();
            if (nextReadyTime.TryGetValue(carId, out float ready) && Time.time < ready)
                return;

            state.ApplySpeedPad();
            nextReadyTime[carId] = Time.time + retriggerCooldown;
            Boosted?.Invoke(state);
        }
    }
}
