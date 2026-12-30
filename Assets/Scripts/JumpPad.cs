using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Hand-placed launch pad with a trigger collider. Sends a car over SkyRoads-style gaps.
    /// </summary>
    public class JumpPad : MonoBehaviour
    {
        [SerializeField] private Vector3 launchImpulse = new Vector3(0f, 13f, 0f);
        [SerializeField] private float forwardBoost = 5f;
        [SerializeField, Min(0f)] private float retriggerCooldown = 0.5f;

        private float readyTime;

        /// <summary>Raised when a car is launched (for jump SFX/VFX).</summary>
        public event Action<CarController> Launched;

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < readyTime)
                return;

            CarController car = other.GetComponentInParent<CarController>();
            if (car == null)
                return;

            Vector3 impulse = launchImpulse + car.transform.forward * forwardBoost;
            car.ApplyJumpImpulse(impulse);
            readyTime = Time.time + retriggerCooldown;
            Launched?.Invoke(car);
        }
    }
}
