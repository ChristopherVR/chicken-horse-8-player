using System.Collections.Generic;
using System.Linq;
using InControl;
using UnityEngine;

namespace MorePlayers.Harness.Input
{
    /// <summary>The virtual gamepads that are plugged in.</summary>
    internal sealed class PadRack
    {
        private readonly List<VirtualPad> pads = new List<VirtualPad>();

        public VirtualPad this[int index] => pads[index];

        /// <summary>How many the game made a controller for.</summary>
        public int Recognised => GameState.GetInstance().Controllers.OfType<X360Controller>().Count(c => c.GetInputDevice() is VirtualPad);

        public void PlugIn(int count)
        {
            // Games side by side cannot all have the focus.
            InputManager.SuspendInBackground = false;
            for (var number = 1; number <= count; number++)
            {
                var pad = new VirtualPad(number);
                pads.Add(pad);
                InputManager.AttachDevice(pad);
            }
        }

        public VirtualPad Of(Player player) => (VirtualPad)((X360Controller)player.UseController).GetInputDevice();

        public void PushAllSticks(Vector2 direction) => pads.ForEach(pad => pad.Stick = direction);
    }
}
