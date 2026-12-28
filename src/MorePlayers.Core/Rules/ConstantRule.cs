using System;

namespace MorePlayers.Core.Rules
{
    /// <summary>One hardcoded player limit in the game's code.</summary>
    public sealed class ConstantRule
    {
        private readonly Func<PlayerLimit, object> value;
        private readonly int[] occurrences;

        /// <param name="method">The method that has the limit.</param>
        /// <param name="value">
        /// How the constant follows from the limit. Gives both the constant to look for, from the
        /// game's own limit, and the one to put in its place.
        /// </param>
        /// <param name="total">How often the method loads the constant. Another count means the game changed.</param>
        /// <param name="occurrences">One-based positions to replace; none means all of them.</param>
        public ConstantRule(GameMethod method, Func<PlayerLimit, object> value, int total, params int[] occurrences)
        {
            Method = method;
            Total = total;
            this.value = value;
            this.occurrences = occurrences;
        }

        public GameMethod Method { get; }

        public int Total { get; }

        /// <summary>The int or string that the unchanged game loads.</summary>
        public object Constant => ValueFor(PlayerLimit.OfTheGame);

        public object ValueFor(PlayerLimit limit) => value(limit);

        public bool Replaces(int occurrence) => occurrences.Length == 0 || Array.IndexOf(occurrences, occurrence) >= 0;

        public override string ToString() => $"{Method} ({Constant})";
    }
}
