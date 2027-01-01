using UnityEngine;

namespace Racing
{
    /// <summary>
    /// Reads keyboard input for one local player using the legacy Input Manager
    /// (Project Settings > Player > Active Input Handling = Input Manager).
    /// Player 1: W/A/S/D drive, Space jump, Left Shift nitro.
    /// Player 2: Arrow keys drive, Right Control jump, Right Shift nitro.
    /// Explicit KeyCode checks avoid the default Horizontal/Vertical axes,
    /// which would map WASD and the arrows onto the same axis.
    /// Note: cheap keyboards can ghost when both players press many keys at
    /// once (WASD + arrows + Shift + Ctrl). That is a hardware limit, not a
    /// software limit; a keyboard rated for N-key rollover avoids it.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField, Range(1, 2)]
        private int playerNumber = 1;

        /// <summary>Forward/back input in [-1, 1].</summary>
        public float Throttle { get; private set; }

        /// <summary>Steering input in [-1, 1] (positive = right).</summary>
        public float Steer { get; private set; }

        /// <summary>True only on the frame the jump key goes down.</summary>
        public bool JumpPressed { get; private set; }

        /// <summary>True while the nitro key is held.</summary>
        public bool NitroHeld { get; private set; }

        private void Update()
        {
            JumpPressed = false;

            if (playerNumber == 1)
            {
                Throttle = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                Steer = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
                JumpPressed = Input.GetKeyDown(KeyCode.Space);
                NitroHeld = Input.GetKey(KeyCode.LeftShift);
            }
            else
            {
                Throttle = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
                Steer = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
                JumpPressed = Input.GetKeyDown(KeyCode.RightControl);
                NitroHeld = Input.GetKey(KeyCode.RightShift);
            }
        }
    }
}
