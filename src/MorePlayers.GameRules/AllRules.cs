using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MorePlayers.Core.Rules;

namespace MorePlayers.GameRules
{
    /// <summary>Every hardcoded limit the mod knows about.</summary>
    public sealed class AllRules : IEnumerable<ConstantRule>
    {
        private readonly RuleSet[] sets = { new ControllerRules(), new LobbyRules(), new OnlineRules(), new ItemRules(), new LevelRules() };

        public IEnumerator<ConstantRule> GetEnumerator() => sets.SelectMany(set => set).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
