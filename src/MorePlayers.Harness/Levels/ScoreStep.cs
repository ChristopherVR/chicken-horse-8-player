using System.Collections;
using System.Linq;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>
    /// The last half of the players reach the flag and score; the others die. Not everyone may
    /// finish, because the game gives no points for a level that is too easy.
    /// </summary>
    internal sealed class ScoreStep : ILevelStep
    {
        private const string GoalTag = "Goal";
        private const string CauseOfDeath = "Falling";
        private const int NoKiller = 0;
        private const float ReactSeconds = 5;
        private const float ScoreboardSeconds = 30;
        private const float DrawSeconds = 20;

        private readonly StageKit kit;

        public ScoreStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            var losers = match.Players.Take(kit.Options.Players / 2).ToList();
            var finishers = match.Players.Skip(losers.Count).ToList();
            var goal = Object.FindObjectsOfType<Collider2D>().First(IsGoal);
            foreach (var player in finishers)
            {
                player.CharacterInstance.PositionCharacter(goal.bounds.center);
                yield return kit.Wait.AtMost(ReactSeconds, () => player.CharacterInstance.Success);
                kit.Report.Expect(player.CharacterInstance.Success, $"player {player.networkNumber} reaches the flag");
            }

            foreach (var player in losers)
            {
                player.CharacterInstance.KillCharacter(CauseOfDeath, false, NoKiller, true);
            }

            var board = match.Control.graphScoreBoardInstance;
            yield return kit.Wait.Until("the scoreboard", ScoreboardSeconds, () => board.actuallyVisible);
            kit.Report.ExpectAll(board.playerScoreLines.Count(line => line != null), "every player has a line on the scoreboard");
            yield return kit.Wait.AtMost(DrawSeconds, () => finishers.All(player => HasPoints(board, player)));
            foreach (var player in finishers)
            {
                kit.Report.Expect(HasPoints(board, player), $"player {player.networkNumber} gets points");
            }

            kit.Evidence.Screenshot($"{level}-4-scoreboard");
        }

        private static bool HasPoints(GraphScoreBoard board, GamePlayer player) =>
            board.playerScoreLines.Any(line => line.Animal == player.CharacterInstance.CharacterSprite && line.scorePieces.Count > 0);

        private static bool IsGoal(Collider2D collider)
        {
            var tags = collider.GetComponent<CollisionTag>();
            return tags == null ? collider.tag == GoalTag : tags.ContainsAnyTag(TagComparer.Tag.Goal);
        }
    }
}
