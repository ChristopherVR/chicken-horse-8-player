using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>Everyone takes an item from the party box.</summary>
    internal sealed class PickItemsStep : ILevelStep
    {
        private const float OpenSeconds = 30;
        private const float SettleSeconds = 0.5f;

        /// <summary>Until the game has noticed that a cursor moved, it still has the item from before.</summary>
        private const float MoveSeconds = 0.1f;
        private const float ReactSeconds = 5;
        private const float PickSeconds = 1.5f;
        private const int MostRounds = 3;

        /// <summary>Closer than this, one item hides another.</summary>
        private const float LeastDistance = 1.2f;

        private readonly StageKit kit;

        public PickItemsStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            yield return kit.Wait.Until("the party box", OpenSeconds, () => match.BoxIsOpen);
            yield return kit.Wait.AtMost(ReactSeconds, () => match.BoxCursors.Count == kit.Options.Players);
            yield return WaitForFlaps(match);
            yield return kit.Wait.Seconds(SettleSeconds);
            kit.Evidence.Screenshot($"{level}-1-party-box");
            CheckBox(match);
            foreach (var player in match.Players)
            {
                yield return Pick(match, player);
            }
        }

        /// <summary>The cursors are there before the box is open, but only then react to buttons.</summary>
        private IEnumerator WaitForFlaps(Match match)
        {
            var start = Time.unscaledTime;
            yield return kit.Wait.AtMost(OpenSeconds, () => match.BoxCursors.All(c => c.Enabled));
            Debug.Log($"The cursors reacted after {Time.unscaledTime - start:F1}s");
            kit.Report.ExpectAll(match.BoxCursors.Count(c => c.Enabled), "every cursor reacts once the box is open");
        }

        private void CheckBox(Match match)
        {
            var items = match.Box.pieces.Select(p => (Vector2)p.transform.localPosition).ToList();
            var closest = items.SelectMany((a, i) => items.Skip(i + 1).Select(b => Vector2.Distance(a, b))).Min();
            kit.Report.ExpectAll(match.BoxCursors.Select(c => c.networkNumber).Distinct().Count(), "every player has a cursor in the party box");
            kit.Report.Expect(items.Count > kit.Options.Players, "there is an item for everyone and one to spare", $"{items.Count} items");
            kit.Report.Expect(closest > LeastDistance, "items lie apart", $"closest two: {closest:F2}");
        }

        /// <summary>
        /// Goes past the items until one is taken. Missing an item is fine, but a press on an item
        /// that the cursor is on has to work.
        /// </summary>
        private IEnumerator Pick(Match match, GamePlayer player)
        {
            var cursor = match.BoxCursors.FirstOrDefault(c => c.networkNumber == player.networkNumber);
            var missed = 0;
            var ignored = 0;
            for (var round = 0; round < MostRounds && cursor != null && match.ItemOf(player) == null; round++)
            {
                foreach (var target in match.Box.pieces.SelectMany(TargetOf).ToList())
                {
                    cursor.transform.position = target.ClosestPoint(target.bounds.center);
                    yield return kit.Wait.Seconds(MoveSeconds);
                    yield return kit.Wait.AtMost(SettleSeconds, () => IsSettledOn(cursor, target));
                    if (!IsSettledOn(cursor, target))
                    {
                        missed++;
                        continue;
                    }

                    yield return kit.Press(kit.Pads.Of(player.LocalPlayer), VirtualPad.Accept);
                    yield return kit.Wait.AtMost(PickSeconds, () => match.ItemOf(player) != null);
                    if (match.ItemOf(player) != null)
                    {
                        break;
                    }

                    ignored++;
                }
            }

            var picked = match.ItemOf(player);
            kit.Report.Expect(
                picked != null && ignored == 0,
                $"player {player.networkNumber} picks an item",
                $"{(picked == null ? "none" : picked.Name)}, missed {missed}, ignored {ignored}");
        }

        /// <summary>Where to click for an item, unless someone has taken it.</summary>
        private static IEnumerable<Collider2D> TargetOf(PickableBlock item) =>
            item == null ? Enumerable.Empty<Collider2D>() : item.PickColliders.Where(collider => collider.enabled).Take(1);

        /// <summary>
        /// The game ignores a press in the moment that a cursor goes from one item to another, so
        /// both the last and the current check have to give this item.
        /// </summary>
        private static bool IsSettledOn(PartyPickCursor cursor, Collider2D target)
        {
            var item = target.GetComponentInParent<PickableBlock>();
            return ReferenceEquals(cursor.hoveredPick, item) && ReferenceEquals(cursor.lastHoveredPick, item);
        }
    }
}
