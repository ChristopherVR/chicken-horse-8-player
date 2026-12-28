using System.Collections;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Stages;

namespace MorePlayers.Harness.Levels
{
    /// <summary>
    /// Everyone looks at the scoreboard in turn, before the first run: the game does not show it to
    /// players who died, not even at the start of the next round.
    /// </summary>
    internal sealed class ScoreboardStep : ILevelStep
    {
        /// <summary>The game ignores the button for a second after it has shown the board.</summary>
        private const float ReactSeconds = 3;
        private const float OpenSeconds = 30;

        private readonly StageKit kit;

        public ScoreboardStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            yield return kit.Wait.Until("the party box", OpenSeconds, () => match.BoxIsOpen);
            var board = match.Control.graphScoreBoardInstance;
            foreach (var player in match.Players)
            {
                var pad = kit.Pads.Of(player.LocalPlayer);
                pad.Hold(VirtualPad.Scoreboard);
                yield return kit.Wait.AtMost(ReactSeconds, () => board.Showing);
                kit.Report.Expect(board.Showing, $"player {player.networkNumber} opens the scoreboard");
                pad.Release(VirtualPad.Scoreboard);
                yield return kit.Wait.AtMost(ReactSeconds, () => !board.Showing);
            }
        }
    }
}
