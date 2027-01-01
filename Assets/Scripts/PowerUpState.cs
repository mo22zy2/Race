using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Holds active power-up timers on one car and drives CarController.SpeedMultiplier.
    /// Nitro is a banked charge: the Nitro pickup adds <see cref="nitroDuration"/>
    /// seconds to the bank, and holding the player's nitro key (see
    /// PlayerInputReader) spends it while boosting. Shield blocks SlowTrap.
    /// SpeedPad is a track tile effect applied by SpeedPad, not a carried item.
    /// </summary>
    [RequireComponent(typeof(CarController))]
    public class PowerUpState : MonoBehaviour
    {
        [Header("Nitro (banked seconds, spent while the nitro key is held)")]
        [SerializeField] private float nitroDuration = 3f;
        [SerializeField] private float maxNitroBanked = 9f;
        [SerializeField] private float nitroMultiplier = 1.55f;

        [Header("Shield / Slow trap")]
        [SerializeField] private float shieldDuration = 6f;
        [SerializeField] private float slowDuration = 3f;
        [SerializeField] private float slowMultiplier = 0.55f;

        [Header("Speed pad tile")]
        [SerializeField] private float speedPadDuration = 1.25f;
        [SerializeField] private float speedPadMultiplier = 1.75f;

        private CarController controller;
        private PlayerInputReader inputReader;

        /// <summary>Banked nitro seconds remaining (spent while nitro is held).</summary>
        public float NitroTimeLeft { get; private set; }

        /// <summary>True while banked nitro is actively being spent.</summary>
        public bool NitroActive { get; private set; }

        /// <summary>Banked nitro as a fraction of the bank cap, for HUD bars.</summary>
        public float NitroCharge01 => maxNitroBanked > 0f ? Mathf.Clamp01(NitroTimeLeft / maxNitroBanked) : 0f;

        public float ShieldTimeLeft { get; private set; }
        public float SlowTimeLeft { get; private set; }
        public float SpeedPadTimeLeft { get; private set; }
        public bool HasShield => ShieldTimeLeft > 0f;

        /// <summary>Raised whenever a pickup effect is applied (pickup SFX).</summary>
        public event Action<PowerUpType> EffectApplied;

        /// <summary>Raised when a negative effect is blocked by the shield (block SFX).</summary>
        public event Action<PowerUpType> EffectBlocked;

        /// <summary>Raised on the frame nitro spending starts (nitro SFX/VFX edge).</summary>
        public event Action NitroActivated;

        private void Awake()
        {
            controller = GetComponent<CarController>();
            inputReader = GetComponent<PlayerInputReader>();
        }

        private void Update()
        {
            bool wasActive = NitroActive;

            bool wantsNitro = inputReader != null && inputReader.NitroHeld && controller.ControlsEnabled;
            NitroActive = wantsNitro && NitroTimeLeft > 0f;
            if (NitroActive)
            {
                NitroTimeLeft = Mathf.Max(0f, NitroTimeLeft - Time.deltaTime);
                if (NitroTimeLeft <= 0f)
                    NitroActive = false;
            }

            if (NitroActive && !wasActive)
                NitroActivated?.Invoke();

            ShieldTimeLeft = Mathf.Max(0f, ShieldTimeLeft - Time.deltaTime);
            SlowTimeLeft = Mathf.Max(0f, SlowTimeLeft - Time.deltaTime);
            SpeedPadTimeLeft = Mathf.Max(0f, SpeedPadTimeLeft - Time.deltaTime);

            float multiplier = 1f;
            if (NitroActive) multiplier *= nitroMultiplier;
            if (SpeedPadTimeLeft > 0f) multiplier *= speedPadMultiplier;
            if (SlowTimeLeft > 0f) multiplier *= slowMultiplier;
            controller.SpeedMultiplier = multiplier;
        }

        /// <summary>Applies a carried/tile power-up. Returns false if it was blocked (shield vs slow trap).</summary>
        public bool Apply(PowerUpType type)
        {
            switch (type)
            {
                case PowerUpType.Nitro:
                    NitroTimeLeft = Mathf.Min(NitroTimeLeft + nitroDuration, maxNitroBanked);
                    break;
                case PowerUpType.Shield:
                    ShieldTimeLeft = shieldDuration;
                    SlowTimeLeft = 0f;
                    break;
                case PowerUpType.SlowTrap:
                    if (HasShield)
                    {
                        EffectBlocked?.Invoke(type);
                        return false;
                    }
                    SlowTimeLeft = slowDuration;
                    NitroTimeLeft = 0f;
                    NitroActive = false;
                    break;
                case PowerUpType.SpeedPad:
                    ApplySpeedPad();
                    return true;
            }

            EffectApplied?.Invoke(type);
            return true;
        }

        /// <summary>Applies the SpeedPad track-tile boost to this car.</summary>
        public void ApplySpeedPad()
        {
            SpeedPadTimeLeft = speedPadDuration;
            EffectApplied?.Invoke(PowerUpType.SpeedPad);
        }

        public void ClearAll()
        {
            NitroTimeLeft = 0f;
            NitroActive = false;
            ShieldTimeLeft = 0f;
            SlowTimeLeft = 0f;
            SpeedPadTimeLeft = 0f;
            controller.SpeedMultiplier = 1f;
        }
    }
}
