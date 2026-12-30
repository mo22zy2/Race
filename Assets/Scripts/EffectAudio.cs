using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Plays pickup, collision and respawn SFX on one car.
    /// Assign clips in the Inspector; missing clips are ignored safely.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class EffectAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private AudioClip collisionClip;
        [SerializeField] private AudioClip respawnClip;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
        }

        private void Start()
        {
            CarController controller = GetComponentInParent<CarController>();
            if (controller != null) controller.CollisionOccurred += _ => Play(collisionClip);

            PowerUpState powerUps = GetComponentInParent<PowerUpState>();
            if (powerUps != null) powerUps.EffectApplied += _ => Play(pickupClip);

            CarRespawn respawn = GetComponentInParent<CarRespawn>();
            if (respawn != null) respawn.Respawned += () => Play(respawnClip);
        }

        private void Play(AudioClip clip)
        {
            if (clip != null)
                source.PlayOneShot(clip);
        }
    }
}
