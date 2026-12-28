using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>The handicap board in the treehouse, with one bar per player.</summary>
    public sealed class HandicapFeature : IFeature
    {
        private readonly SlotExtender slots;

        public HandicapFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks) =>
            hooks.Before<handicap>(nameof(handicap.Start), board => board.HandicapLineSlots = slots.ExtendInPlace(board.HandicapLineSlots, Vector3.up));
    }
}
