using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>Characters and scoreboards in a level.</summary>
    public sealed class LevelRules : RuleSet
    {
        public LevelRules()
        {
            In(nameof(BeeSwarm))
                .Method(nameof(BeeSwarm.Awake)).HasMax();

            In(nameof(GraphScoreBoard))
                .Method(nameof(GraphScoreBoard.SetPlayerCount)).HasMax()
                .Method(nameof(GraphScoreBoard.SetPlayerCharacter)).HasLastIndex();

            In(nameof(PlayerStatusDisplay))
                .Method(nameof(PlayerStatusDisplay.SetSlotCount)).HasMax(total: 2);

            In(nameof(ChallengeScoreboard))
                .Constructor.HasMax(total: 3)
                .Method(nameof(ChallengeScoreboard.SetPlayerCharacter)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetPlayerAlive)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetPlayerCoins)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetPlayerEndTime)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetPlayerGSID)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetPlayerDisconnected)).HasMax()
                .Method(nameof(ChallengeScoreboard.ResetRound)).HasMax()
                .Method(nameof(ChallengeScoreboard.SetWorldRecord)).HasMax(total: 2, occurrences: 1)
                .Method(nameof(ChallengeScoreboard.CountCoins)).HasMax()
                .Method(nameof(ChallengeScoreboard.RunWasSuccessful)).HasMax()
                .Method(nameof(ChallengeScoreboard.CollectPlayerIds)).HasMax(total: 2)
                .Iterator(nameof(ChallengeScoreboard.showResult)).HasMax(total: 3, occurrences: new[] { 1, 2 });
        }
    }
}
