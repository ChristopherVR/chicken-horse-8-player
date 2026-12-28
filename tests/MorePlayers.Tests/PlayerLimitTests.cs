using System;
using MorePlayers.Core;
using Xunit;

namespace MorePlayers.Tests;

public class PlayerLimitTests
{
    [Theory]
    [InlineData(4, 0b1111, false)]
    [InlineData(6, 0b111111, true)]
    [InlineData(8, 0b11111111, true)]
    public void Derives_its_values(int max, int mask, bool raised)
    {
        var limit = new PlayerLimit(max);
        Assert.Equal((max - 1, mask, raised), (limit.LastIndex, limit.Mask, limit.IsRaised));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(9)]
    public void Rejects_what_the_game_cannot_hold(int max) => Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerLimit(max));

    [Theory]
    [InlineData(0b00001111, 0)]
    [InlineData(0b00010000, 5)]
    [InlineData(0b11000001, 7)]
    [InlineData(0b100000000, 0)]
    public void Finds_the_first_extra_player_in_a_controller_mask(int mask, int player) => Assert.Equal(player, new PlayerLimit(8).FirstExtraPlayerIn(mask));
}
