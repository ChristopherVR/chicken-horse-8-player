using System;
using MorePlayers.Core;
using MorePlayers.Hooks;

namespace MorePlayers.Features
{
    /// <summary>
    /// Keeps players without the mod, or with another limit, out of our lobbies. Their game has no
    /// room for player 5 and would throw.
    /// </summary>
    public sealed class MatchmakingFeature : IFeature
    {
        private readonly string suffix;

        public MatchmakingFeature(PlayerLimit limit) => suffix = $"-mp{limit.Max}";

        public void Install(IGameHooks hooks) => hooks.Around(
            GameMethod.Getter(nameof(GameSettings), nameof(GameSettings.MatchmakingNumber)),
            new Func<Func<GameSettings, string>, GameSettings, string>((original, settings) => original(settings) + suffix));
    }
}
