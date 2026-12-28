using System.Collections;
using System.Linq;
using MorePlayers.Harness.Input;
using UnityEngine;

namespace MorePlayers.Harness.Stages
{
    /// <summary>Everyone joins and picks a character.</summary>
    internal sealed class TreehouseStage : IStage
    {
        private const float LoadSeconds = 90;
        private const float SettleSeconds = 1;
        private const float ReactSeconds = 5;

        private readonly StageKit kit;
        private readonly Treehouse treehouse = new Treehouse();

        public TreehouseStage(StageKit kit) => this.kit = kit;

        public string Name => "treehouse";

        public IEnumerator Run()
        {
            yield return kit.Wait.Until(Name, LoadSeconds, () => treehouse.IsReady);
            yield return kit.Wait.Seconds(SettleSeconds);
            yield return JoinEveryone();
            foreach (var player in treehouse.Players)
            {
                yield return PickCharacter(player);
            }

            kit.Report.ExpectAll(treehouse.Players.Select(p => p.PickedAnimal).Distinct().Count(), "every player has their own character");
            yield return kit.Wait.Seconds(SettleSeconds);
            kit.Evidence.Screenshot("treehouse-characters");
        }

        private IEnumerator JoinEveryone()
        {
            for (var count = 2; count <= kit.Options.Players; count++)
            {
                yield return kit.Press(kit.Pads[count - 1], VirtualPad.Accept);
                yield return kit.Wait.AtMost(ReactSeconds, () => treehouse.Players.Count == count && treehouse.Players.All(HasCursor));
            }

            kit.Report.ExpectAll(treehouse.Players.Count(HasCursor), "every player joins and has a cursor");
            kit.Report.ExpectAll(treehouse.Players.Select(p => p.networkNumber).Distinct().Count(), "every player has their own number");
            kit.Report.ExpectAll(treehouse.Players.Select(p => p.PlayerColor).Distinct().Count(), "every player has their own colour");

            var labels = treehouse.Controller.PlayerJoinIndicators.Take(kit.Options.Players);
            kit.Report.ExpectAll(labels.Count(label => label.isActiveAndEnabled && label.isServer), "every player has a label that is known to the network");
            kit.Evidence.Screenshot("treehouse-cursors");
        }

        private IEnumerator PickCharacter(LobbyPlayer player)
        {
            var cursor = (LobbyCursor)player.CursorInstance;
            foreach (var character in treehouse.Controller.StartingPoints.Select(p => p.GetComponentInChildren<Character>()).Where(c => c != null && !c.Picked))
            {
                cursor.transform.position = character.GetComponentInChildren<Collider2D>().bounds.center;
                yield return kit.Wait.AtMost(SettleSeconds, () => cursor.over == character);
                if (cursor.over == character)
                {
                    yield return kit.Press(kit.Pads.Of(player.LocalPlayer), VirtualPad.Accept);
                    yield return kit.Wait.AtMost(ReactSeconds, () => HasCharacter(player));
                    break;
                }
            }

            kit.Report.Expect(HasCharacter(player), $"player {player.networkNumber} picks a character", player.PickedAnimal.ToString());
        }

        private static bool HasCursor(LobbyPlayer player) => player.CursorInstance != null && player.CursorInstance.Enabled;

        private static bool HasCharacter(LobbyPlayer player) => player.PlayerStatus == LobbyPlayer.Status.CHARACTER;
    }
}
