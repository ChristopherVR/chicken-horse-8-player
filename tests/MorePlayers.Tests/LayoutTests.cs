using System.Linq;
using MorePlayers.Core.Layout;
using Xunit;

namespace MorePlayers.Tests;

public class LayoutTests
{
    [Fact]
    public void Row_with_the_original_count_stays_where_it_was()
    {
        var row = new EvenRow(4, 4);
        Assert.Equal(1f, row.Scale);
        Assert.All(Enumerable.Range(0, 4), i => Assert.Equal(i / 3f, row.PositionOf(i), 4));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(8)]
    public void Fuller_row_takes_the_same_space(int count)
    {
        var row = new EvenRow(4, count);
        var halfEntry = row.Scale / 3f / 2f;
        Assert.Equal(-1f / 6f, row.PositionOf(0) - halfEntry, 4);
        Assert.Equal(7f / 6f, row.PositionOf(count - 1) + halfEntry, 4);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void Party_box_looks_the_same_with_four_players_or_fewer(int players)
    {
        var crowding = new PartyBoxCrowding(players);
        Assert.Equal((1f, 1f), (crowding.Scale, crowding.Spread));
    }

    [Fact]
    public void Party_box_items_shrink_and_spread_with_eight_players()
    {
        var crowding = new PartyBoxCrowding(8);
        Assert.InRange(crowding.Scale, 0.7f, 0.8f);
        Assert.InRange(crowding.Spread, 1.2f, 1.3f);
    }
}
