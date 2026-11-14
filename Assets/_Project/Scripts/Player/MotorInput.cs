using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    /// <summary>
    /// One immutable snapshot of devices per frame. This is the only place the motor reads input, so
    /// nothing downstream needs a device and any state can be driven from a probe with a synthesised snapshot.
    /// </summary>
    public struct MotorInput
    {
        public Vector2 Move;
        public Vector2 LookDelta;

        public bool JumpPressed;
        public bool JumpHeld;
        public bool SprintHeld;
        public bool ClimbHeld;
        public bool DashPressed;
        public bool ProneHeld;
        public bool CrouchToggled;
        public bool CursorTogglePressed;

        public bool HasMove
        {
            get { return Move.sqrMagnitude > 0.01f; }
        }

        public static MotorInput Read()
        {
            MotorInput input = default(MotorInput);

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.Move.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.Move.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.Move.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.Move.x -= 1f;

                input.JumpPressed = keyboard.spaceKey.wasPressedThisFrame;
                input.JumpHeld = keyboard.spaceKey.isPressed;
                input.SprintHeld = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
                input.ClimbHeld = keyboard.eKey.isPressed;
                input.DashPressed = keyboard.fKey.wasPressedThisFrame;
                input.ProneHeld = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
                input.CrouchToggled = keyboard.cKey.wasPressedThisFrame;
                input.CursorTogglePressed = keyboard.escapeKey.wasPressedThisFrame;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null) input.LookDelta = mouse.delta.ReadValue();

            input.Move = Vector2.ClampMagnitude(input.Move, 1f);
            return input;
        }

        /// <summary>A snapshot with only movement held — used by probes and by camera-relative previews.</summary>
        public static MotorInput Held(Vector2 move)
        {
            MotorInput input = default(MotorInput);
            input.Move = Vector2.ClampMagnitude(move, 1f);
            return input;
        }
    }
}
