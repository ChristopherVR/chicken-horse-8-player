using System;
using System.Collections;
using System.Linq;
using I2.Loc;
using MorePlayers.Core;
using MorePlayers.Features;
using MorePlayers.Harness.Running;
using MorePlayers.Hooks;

namespace MorePlayers.Harness
{
    /// <summary>Keeps test runs away from the Steam account, the developer's services and each other.</summary>
    internal sealed class SandboxIsolation : IFeature
    {
        private readonly RunOptions options;

        public SandboxIsolation(RunOptions options) => this.options = options;

        public void Install(IGameHooks hooks)
        {
            hooks.Around(
                GameMethod.Named(nameof(SteamAchievementChecker), nameof(SteamAchievementChecker.SetAchievement)),
                new Action<Action<SteamAchievementChecker, SaveFileData, string>, SteamAchievementChecker, SaveFileData, string>((original, checker, save, achievement) => { }));
            hooks.Around(
                GameMethod.Getter(nameof(AnalyticsWrapper), nameof(AnalyticsWrapper.EnabledOnPlatform)),
                new Func<Func<bool>, bool>(original => false));

            // Locks the mouse to the window, which gets in the way of whoever is using the computer.
            hooks.Around(
                GameMethod.Named(nameof(GameState), nameof(GameState.OnApplicationFocus)),
                new Action<Action<GameState, bool>, GameState, bool>((original, state, focus) => { }));

            // Downloads newer translations. The game may have asked for them before the harness was loaded.
            hooks.Around(
                GameMethod.Named(typeof(LanguageSourceData).FullName, nameof(LanguageSourceData.Import_Google_Coroutine)),
                new Func<Func<LanguageSourceData, bool, IEnumerator>, LanguageSourceData, bool, IEnumerator>((original, source, justCheck) => Enumerable.Empty<object>().GetEnumerator()));

            // Games side by side share a save folder, so only the first one writes to it.
            hooks.Around(
                GameMethod.Named(nameof(StatTracker), nameof(StatTracker.SaveGameForUser)),
                new Action<Action<StatTracker, int, SaveFileData>, StatTracker, int, SaveFileData>((original, tracker, player, save) =>
                {
                    if (options.IsFirstInstance)
                    {
                        original(tracker, player, save);
                    }
                }));
        }
    }
}
