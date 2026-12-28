using System;

namespace MorePlayers.Core.Layout
{
    /// <summary>Keeps the party box readable: with more players come more items and more cursors.</summary>
    public sealed class PartyBoxCrowding
    {
        /// <param name="players">Players in this game. The box holds one item more than that.</param>
        public PartyBoxCrowding(int players) =>
            Scale = players <= PlayerLimit.Vanilla ? 1f : (float)Math.Sqrt((PlayerLimit.Vanilla + 1f) / (players + 1f));

        /// <summary>Size of items and cursors. All items together keep the area of a full vanilla box.</summary>
        public float Scale { get; }

        /// <summary>Smaller items leave room to move the circle they lie on outwards.</summary>
        public float Spread => 2f - Scale;
    }
}
