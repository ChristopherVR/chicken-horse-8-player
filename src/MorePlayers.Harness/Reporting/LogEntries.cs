using System.Collections;
using System.Collections.Generic;

namespace MorePlayers.Harness.Reporting
{
    /// <summary>Distinct log messages. The game repeats some of them every frame.</summary>
    internal sealed class LogEntries : IEnumerable<string>
    {
        private readonly int most;
        private readonly HashSet<string> seen = new HashSet<string>();
        private readonly List<string> entries = new List<string>();

        public LogEntries(int most) => this.most = most;

        public int Count => entries.Count;

        public void Add(string stage, string message, string stack)
        {
            if (entries.Count < most && seen.Add(message + stack))
            {
                entries.Add($"[{stage}] {message}\n{stack}".TrimEnd());
            }
        }

        public IEnumerator<string> GetEnumerator() => entries.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
