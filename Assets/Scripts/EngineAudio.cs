using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Plays a looped engine clip and maps its pitch to the car's speed.
    /// Assign an engine AudioClip in the Inspector.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class EngineAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip engineClip;
        [SerializeField] private float idlePitch = 0.65f;
        [SerializeField] private float maxPitch = 2.0f;
        [SerializeField] private float idleVolume = 0.16f;
        [SerializeField] private float maxVolume = 0.32f;
        [SerializeField] private float maxSpeedKmh = 120f;

        private AudioSource source;
        private CarController controller;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            controller = GetComponent<CarController>();
        }

        private void Start()
        {
            if (engineClip == null)
                return;

            source.clip = engineClip;
            source.loop = true;
            source.Play();
        }

        private void Update()
        {
            if (engineClip == null || controller == null)
                return;

            float speedRatio = Mathf.Clamp01(controller.SpeedKmh / maxSpeedKmh);
            source.pitch = Mathf.Lerp(idlePitch, maxPitch, speedRatio);
            source.volume = Mathf.Lerp(idleVolume, maxVolume, speedRatio);
        }
    }
}
