using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Emits tire smoke while grounded and turning hard or braking at speed.
    /// Attach two Particle Systems at the rear wheels.
    /// </summary>
    public class TireSmoke : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] smokeSystems;
        [SerializeField] private float minimumSpeedKmh = 12f;
        [SerializeField] private float emissionRate = 25f;
        [SerializeField] private float minimumSteer = 0.5f;

        private CarController controller;
        private PlayerInputReader input;
        private bool active;

        private void Awake()
        {
            controller = GetComponent<CarController>();
            input = GetComponent<PlayerInputReader>();
            if (smokeSystems == null || smokeSystems.Length == 0 || System.Array.TrueForAll(smokeSystems, s => s == null))
            {
                var found = new System.Collections.Generic.List<ParticleSystem>();
                foreach (ParticleSystem ps in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (ps.gameObject.name.StartsWith("Smoke"))
                        found.Add(ps);
                }
                smokeSystems = found.ToArray();
            }

            foreach (ParticleSystem system in smokeSystems)
            {
                if (system == null)
                    continue;

                var main = system.main;
                main.playOnAwake = false;
                main.startLifetime = 0.5f;
                main.startSpeed = 0.9f;
                main.startSize = 0.38f;
                main.startColor = new Color(0.85f, 0.85f, 0.85f, 0.45f);
                main.simulationSpace = ParticleSystemSimulationSpace.World;

                var emission = system.emission;
                emission.rateOverTime = 0f;
                system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void Update()
        {
            bool drifting = controller != null && controller.IsGrounded
                && controller.SpeedKmh >= minimumSpeedKmh
                && input != null
                && (Mathf.Abs(input.Steer) >= minimumSteer || input.Throttle < -0.5f);

            if (drifting == active)
                return;

            active = drifting;
            if (smokeSystems == null)
                return;

            foreach (ParticleSystem system in smokeSystems)
            {
                if (system == null)
                    continue;

                var emission = system.emission;
                emission.rateOverTime = active ? emissionRate : 0f;
                if (active) system.Play();
            }
        }
    }
}
