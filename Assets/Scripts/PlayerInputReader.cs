using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Reads keyboard input for one local player.
    /// Player 1 uses W/A/S/D; Player 2 uses the arrow keys.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField, Range(1, 2)]
        private int playerNumber = 1;

        public float Throttle { get; private set; }
        public float Steer { get; private set; }

        private void Update()
        {
            if (playerNumber == 1)
            {
                Throttle = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                Steer = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
            }
            else
            {
                Throttle = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
                Steer = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
            }
        }
    }
}
