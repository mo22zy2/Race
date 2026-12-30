using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Emits nitro flame particles while the car's nitro effect is active.
    /// Attach two Particle Systems (one per exhaust) positioned behind the car.
    /// </summary>
    public class NitroFlames : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] flames;
        [SerializeField] private float emissionRate = 45f;

        private PowerUpState powerUps;
        private bool active;

        private void Awake()
        {
            powerUps = GetComponent<PowerUpState>();
            if (flames == null || flames.Length == 0 || System.Array.TrueForAll(flames, f => f == null))
            {
                var found = new System.Collections.Generic.List<ParticleSystem>();
                foreach (ParticleSystem ps in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (ps.gameObject.name.StartsWith("Flame"))
                        found.Add(ps);
                }
                flames = found.ToArray();
            }

            foreach (ParticleSystem system in flames)
            {
                if (system == null)
                    continue;

                var main = system.main;
                main.playOnAwake = false;
                main.startLifetime = 0.25f;
                main.startSpeed = 5f;
                main.startSize = 0.28f;
                main.startColor = new Color(1f, 0.52f, 0.1f, 0.95f);
                main.simulationSpace = ParticleSystemSimulationSpace.Local;

                var emission = system.emission;
                emission.rateOverTime = 0f;
                system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void Update()
        {
            bool shouldEmit = powerUps != null && powerUps.NitroTimeLeft > 0f;
            if (shouldEmit == active)
                return;

            active = shouldEmit;
            if (flames == null)
                return;

            foreach (ParticleSystem system in flames)
            {
                if (system == null)
                    continue;

                if (active)
                {
                    var emission = system.emission;
                    emission.rateOverTime = emissionRate;
                    system.Play();
                }
                else
                {
                    system.Stop();
                    system.Clear();
                }
            }
        }
    }
}
