using System.Collections;

namespace MorePlayers.Harness.Levels
{
    /// <summary>One phase of a match.</summary>
    internal interface ILevelStep
    {
        /// <param name="match">The match in progress.</param>
        /// <param name="level">Name for screenshots.</param>
        IEnumerator Run(Match match, string level);
    }
}
