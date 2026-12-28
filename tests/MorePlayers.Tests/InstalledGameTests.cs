using System.Collections.Generic;
using System.Linq;
using Mono.Cecil.Cil;
using MorePlayers.Core;
using MorePlayers.Core.Rules;
using MorePlayers.GameRules;
using Xunit;

namespace MorePlayers.Tests;

/// <summary>Checks the rules against the real game. After a game update, this shows what moved.</summary>
[Trait(InstalledGame.Trait, InstalledGame.Needed)]
public class InstalledGameTests(InstalledGame game) : IClassFixture<InstalledGame>
{
    private readonly AllRules rules = new();

    public static TheoryData<string> RuleNames => new(new AllRules().Select(r => r.ToString()));

    [Theory]
    [MemberData(nameof(RuleNames))]
    public void Rule_fits(string name)
    {
        var rule = rules.Single(r => r.ToString() == name);
        Assert.Equal(rule.Total, game.Find(rule.Method).Body.Instructions.Count(i => rule.Constant.Equals(ConstantRewriter.ConstantLoadedBy(i))));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(8)]
    public void Whole_game_can_be_rewritten(int max)
    {
        var copy = new InstalledGame();
        var rewriter = new ConstantRewriter(new PlayerLimit(max));
        foreach (var method in rules.GroupBy(rule => copy.Find(rule.Method)))
        {
            rewriter.Rewrite(method.Key.Body.Instructions, method);
        }

        // The arrays that hold per-player state are the ones that would throw for player 5.
        var kickTracker = copy.Find(GameMethod.Constructor(nameof(KickTracker)));
        Assert.All(ArraySizes(kickTracker.Body.Instructions), size => Assert.Equal(max, size));
    }

    [Fact]
    public void No_other_limit_of_four_is_left()
    {
        var ruled = rules.Select(rule => game.Find(rule.Method)).ToHashSet();
        var found = game.AllMethods
            .Where(m => !ruled.Contains(m) && m.Body.Instructions.Any(IsArrayOrComparisonOfFour))
            .Select(m => $"{m.DeclaringType.Name}.{m.Name}")
            .Distinct().ToList();

        var known = new ReviewedMethods();
        Assert.True(!found.Except(known).Any(), "Not reviewed yet:\n" + string.Join("\n", found.Except(known).Order()));
        Assert.True(!known.Except(found).Any(), "No longer in the game:\n" + string.Join("\n", known.Except(found).Order()));
    }

    private static IEnumerable<object> ArraySizes(IEnumerable<Instruction> code) =>
        code.Where(i => i.OpCode == OpCodes.Newarr).Select(i => ConstantRewriter.ConstantLoadedBy(i.Previous));

    private static bool IsArrayOrComparisonOfFour(Instruction i) =>
        Equals(ConstantRewriter.ConstantLoadedBy(i), PlayerLimit.Vanilla)
        && (i.Next?.OpCode.Code is Code.Newarr or Code.Ceq or Code.Clt or Code.Cgt
            || (i.Next?.OpCode.FlowControl == FlowControl.Cond_Branch && i.Next.OpCode.StackBehaviourPop == StackBehaviour.Pop1_pop1));
}
