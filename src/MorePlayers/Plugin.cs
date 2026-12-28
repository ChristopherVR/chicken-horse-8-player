using System;
using BepInEx;
using BepInEx.Configuration;
using MorePlayers.Core;
using MorePlayers.Core.Rules;
using MorePlayers.Features;
using MorePlayers.GameRules;
using MorePlayers.Hooks;
using MorePlayers.Layout;

namespace MorePlayers
{
    /// <summary>Where BepInEx starts the mod. Reads the setting and puts the parts together.</summary>
    [BepInPlugin(PluginInfo.Id, PluginInfo.Name, PluginInfo.Version)]
    [BepInProcess(PluginInfo.GameProcess)]
    public sealed class Plugin : BaseUnityPlugin
    {
        /// <summary>The limit in force: the game's own when the mod is off or could not start.</summary>
        public PlayerLimit Limit { get; private set; } = PlayerLimit.OfTheGame;

        private void Awake()
        {
            var wanted = new PlayerLimit(ReadMaxPlayers());
            if (!wanted.IsRaised)
            {
                Logger.LogInfo($"The limit is set to {wanted}, so the game is left as it is.");
                return;
            }

            var hooks = new MonoModGameHooks(new GameCode(typeof(LobbyManager).Assembly));
            try
            {
                foreach (var feature in CreateFeatures(wanted))
                {
                    feature.Install(hooks);
                }

                Limit = wanted;
                Logger.LogInfo($"Raised the limit to {wanted}.");
            }
            catch (Exception e)
            {
                // Half a mod would crash in the middle of a match. Four players still work.
                hooks.Dispose();
                Logger.LogError($"This version of the game is not supported, so the limit stays at {Limit}. {e}");
            }
        }

        private int ReadMaxPlayers() => Config.Bind(
            PluginInfo.SettingsSection,
            PluginInfo.MaxPlayersSetting,
            PlayerLimit.Highest,
            new ConfigDescription(
                $"Most players in one game. {PlayerLimit.Vanilla} leaves the game untouched. Everyone in an online game needs the mod with the same value. Restart the game to apply.",
                new AcceptableValueRange<int>(PlayerLimit.Vanilla, PlayerLimit.Highest))).Value;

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
