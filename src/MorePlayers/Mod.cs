using System;
using MorePlayers.Core;
using MorePlayers.Core.Rules;
using MorePlayers.Core.Settings;
using MorePlayers.Features;
using MorePlayers.GameRules;
using MorePlayers.Hooks;
using MorePlayers.Layout;

namespace MorePlayers
{
    /// <summary>The mod, however it was started. Puts the parts together.</summary>
    public sealed class Mod
    {
        private readonly IModLog log;

        public Mod(IModLog log) => this.log = log;

        public void Start(IModSettings settings)
        {
            var limit = new PlayerLimit(settings.MaxPlayers);
            if (!limit.IsRaised)
            {
                log.Info($"The limit is set to {limit}, so the game is left as it is.");
                return;
            }

            var hooks = new MonoModGameHooks(new GameCode(typeof(LobbyManager).Assembly));
            try
            {
                foreach (var feature in CreateFeatures(limit))
                {
                    feature.Install(hooks);
                }

                log.Info($"Raised the limit to {limit}.");
            }
            catch (Exception e)
            {
                // Half a mod would crash in the middle of a match. Four players still work.
                hooks.Dispose();
                log.Error($"This version of the game is not supported, so the limit stays at {PlayerLimit.OfTheGame}. {e}");
            }
        }

        /// <summary>The features that are most likely to reject an unknown game version come first.</summary>
        private static IFeature[] CreateFeatures(PlayerLimit limit)
        {
            var slots = new SlotExtender(limit);
            return new IFeature[]
            {
                new HardcodedLimitsFeature(new AllRules(), new ConstantRewriter(limit)),
                new ScoreButtonFeature(limit),
                new SettingsFeature(limit),
                new MatchmakingFeature(limit),
                new LobbyFeature(limit, slots),
                new TreehouseFeature(limit, slots),
                new CouchFeature(slots),
                new SharedControllerMessageFeature(slots),
                new HandicapFeature(slots),
                new InventoryBookFeature(slots),
                new ReconnectPromptsFeature(slots),
                new PartyBoxFeature(),
                new ScoreboardFeature(slots),
                new ChallengeFeature(slots),
                new LargeCharactersFeature(),
            };
        }
    }
}
