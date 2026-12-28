using System;

namespace MorePlayers.Harness.Running
{
    /// <summary>A step could not finish, so the rest of the run makes no sense.</summary>
    internal sealed class StageFailedException : Exception
    {
        public StageFailedException(string message)
            : base(message)
        {
        }
    }
}
