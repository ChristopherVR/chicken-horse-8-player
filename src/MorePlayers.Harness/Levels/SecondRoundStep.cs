using System.Collections;
using MorePlayers.Harness.Stages;

namespace MorePlayers.Harness.Levels
{
    /// <summary>The next round starts, and everyone can pick again.</summary>
    internal sealed class SecondRoundStep : ILevelStep
    {
        private const float RoundSeconds = 60;
        private const float ReactSeconds = 10;

        private readonly StageKit kit;

        public SecondRoundStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            yield return kit.Wait.Until("the second round", RoundSeconds, () => match.IsChoosing && match.BoxIsOpen);
            yield return kit.Wait.AtMost(ReactSeconds, () => match.BoxCursors.Count == kit.Options.Players);
            kit.Report.ExpectAll(match.BoxCursors.Count, "every player can pick again in round two");
        }
    }
}
