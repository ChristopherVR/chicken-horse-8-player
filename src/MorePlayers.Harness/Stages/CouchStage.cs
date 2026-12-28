using System.Collections;
using System.Linq;
using UnityEngine;

namespace MorePlayers.Harness.Stages
{
    /// <summary>
    /// The couch for players who share a controller. Seats players directly: getting them there
    /// with one gamepad would take a minute and test nothing else.
    /// </summary>
    internal sealed class CouchStage : IStage
    {
        private const float MessageSeconds = 2;
        private const float FadeSeconds = 1;

        private readonly StageKit kit;
        private readonly Treehouse treehouse = new Treehouse();

        public CouchStage(StageKit kit) => this.kit = kit;

        public string Name => "couch";

        public IEnumerator Run()
        {
            var players = treehouse.Players.Select(p => p.LocalPlayer).ToList();
            var active = players.Last();
            var waiting = players.Where(p => p != active).ToArray();

            var couch = treehouse.Controller.HotSeatCouch;
            foreach (var player in waiting)
            {
                couch.SitPlayer(player);
            }

            var seated = waiting.Where(p => p.PlayerCharacter.Sitting).Select(p => (Vector2)p.PlayerCharacter.transform.position).Distinct().Count();
            kit.Report.Expect(seated == waiting.Length, "everyone but the active player has their own seat", $"{seated} of {waiting.Length}");
            foreach (var player in waiting)
            {
                couch.UnsitPlayer(player);
            }

            var message = treehouse.Controller.HotseatPlayerMessage;
            message.ShowMessage(active, waiting, MessageSeconds, false);
            yield return kit.Wait.Seconds(FadeSeconds);
            var portraits = message.imgs.Where(image => image != null && image.enabled).Select(image => image.sprite)
                .Intersect(players.Select(p => CharacterSpriteManager.GetInstance().GetCharaterPortrait(p.PlayerCharacter.CharacterSprite)))
                .Count();
            kit.Report.ExpectAll(portraits, "the message shows everyone who shares the controller");
            kit.Evidence.Screenshot("couch-message");
            yield return kit.Wait.Seconds(MessageSeconds + FadeSeconds);
            message.Hide();
        }
    }
}
