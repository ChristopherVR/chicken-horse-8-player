using System;
using System.Collections;

namespace MorePlayers.Harness.Running
{
    internal sealed class Waiter
    {
        private readonly Func<float> clock;

        public Waiter(Func<float> clock) => this.clock = clock;

        public IEnumerator Seconds(float seconds) => AtMost(seconds, () => false);

        /// <summary>Waits for a condition, but carries on after the time so that the caller can report it.</summary>
        public IEnumerator AtMost(float seconds, Func<bool> condition)
        {
            var end = clock() + seconds;
            while (!condition() && clock() < end)
            {
                yield return null;
            }
        }

        /// <summary>Waits for something the run cannot go on without.</summary>
        public IEnumerator Until(string what, float seconds, Func<bool> condition)
        {
            yield return AtMost(seconds, condition);
            if (!condition())
            {
                throw new StageFailedException($"Waited {seconds}s for {what}");
            }
        }
    }
}
