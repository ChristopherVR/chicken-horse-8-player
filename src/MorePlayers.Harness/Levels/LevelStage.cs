using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>Plays one level in party mode, from the treehouse and back.</summary>
    internal sealed class LevelStage : IStage
    {
        private const float LoadSeconds = 90;
        private const float SettleSeconds = 1.5f;

        private readonly StageKit kit;
        private readonly GameState.LevelName level;
        private readonly IReadOnlyList<ILevelStep> steps;
        private readonly Treehouse treehouse = new Treehouse();
        private readonly Match match = new Match();

        public LevelStage(StageKit kit, GameState.LevelName level, IReadOnlyList<ILevelStep> steps)
        {
            this.kit = kit;
            this.level = level;
            this.steps = steps;
        }

        public string Name => level.ToString();

        public IEnumerator Run()
        {
            var settings = GameSettings.GetInstance();
            settings.GameMode = GameState.GameMode.PARTY;
            settings.PlaceTime = settings.MaxPlaceTime;
            treehouse.Controller.LaunchLevel(FindPortal());

            yield return kit.Wait.Until("the match", LoadSeconds, () => match.IsChoosing);
            kit.Report.ExpectAll(match.Players.Count, "every player enters the level");
            foreach (var step in steps)
            {
                yield return step.Run(match, Name);
            }

            match.Control.fadeToLobby();
            yield return kit.Wait.Until("the treehouse", LoadSeconds, () => treehouse.IsReady);
            yield return kit.Wait.Seconds(SettleSeconds);
            kit.Report.ExpectAll(treehouse.Players.Count(p => p.PickedAnimal != Character.Animals.NONE), "every player is back in the treehouse");
        }

        /// <summary>Levels that are still locked have no portal. Any portal can lead there.</summary>
        private LevelPortal FindPortal()
        {
            var portals = Object.FindObjectsOfType<LevelPortal>().Where(p => !(p is CustomLevelPortal)).ToList();
            var portal = portals.FirstOrDefault(p => p.TargetLevel == level) ?? portals[0];
            portal.TargetLevel = level;
            return portal;
        }
    }
}
