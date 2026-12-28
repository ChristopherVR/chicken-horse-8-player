using System.Linq;
using MorePlayers.Core.Layout;
using MorePlayers.Hooks;

namespace MorePlayers.Features
{
    /// <summary>Keeps the items in the party box apart when there are many of them.</summary>
    public sealed class PartyBoxFeature : IFeature
    {
        private PartyBoxCrowding crowding = new PartyBoxCrowding(0);
        private float? itemScale;

        public void Install(IGameHooks hooks)
        {
            hooks.Before<PartyBox>(nameof(PartyBox.Awake), Arrange);
            hooks.After<PartyBox>(nameof(PartyBox.openFlaps), ShrinkCursors);
        }

        /// <summary>Runs on every machine, because each one scales the items for itself.</summary>
        private void Arrange(PartyBox box)
        {
            crowding = new PartyBoxCrowding(LobbyManager.instance.lobbySlots.Count(player => player != null));
            box.PlacementRadius *= crowding.Spread;
            box.CursorRadius *= crowding.Spread;

            // The settings outlive the box, so always start from the game's own value.
            var settings = GameSettings.GetInstance();
            itemScale = itemScale ?? settings.partyBoxItemScale;
            settings.partyBoxItemScale = itemScale.Value * crowding.Scale;
        }

        private void ShrinkCursors(PartyBox box)
        {
            foreach (var cursor in box.cursors.Where(cursor => cursor != null))
            {
                cursor.transform.localScale *= crowding.Scale;
            }
        }
    }
}
