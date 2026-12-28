using System;
using MorePlayers.Core;
using MorePlayers.Hooks;
using MorePlayers.Layout;

namespace MorePlayers.Features
{
    /// <summary>Makes room in the network lobby.</summary>
    public sealed class LobbyFeature : IFeature
    {
        private readonly PlayerLimit limit;
        private readonly SlotExtender slots;

        public LobbyFeature(PlayerLimit limit, SlotExtender slots)
        {
            this.limit = limit;
            this.slots = slots;
        }

        public void Install(IGameHooks hooks)
        {
            hooks.Before<LobbyManager>(nameof(LobbyManager.Awake), MakeRoom);

            // The game clears players 1 to 4 one by one.
            hooks.After<LobbyPointCounter>(nameof(LobbyPointCounter.Reset), counter => Array.Clear(counter.playerPlayedGame, 0, counter.playerPlayedGame.Length));
        }

        private void MakeRoom(LobbyManager lobby)
        {
            lobby.maxPlayers = limit.Max;
            lobby.maxPlayersPerConnection = limit.Max;
            lobby.maxConnections = Math.Max(lobby.maxConnections, limit.Max);
            lobby.lobbySlots = slots.Extend(lobby.lobbySlots);
        }
    }
}
