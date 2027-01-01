using System;
using System.Collections.Generic;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Hand-placed launch pad with a trigger collider. Sends a car over SkyRoads-style gaps.
    /// Cooldown is tracked per car so both players can use the same pad independently.
    /// </summary>
    public class JumpPad : MonoBehaviour
    {
        [SerializeField] private Vector3 launchImpulse = new Vector3(0f, 13f, 0f);
        [SerializeField] private float forwardBoost = 5f;
        [SerializeField, Min(0f)] private float retriggerCooldown = 0.5f;

        private readonly Dictionary<int, float> nextReadyTime = new Dictionary<int, float>();

        /// <summary>Raised when a car is launched (for jump SFX/VFX).</summary>
        public event Action<CarController> Launched;

        private void OnTriggerEnter(Collider other)
        {
            CarController car = other.GetComponentInParent<CarController>();
            if (car == null)
                return;

            int carId = car.GetInstanceID();
            if (nextReadyTime.TryGetValue(carId, out float ready) && Time.time < ready)
                return;

            Vector3 impulse = launchImpulse + car.transform.forward * forwardBoost;
            car.ApplyJumpImpulse(impulse);
            nextReadyTime[carId] = Time.time + retriggerCooldown;
            Launched?.Invoke(car);
        }
    }
}
