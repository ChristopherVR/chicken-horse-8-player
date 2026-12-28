using System;
using System.Collections;
using System.Collections.Generic;

namespace MorePlayers.Core.Rules
{
    /// <summary>The rules for one area of the game.</summary>
    public abstract class RuleSet : IEnumerable<ConstantRule>
    {
        private readonly List<ConstantRule> rules = new List<ConstantRule>();

        public IEnumerator<ConstantRule> GetEnumerator() => rules.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Starts the rules for a class of the game.</summary>
        protected ClassRules In(string type) => new ClassRules(type, rules.Add);

        protected sealed class ClassRules
        {
            private readonly string type;
            private readonly Action<ConstantRule> add;

            public ClassRules(string type, Action<ConstantRule> add)
            {
                this.type = type;
                this.add = add;
            }

            public MethodRules Constructor => new MethodRules(this, GameMethod.Constructor(type));

            public MethodRules Method(string name) => new MethodRules(this, GameMethod.Named(type, name));

            public MethodRules Getter(string property) => new MethodRules(this, GameMethod.Getter(type, property));

            public MethodRules Iterator(string name) => new MethodRules(this, GameMethod.Iterator(type, name));

            internal void Add(ConstantRule rule) => add(rule);
        }

        /// <summary>Says what a constant in a method means. Each call returns the class, for its next method.</summary>
        protected sealed class MethodRules
        {
            private readonly ClassRules owner;
            private readonly GameMethod method;

            internal MethodRules(ClassRules owner, GameMethod method)
            {
                this.owner = owner;
                this.method = method;
            }

            /// <summary>The number of players.</summary>
            public ClassRules HasMax(int total = 1, params int[] occurrences) => Has(limit => limit.Max, total, occurrences);

            /// <summary>The index of the last player.</summary>
            public ClassRules HasLastIndex(int total = 1, params int[] occurrences) => Has(limit => limit.LastIndex, total, occurrences);

            /// <summary>One player too many.</summary>
            public ClassRules HasOnePastMax(int total = 1, params int[] occurrences) => Has(limit => limit.OnePastMax, total, occurrences);

            public ClassRules Has(Func<PlayerLimit, object> value, int total = 1, params int[] occurrences)
            {
                owner.Add(new ConstantRule(method, value, total, occurrences));
                return owner;
            }
        }
    }
}
