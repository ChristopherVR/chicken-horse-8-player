using System.Collections;
using System.Collections.Generic;

namespace MorePlayers.Harness.Running
{
    /// <summary>
    /// Runs nested enumerators, one step per frame. Unity's own coroutines swallow exceptions,
    /// which would leave the harness hanging instead of failing.
    /// </summary>
    internal sealed class Routine
    {
        private readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();

        public Routine(IEnumerator root) => stack.Push(root);

        /// <summary>Returns false when finished. Throws what a step threw.</summary>
        public bool Step()
        {
            while (stack.Count > 0)
            {
                var top = stack.Peek();
                if (!top.MoveNext())
                {
                    stack.Pop();
                }
                else if (top.Current is IEnumerator nested)
                {
                    stack.Push(nested);
                }
                else
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Runs several at the same time, until all have finished.</summary>
        public static IEnumerator Together(IEnumerable<IEnumerator> parts)
        {
            var routines = new List<Routine>();
            foreach (var part in parts)
            {
                routines.Add(new Routine(part));
            }

            while (routines.Count > 0)
            {
                routines.RemoveAll(routine => !routine.Step());
                yield return null;
            }
        }
    }
}
