using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Rigidbody-based arcade car movement. No WheelCollider is used (see AGENTS.md).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float maxSpeed = 26f;
        [SerializeField] private float reverseMaxSpeed = 9f;
        [SerializeField] private float acceleration = 38f;
        [SerializeField] private float brakeForce = 55f;
        [SerializeField] private float turnRate = 115f;
        [SerializeField] private float lateralGrip = 8f;

        [Header("Grounding")]
        [SerializeField] private float groundCheckDistance = 1.1f;
        [SerializeField] private float downForce = 18f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody rb;
        private PlayerInputReader inputReader;
        private float throttle;
        private float steer;
        private float collisionCooldown;

        /// <summary>Multiplier applied to top speed by power-ups (1 = normal).</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>Set false when the race has ended so cars coast to a stop.</summary>
        public bool ControlsEnabled { get; set; } = true;

        public bool IsGrounded { get; private set; }

        /// <summary>Forward speed in kilometres per hour, for the HUD.</summary>
        public float SpeedKmh => Mathf.Abs(Vector3.Dot(rb.velocity, transform.forward)) * 3.6f;

        /// <summary>Raised on a meaningful collision, for Dev B's collision SFX.</summary>
        public event Action<Collision> CollisionOccurred;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            inputReader = GetComponent<PlayerInputReader>();
            rb.maxAngularVelocity = 0f;
        }

        private void Update()
        {
            if (inputReader == null || !ControlsEnabled)
            {
                throttle = 0f;
                steer = 0f;
                return;
            }

            throttle = inputReader.Throttle;
            steer = inputReader.Steer;

            if (collisionCooldown > 0f)
                collisionCooldown -= Time.deltaTime;
        }

        private void FixedUpdate()
        {
            CheckGrounded();

            if (ControlsEnabled && inputReader != null && IsGrounded)
            {
                ApplyDrive();
                ApplySteering();
            }

            ApplyGrip();

            if (IsGrounded)
                rb.AddForce(-transform.up * downForce, ForceMode.Force);
        }

        private void CheckGrounded()
        {
            Vector3 origin = transform.position + Vector3.up * 0.25f;
            IsGrounded = Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore)
                && hit.rigidbody != rb;
        }

        private void ApplyDrive()
        {
            float forwardSpeed = Vector3.Dot(rb.velocity, transform.forward);
            float topSpeed = maxSpeed * SpeedMultiplier;

            if (throttle > 0f)
            {
                if (forwardSpeed < topSpeed)
                    rb.AddForce(transform.forward * acceleration * throttle, ForceMode.Acceleration);
            }
            else if (throttle < 0f)
            {
                if (forwardSpeed > 0.5f)
                    rb.AddForce(-transform.forward * brakeForce, ForceMode.Acceleration);
                else if (forwardSpeed > -reverseMaxSpeed)
                    rb.AddForce(transform.forward * acceleration * throttle, ForceMode.Acceleration);
            }
        }

        private void ApplySteering()
        {
            float forwardSpeed = Vector3.Dot(rb.velocity, transform.forward);
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 6f);
            float direction = forwardSpeed < -0.5f ? -1f : 1f;
            float angle = steer * turnRate * speedFactor * direction * Time.fixedDeltaTime;
            Quaternion turn = Quaternion.Euler(0f, angle, 0f);
            rb.MoveRotation(rb.rotation * turn);
        }

        private void ApplyGrip()
        {
            Vector3 lateral = transform.right * Vector3.Dot(rb.velocity, transform.right);
            rb.velocity -= lateral * Mathf.Clamp01(lateralGrip * Time.fixedDeltaTime);
        }

        /// <summary>Used by jump pads and respawn logic.</summary>
        public void ApplyJumpImpulse(Vector3 impulse)
        {
            rb.AddForce(impulse, ForceMode.VelocityChange);
        }

        /// <summary>Resets velocity and places the car at a checkpoint or start position.</summary>
        public void ResetToTransform(Transform target)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = target.position;
            rb.rotation = target.rotation;
            transform.SetPositionAndRotation(target.position, target.rotation);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collisionCooldown > 0f || collision.relativeVelocity.magnitude < 2.5f)
                return;

            collisionCooldown = 0.25f;
            CollisionOccurred?.Invoke(collision);
        }
    }
}
