using System.Collections.Generic;
using System.Linq;
using MorePlayers.Core.Rules;
using MorePlayers.Hooks;

namespace MorePlayers.Features
{
    /// <summary>Raises the limits that are written into the game's code.</summary>
    public sealed class HardcodedLimitsFeature : IFeature
    {
        private readonly IEnumerable<ConstantRule> rules;
        private readonly ConstantRewriter rewriter;

        public HardcodedLimitsFeature(IEnumerable<ConstantRule> rules, ConstantRewriter rewriter)
        {
            this.rules = rules;
            this.rewriter = rewriter;
        }

        public void Install(IGameHooks hooks)
        {
            foreach (var method in rules.GroupBy(rule => rule.Method))
            {
                hooks.Rewrite(method.Key, code => rewriter.Rewrite(code.Instrs, method));
            }
        }
    }
}
