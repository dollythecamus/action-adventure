using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    /// <summary>
    /// One immutable snapshot of devices per frame. This is the only place the motor reads input, so
    /// nothing downstream needs a device and any state can be driven from a probe with a synthesised snapshot.
    ///
    /// The key map is hers (2026-11-17, D27.1): WASD move · Space jump / climb entry / wall jump · Shift dash ·
    /// Ctrl crouch (tap) and prone (hold). There is no sprint key — sprint is a momentum tier (D27.2) — and no
    /// separate climb key.
    ///
    /// <see cref="CtrlHoldTime"/> is the one value a device cannot hand over: it is the number of seconds Ctrl has
    /// been continuously down, accumulated by <see cref="PlayerMotor"/> and passed in. Keeping it in the snapshot
    /// rather than inside a state keeps the probe seam intact — a probe synthesises it like any other value.
    /// </summary>
    public struct MotorInput
    {
        public Vector2 Move;
        public Vector2 LookDelta;

        /// <summary>Space pressed this frame — jump, climb entry, or wall jump depending on the state.</summary>
        public bool JumpPressed;

        /// <summary>Space held.</summary>
        public bool JumpHeld;

        /// <summary>Shift pressed this frame — dash.</summary>
        public bool DashPressed;

        /// <summary>Ctrl pressed this frame — crouch toggle, get up from prone, or the start of a slide.</summary>
        public bool CtrlPressed;

        /// <summary>Ctrl held on this frame.</summary>
        public bool CtrlHeld;

        /// <summary>Seconds Ctrl has been held continuously; 0 on the frame it is released.</summary>
        public float CtrlHoldTime;

        public bool CursorTogglePressed;

        public bool HasMove
        {
            get { return Move.sqrMagnitude > 0.01f; }
        }

        public static MotorInput Read(float ctrlHoldTime)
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
                input.DashPressed = keyboard.leftShiftKey.wasPressedThisFrame || keyboard.rightShiftKey.wasPressedThisFrame;
                input.CtrlPressed = keyboard.leftCtrlKey.wasPressedThisFrame || keyboard.rightCtrlKey.wasPressedThisFrame;
                input.CtrlHeld = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;
                input.CtrlHoldTime = input.CtrlHeld ? ctrlHoldTime : 0f;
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
