using System.Collections.Generic;
using System.Linq;

namespace MorePlayers.Harness.Stages
{
    /// <summary>The treehouse as the game has it now.</summary>
    internal sealed class Treehouse
    {
        public LevelSelectController Controller => LobbyManager.instance == null ? null : LobbyManager.instance.CurrentLevelSelectController;

        public bool IsReady => Controller != null && Controller.HostIsLoaded;

        public IReadOnlyList<LobbyPlayer> Players =>
            LobbyManager.instance.lobbySlots.Where(p => p != null).Cast<LobbyPlayer>().OrderBy(p => p.networkNumber).ToList();
    }
}
