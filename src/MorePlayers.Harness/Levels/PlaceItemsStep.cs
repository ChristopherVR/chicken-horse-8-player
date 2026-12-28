using System.Collections;
using System.Linq;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Running;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>Everyone puts their item somewhere in the level, all at the same time.</summary>
    internal sealed class PlaceItemsStep : ILevelStep
    {
        private const float CloseSeconds = 20;
        private const float SettleSeconds = 0.5f;
        private const float MoveSeconds = 0.1f;
        private const float ReactSeconds = 1;
        private const float ReachAroundBlock = 6;
        private const int MostTries = 250;

        /// <summary>Some items need a surface on one side, so turn them now and then.</summary>
        private const int TriesPerTurn = 5;

        private readonly StageKit kit;

        public PlaceItemsStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            yield return kit.Wait.Until("the party box to close", CloseSeconds, () => !match.Control.PartyBoxStillActive && match.Control.placeStarted);
            yield return kit.Wait.Seconds(SettleSeconds);
            kit.Evidence.Screenshot($"{level}-2-placing");
            yield return Routine.Together(match.Players.Select(player => Place(match, player)));
        }

        private IEnumerator Place(Match match, GamePlayer player)
        {
            var pad = kit.Pads.Of(player.LocalPlayer);
            var bounds = match.Control.LevelLayout.GetCursorBounds();
            var random = new System.Random(player.networkNumber);
            var tries = 0;
            while (match.ItemOf(player) != null && match.IsChoosing && tries < MostTries)
            {
                if (++tries % TriesPerTurn == 0)
                {
                    yield return kit.Press(pad, VirtualPad.Rotate);
                }

                player.CursorInstance.transform.position = RandomPointIn(tries % 2 == 0 ? AroundSomeBlock(random) ?? bounds : bounds, random);
                yield return kit.Wait.Seconds(MoveSeconds);
                if (match.ItemOf(player) != null && match.ItemOf(player).CanPlace())
                {
                    yield return kit.Press(pad, VirtualPad.Accept);
                    yield return kit.Wait.AtMost(ReactSeconds, () => match.ItemOf(player) == null);
                }
            }

            kit.Report.Expect(match.ItemOf(player) == null, $"player {player.networkNumber} places the item", $"{tries} tries");
        }

        /// <summary>Honey and barbed wire have to stick to something, and some levels are nearly empty.</summary>
        private static Bounds? AroundSomeBlock(System.Random random)
        {
            var blocks = Object.FindObjectsOfType<Placeable>().Where(block => block.Placed).ToList();
            return blocks.Count == 0 ? (Bounds?)null : new Bounds(blocks[random.Next(blocks.Count)].transform.position, Vector3.one * ReachAroundBlock);
        }

        private static Vector3 RandomPointIn(Bounds bounds, System.Random random) => new Vector3(
            Mathf.Lerp(bounds.min.x, bounds.max.x, (float)random.NextDouble()),
            Mathf.Lerp(bounds.min.y, bounds.max.y, (float)random.NextDouble()));
    }
}
