using System.Collections;
using InControl;
using MorePlayers.Core;
using MorePlayers.Harness.Input;
using UnityEngine;

namespace MorePlayers.Harness.Stages
{
    /// <summary>From the start of the game to a local game in the treehouse.</summary>
    internal sealed class MainMenuStage : IStage
    {
        /// <summary>The game's own name for the statistic.</summary>
        private const string UnlockedCharacters = "CharactersUnlocked";
        private const float LoadSeconds = 60;
        private const float SettleSeconds = 1;
        private const float BetweenPressesSeconds = 0.3f;
        private const int MostPresses = 80;

        private readonly StageKit kit;
        private readonly PlayerLimit limit;

        public MainMenuStage(StageKit kit, PlayerLimit limit)
        {
            this.kit = kit;
            this.limit = limit;
        }

        public string Name => "menu";

        private static MainMenuControl Menu => Object.FindObjectOfType<MainMenuControl>();

        public IEnumerator Run()
        {
            kit.Report.Expect(limit.Max >= kit.Options.Players, "the mod allows enough players", limit.ToString());
            yield return kit.Wait.Until("the main menu", LoadSeconds, () => InputManager.IsSetup && Menu != null && GameState.GetInstance().started);
            yield return kit.Wait.Seconds(SettleSeconds);

            kit.Pads.PlugIn(kit.Options.Players);
            kit.Report.ExpectAll(kit.Pads.Recognised, "every gamepad is recognised");

            yield return PressUntilStarted();
            PrepareSave();
            GameSettings.GetInstance().NetworkPort += kit.Options.Instance;
            yield return kit.Wait.Seconds(SettleSeconds);
            Object.FindObjectOfType<TabletMainMenuHome>().OnClickStartGame(null);
        }

        private IEnumerator PressUntilStarted()
        {
            var menu = Menu;
            for (var presses = 0; !menu.Started && presses < MostPresses; presses++)
            {
                yield return kit.Press(kit.Pads[0], VirtualPad.Accept);
                yield return kit.Wait.Seconds(BetweenPressesSeconds);
            }

            yield return kit.Wait.Until("the menu to react to a button", SettleSeconds, () => menu.Started);
        }

        private static void PrepareSave()
        {
            var save = StatTracker.Instance.GetSaveFileDataForMainUser();
            save.MusicVolume = 0;
            save.SoundVolume = 0;
            var unlocked = save.GetStat<StatBoolArray>(UnlockedCharacters);
            for (var i = 0; i < unlocked.values.Length; i++)
            {
                unlocked.Set(i, true);
            }
        }
    }
}
