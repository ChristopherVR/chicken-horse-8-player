using System.Collections.Generic;
using InControl;
using UnityEngine;

namespace MorePlayers.Harness.Input
{
    /// <summary>A gamepad that exists only in InControl, so presses take the same route as real ones.</summary>
    internal sealed class VirtualPad : InputDevice
    {
        public const InputControlType Accept = InputControlType.Action1;
        public const InputControlType Rotate = InputControlType.RightBumper;
        public const InputControlType Scoreboard = InputControlType.Back;

        /// <summary>After any real gamepads.</summary>
        private const int FirstSortOrder = 1000;

        private static readonly InputControlType[] Sticks =
        {
            InputControlType.LeftStickLeft, InputControlType.LeftStickRight, InputControlType.LeftStickUp, InputControlType.LeftStickDown,
        };

        private static readonly InputControlType[] Buttons =
        {
            Accept, InputControlType.Action2, InputControlType.Action3, InputControlType.Action4,
            InputControlType.LeftBumper, Rotate, InputControlType.Start, Scoreboard,
        };

        private readonly HashSet<InputControlType> held = new HashSet<InputControlType>();

        public VirtualPad(int number)
            : base($"Virtual pad {number}")
        {
            SortOrder = FirstSortOrder + number;
            foreach (var control in Sticks)
            {
                AddControl(control, control.ToString());
            }

            foreach (var control in Buttons)
            {
                AddControl(control, control.ToString());
            }
        }

        public Vector2 Stick { get; set; }

        public void Hold(InputControlType button) => held.Add(button);

        public void Release(InputControlType button) => held.Remove(button);

        public override void Update(ulong updateTick, float deltaTime)
        {
            UpdateLeftStickWithValue(Stick, updateTick, deltaTime);
            foreach (var button in Buttons)
            {
                UpdateWithState(button, held.Contains(button), updateTick, deltaTime);
            }
        }
    }
}
