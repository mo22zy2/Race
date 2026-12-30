using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Holds active power-up timers on one car and drives CarController.SpeedMultiplier.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    public class PowerUpState : MonoBehaviour
    {
        [SerializeField] private float nitroDuration = 3f;
        [SerializeField] private float shieldDuration = 6f;
        [SerializeField] private float slowDuration = 3f;
        [SerializeField] private float nitroMultiplier = 1.55f;
        [SerializeField] private float slowMultiplier = 0.55f;

        private CarController controller;

        public float NitroTimeLeft { get; private set; }
        public float ShieldTimeLeft { get; private set; }
        public float SlowTimeLeft { get; private set; }
        public bool HasShield => ShieldTimeLeft > 0f;

        /// <summary>Raised whenever an effect is applied (for pickup SFX and VFX).</summary>
        public event Action<PowerUpType> EffectApplied;

        private void Awake()
        {
            controller = GetComponent<CarController>();
        }

        private void Update()
        {
            NitroTimeLeft = Mathf.Max(0f, NitroTimeLeft - Time.deltaTime);
            ShieldTimeLeft = Mathf.Max(0f, ShieldTimeLeft - Time.deltaTime);
            SlowTimeLeft = Mathf.Max(0f, SlowTimeLeft - Time.deltaTime);

            float multiplier = 1f;
            if (NitroTimeLeft > 0f) multiplier *= nitroMultiplier;
            if (SlowTimeLeft > 0f) multiplier *= slowMultiplier;
            controller.SpeedMultiplier = multiplier;
        }

        public void Apply(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.Nitro:
                    NitroTimeLeft = nitroDuration;
                    break;
                case PowerUpType.Shield:
                    ShieldTimeLeft = shieldDuration;
                    SlowTimeLeft = 0f;
                    break;
                case PowerUpType.SlowTrap:
                    if (HasShield)
                        return;
                    SlowTimeLeft = slowDuration;
                    NitroTimeLeft = 0f;
                    break;
            }

            EffectApplied?.Invoke(type);
        }

        public void ClearAll()
        {
            NitroTimeLeft = 0f;
            ShieldTimeLeft = 0f;
            SlowTimeLeft = 0f;
            controller.SpeedMultiplier = 1f;
        }
    }
}
