using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>The couch in the treehouse, for players who share a controller.</summary>
    public sealed class CouchFeature : IFeature
    {
        private const float SeatRowHeight = 0.8f;

        private readonly SlotExtender slots;

        public CouchFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks) =>
            hooks.Before<HotSeat>(nameof(HotSeat.Start), couch => couch.SeatPositions = slots.ExtendInRows(couch.SeatPositions, Vector3.up * SeatRowHeight));
    }
}
