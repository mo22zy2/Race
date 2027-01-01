using System;
using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Rigidbody-based arcade car movement. No WheelCollider is used (see AGENTS.md).
    /// Ground driving applies force along the car's forward axis; steering turns
    /// around Y scaled by forward speed. Airborne, steering and throttle work at
    /// reduced strength so the car stays controllable over SkyRoads gaps.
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

        [Header("Jump & air control")]
        [SerializeField] private float jumpForce = 5.2f;
        [SerializeField] private float jumpBufferTime = 0.15f;
        [SerializeField] private float airDriveFactor = 0.25f;
        [SerializeField] private float airSteerFactor = 0.35f;
        [SerializeField, Range(0f, 1f)] private float airGripFactor = 0.12f;

        [Header("Grounding")]
        [SerializeField] private float groundCheckDistance = 1.1f;
        [SerializeField] private float downForce = 18f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody rb;
        private PlayerInputReader inputReader;
        private float throttle;
        private float steer;
        private float collisionCooldown;
        private float jumpBuffer;

        /// <summary>Multiplier applied to top speed by power-ups (1 = normal).</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>Set false when the race has ended so cars coast to a stop.</summary>
        public bool ControlsEnabled { get; set; } = true;

        public bool IsGrounded { get; private set; }

        /// <summary>True while the car is not touching the ground.</summary>
        public bool IsAirborne => !IsGrounded;

        /// <summary>Current Rigidbody velocity (for checkpoint direction checks).</summary>
        public Vector3 Velocity => rb != null ? rb.velocity : Vector3.zero;

        /// <summary>Forward speed in kilometres per hour, for the HUD.</summary>
        public float SpeedKmh => Mathf.Abs(Vector3.Dot(rb.velocity, transform.forward)) * 3.6f;

        /// <summary>Raised on a meaningful collision, for collision SFX.</summary>
        public event Action<Collision> CollisionOccurred;

        /// <summary>Raised when a jump impulse is applied (player jump or JumpPad), for jump SFX.</summary>
        public event Action<CarController> Jumped;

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

            if (inputReader.JumpPressed)
                jumpBuffer = jumpBufferTime;

            if (collisionCooldown > 0f)
                collisionCooldown -= Time.deltaTime;
        }

        private void FixedUpdate()
        {
            CheckGrounded();

            if (jumpBuffer > 0f)
                jumpBuffer -= Time.fixedDeltaTime;

            if (ControlsEnabled && inputReader != null)
            {
                if (jumpBuffer > 0f && IsGrounded)
                {
                    jumpBuffer = 0f;
                    ApplyJumpImpulse(transform.up * jumpForce);
                }

                if (IsGrounded)
                {
                    ApplyDrive(1f);
                    ApplySteering(1f);
                }
                else
                {
                    ApplyDrive(airDriveFactor);
                    ApplySteering(airSteerFactor);
                }
            }

            ApplyGrip(IsGrounded ? 1f : airGripFactor);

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

        private void ApplyDrive(float factor)
        {
            float forwardSpeed = Vector3.Dot(rb.velocity, transform.forward);
            float topSpeed = maxSpeed * SpeedMultiplier;
            float accel = acceleration * factor;

            if (throttle > 0f)
            {
                if (forwardSpeed < topSpeed)
                    rb.AddForce(transform.forward * accel * throttle, ForceMode.Acceleration);
            }
            else if (throttle < 0f)
            {
                if (forwardSpeed > 0.5f)
                    rb.AddForce(-transform.forward * brakeForce * factor, ForceMode.Acceleration);
                else if (forwardSpeed > -reverseMaxSpeed)
                    rb.AddForce(transform.forward * accel * throttle, ForceMode.Acceleration);
            }
        }

        private void ApplySteering(float factor)
        {
            float forwardSpeed = Vector3.Dot(rb.velocity, transform.forward);
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 6f);
            float direction = forwardSpeed < -0.5f ? -1f : 1f;
            float angle = steer * turnRate * factor * speedFactor * direction * Time.fixedDeltaTime;
            Quaternion turn = Quaternion.Euler(0f, angle, 0f);
            rb.MoveRotation(rb.rotation * turn);
        }

        private void ApplyGrip(float strengthFactor)
        {
            if (strengthFactor <= 0f)
                return;

            Vector3 lateral = transform.right * Vector3.Dot(rb.velocity, transform.right);
            rb.velocity -= lateral * Mathf.Clamp01(lateralGrip * strengthFactor * Time.fixedDeltaTime);
        }

        /// <summary>Used by the player's jump key and by jump pads.</summary>
        public void ApplyJumpImpulse(Vector3 impulse)
        {
            rb.AddForce(impulse, ForceMode.VelocityChange);
            Jumped?.Invoke(this);
        }

        /// <summary>Resets velocity and places the car at an explicit position/rotation (respawn fallback).</summary>
        public void ResetToPose(Vector3 position, Quaternion rotation)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = position;
            rb.rotation = rotation;
            transform.SetPositionAndRotation(position, rotation);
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
