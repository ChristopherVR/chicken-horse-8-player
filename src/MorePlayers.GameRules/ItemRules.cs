using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>Picking and placing items.</summary>
    public sealed class ItemRules : RuleSet
    {
        public ItemRules()
        {
            In(nameof(PartyBox))
                .Method(nameof(PartyBox.SetPlayerCount)).HasMax()
                .Method(nameof(PartyBox.AddPlayer)).HasMax(total: 2, occurrences: 1);

            In(nameof(InventoryBook))
                .Method(nameof(InventoryBook.HasCursor)).HasMax()
                .Method(nameof(InventoryBook.GetCursor)).HasMax()
                .Method(nameof(InventoryBook.AddPlayer)).HasMax();

            In(nameof(VersusControl))
                .Constructor.HasMax(total: 2)
                .Getter(nameof(VersusControl.playersLeftToPlace)).HasMax();
        }
    }
}
