using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>Lobby size, "full" checks and the lobby browser.</summary>
    public sealed class OnlineRules : RuleSet
    {
        public OnlineRules()
        {
            In(nameof(Matchmaker))
                .Method(nameof(Matchmaker.CleanUpPlayers)).HasOnePastMax();

            In(nameof(SteamMatchmaker))
                .Method(nameof(SteamMatchmaker.createSocialLobby)).HasMax()
                .Method(nameof(SteamMatchmaker.OnSteamLobbyJoinRequested)).HasOnePastMax();

            In(nameof(UnityMatchmaker))
                .Method(nameof(UnityMatchmaker.CheckHostConnectivity)).HasMax()
                .Method(nameof(UnityMatchmaker.onLobbyJoined)).HasMax(total: 2, occurrences: 2);

            In(nameof(DiscordListener))
                .Method(nameof(DiscordListener.DiscordListener_OnActivityJoin)).HasOnePastMax()
                .Method(nameof(DiscordListener.setPartyOnline)).HasMax();

            In(nameof(SteamLobbySearchList))
                .Iterator(nameof(SteamLobbySearchList.checkForListUpdates)).HasMax(total: 2, occurrences: 1);

            In(nameof(PickableNetworkButton))
                .Method(nameof(PickableNetworkButton.OnAccept)).HasMax()
                .Method(nameof(PickableNetworkButton.Update)).HasMax(total: 2, occurrences: 1)
                .Method(nameof(PickableNetworkButton.SetSearchResultInfo)).Has(limit => $"/{limit.Max}");
        }
    }
}
