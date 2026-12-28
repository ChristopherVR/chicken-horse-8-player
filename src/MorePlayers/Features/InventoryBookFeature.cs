using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>The book with all items, used in free play and for the rules.</summary>
    public sealed class InventoryBookFeature : IFeature
    {
        private const float CursorDistance = 1.5f;

        private readonly SlotExtender slots;

        public InventoryBookFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks) =>
            hooks.Before<InventoryBook>(nameof(InventoryBook.Awake), book => book.cursorSpawnLocation = slots.ExtendInRows(book.cursorSpawnLocation, Vector3.right * CursorDistance));
    }
}
