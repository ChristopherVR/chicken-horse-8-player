using System.Collections.Generic;
using System.Linq;
using Mono.Cecil.Cil;
using MorePlayers.Core;
using MorePlayers.Core.Rules;
using Xunit;

namespace MorePlayers.Tests;

public class ConstantRewriterTests
{
    [Fact]
    public void Changes_only_the_listed_occurrences() =>
        Assert.Equal([8, 7, 4, 8], Rewrite(8, [4, 7, 4, 4], Rule(l => l.Max, 3, 1, 3)));

    [Fact]
    public void Does_not_mistake_one_rules_result_for_another_rules_constant() =>
        Assert.Equal([5, 6], Rewrite(5, [4, 5], Rule(l => l.Max, 1), Rule(l => l.OnePastMax, 1)));

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void Refuses_a_method_that_changed_and_leaves_it_alone(int expected)
    {
        var code = Code(4, 4, 4);
        Assert.Throws<GameChangedException>(() => new ConstantRewriter(new PlayerLimit(8)).Rewrite(code, [Rule(l => l.Max, 3), Rule(l => l.Max, expected)]));
        Assert.Equal([4, 4, 4], Constants(code));
    }

    private static ConstantRule Rule(System.Func<PlayerLimit, object> value, int total, params int[] occurrences) =>
        new(GameMethod.Constructor(nameof(ConstantRewriterTests)), value, total, occurrences);

    private static IEnumerable<object> Rewrite(int max, int[] constants, params ConstantRule[] rules)
    {
        var code = Code(constants);
        new ConstantRewriter(new PlayerLimit(max)).Rewrite(code, rules);
        return Constants(code);
    }

    private static List<Instruction> Code(params int[] constants) => constants.Select(c => Instruction.Create(OpCodes.Ldc_I4, c)).ToList();

    private static IEnumerable<object> Constants(IEnumerable<Instruction> code) => code.Select(ConstantRewriter.ConstantLoadedBy);
}
