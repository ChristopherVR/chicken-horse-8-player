using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>The treehouse, the couch, kick votes and saves.</summary>
    public sealed class LobbyRules : RuleSet
    {
        public LobbyRules()
        {
            In(nameof(KickTracker))
                .Constructor.HasMax(total: 3)
                .Method(nameof(KickTracker.ClearPlayer)).HasMax()
                .Method(nameof(KickTracker.CountVotes)).HasMax()
                .Iterator(nameof(KickTracker.VotesFromNetworkNumber)).HasMax();

            In(nameof(LobbyManager))
                .Method(nameof(LobbyManager.OnLobbyClientAddPlayerFailed)).HasOnePastMax();

            In(nameof(LobbyPointCounter))
                .Constructor.HasMax(total: 3)
                .Method(nameof(LobbyPointCounter.handleEvent)).HasMax();

            In(nameof(LobbySkillTracker))
                .Constructor.HasMax()
                .Method(nameof(LobbySkillTracker.UpdateLobbyInfo)).HasMax(total: 2, occurrences: 2)
                .Method(nameof(LobbySkillTracker.RecalculateScores)).HasMax(total: 2, occurrences: 1);

            In(nameof(LevelSelectController))
                .Method(nameof(LevelSelectController.SetupLobbyAfterWait)).HasLastIndex(total: 3, occurrences: new[] { 1, 2 });

            In(nameof(HotSeat))
                .Method(nameof(HotSeat.Start)).HasMax()
                .Method(nameof(HotSeat.SitPlayer)).HasMax(total: 2)
                .Method(nameof(HotSeat.UnsitPlayer)).HasMax()
                .Method(nameof(HotSeat.PlayerSitting)).HasMax()
                .Method(nameof(HotSeat.PlayersWithController)).HasMax()
                .Method(nameof(HotSeat.GetLastPlayerWithController)).HasLastIndex();

            In(nameof(MainMenuControl))
                .Method(nameof(MainMenuControl.Start)).HasMax();

            In(nameof(StatTracker))
                .Constructor.HasMax(total: 2)
                .Method(nameof(StatTracker.OnLocalPlayerAdded)).HasMax()
                .Method(nameof(StatTracker.GetSaveFileDataForLocalPlayer)).HasMax()
                .Method(nameof(StatTracker.SaveGameForAnimal)).HasMax();
        }
    }
}
