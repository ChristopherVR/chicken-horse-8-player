using System.Collections;
using InControl;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Reporting;
using MorePlayers.Harness.Running;

namespace MorePlayers.Harness.Stages
{
    /// <summary>What every stage works with.</summary>
    internal sealed class StageKit
    {
        /// <summary>Long enough for the game to see at any frame rate.</summary>
        private const float PressSeconds = 0.08f;

        public StageKit(RunOptions options, Report report, Waiter wait, PadRack pads, Evidence evidence)
        {
            Options = options;
            Report = report;
            Wait = wait;
            Pads = pads;
            Evidence = evidence;
        }

        public RunOptions Options { get; }

        public Report Report { get; }

        public Waiter Wait { get; }

        public PadRack Pads { get; }

        public Evidence Evidence { get; }

        public IEnumerator Press(VirtualPad pad, InputControlType button)
        {
            pad.Hold(button);
            yield return Wait.Seconds(PressSeconds);
            pad.Release(button);
            yield return Wait.Seconds(PressSeconds);
        }
    }
}
