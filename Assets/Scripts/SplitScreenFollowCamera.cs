using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Follows one car and draws half of the screen.
    /// Horizontal split (default): Player 1 = top half, Player 2 = bottom half.
    /// Vertical split (legacy): Player 1 = left, Player 2 = right.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class SplitScreenFollowCamera : MonoBehaviour
    {
        [SerializeField, Range(1, 2)]
        private int playerIndex = 1;

        [SerializeField] private bool horizontalSplit = true;

        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.8f, -7.8f);
        [SerializeField] private float lookAhead = 6f;
        [SerializeField] private float positionSmoothing = 9f;
        [SerializeField] private float rotationSmoothing = 10f;

        private Camera cam;

        public int PlayerIndex => playerIndex;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            // Camera.rect origin is the bottom-left corner, so the top half is y = 0.5.
            cam.rect = horizontalSplit
                ? (playerIndex == 1 ? new Rect(0f, 0.5f, 1f, 0.5f) : new Rect(0f, 0f, 1f, 0.5f))
                : (playerIndex == 1 ? new Rect(0f, 0f, 0.5f, 1f) : new Rect(0.5f, 0f, 0.5f, 1f));

            // Unity allows only one active AudioListener.
            AudioListener listener = GetComponent<AudioListener>();
            if (listener != null && playerIndex != 1)
                listener.enabled = false;
        }

        private void Start()
        {
            if (target == null)
            {
                foreach (CarProgress car in FindObjectsOfType<CarProgress>())
                {
                    if (car.PlayerIndex == playerIndex)
                    {
                        target = car.transform;
                        break;
                    }
                }
            }

            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desiredPosition = target.position + target.rotation * offset;
            float t = 1f - Mathf.Exp(-positionSmoothing * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, t);

            Vector3 lookPoint = target.position + target.forward * lookAhead + Vector3.up * 1.2f;
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position);
            float r = 1f - Mathf.Exp(-rotationSmoothing * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, r);
        }

        /// <summary>Used by the race manager to point a camera at a respawning car immediately.</summary>
        public void SnapToTarget()
        {
            if (target == null)
                return;

            transform.position = target.position + target.rotation * offset;
            transform.rotation = Quaternion.LookRotation(
                target.position + target.forward * lookAhead + Vector3.up * 1.2f - transform.position);
        }
    }
}
