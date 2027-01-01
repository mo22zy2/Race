using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Plays one-shot gameplay SFX on one car: pickup, collision, respawn,
    /// jump, nitro activation. Countdown beeps and the victory sound are
    /// global, so only Player 1's EffectAudio plays them (avoids doubling).
    /// Assign clips in the Inspector; missing clips are ignored safely.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class EffectAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip collisionClip;
        [SerializeField] private AudioClip respawnClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip nitroClip;
        [SerializeField] private AudioClip countdownClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip blockedClip;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
        }

        private void Start()
        {
            CarController controller = GetComponentInParent<CarController>();
            if (controller != null)
            {
                controller.CollisionOccurred += _ => Play(collisionClip);
                controller.Jumped += _ => Play(jumpClip);
            }

            PowerUpState powerUps = GetComponentInParent<PowerUpState>();
            if (powerUps != null)
            {
                powerUps.EffectApplied += _ => Play(pickupClip);
                powerUps.EffectBlocked += _ => Play(blockedClip != null ? blockedClip : collisionClip);
                powerUps.NitroActivated += () => Play(nitroClip != null ? nitroClip : pickupClip);
            }

            CarRespawn respawn = GetComponentInParent<CarRespawn>();
            if (respawn != null) respawn.Respawned += () => Play(respawnClip);

            CarProgress progress = GetComponentInParent<CarProgress>();
            RaceManager raceManager = FindObjectOfType<RaceManager>();
            if (progress != null && progress.PlayerIndex == 1 && raceManager != null)
            {
                raceManager.CountdownTick += _ => Play(countdownClip);
                raceManager.WinnerDecided += _ => Play(victoryClip);
            }
        }

        private void Play(AudioClip clip)
        {
            if (clip != null)
                source.PlayOneShot(clip);
        }
    }
}
