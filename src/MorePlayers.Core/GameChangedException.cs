using System;

namespace MorePlayers.Core
{
    /// <summary>The game's code is not what the mod was written against.</summary>
    public sealed class GameChangedException : Exception
    {
        public GameChangedException(string message)
            : base(message)
        {
        }
    }
}
