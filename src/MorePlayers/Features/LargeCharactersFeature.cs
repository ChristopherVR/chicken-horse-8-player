using System;
using MorePlayers.Core;
using MorePlayers.Hooks;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>
    /// With the "large characters" modifier the game starts players on two spots, with 3 and 4
    /// above 1 and 2. This carries on stacking.
    /// </summary>
    public sealed class LargeCharactersFeature : IFeature
    {
        /// <summary>The same numbers as in the game.</summary>
        private const int Spots = 2;
        private const float RowHeight = 0.66f;
        private const float RowShift = 0.1f;

        public void Install(IGameHooks hooks) => hooks.Around(
            GameMethod.Named(nameof(Level), nameof(Level.GetLargeCharacterSpawnPosition)),
            new Func<Func<Level, int, int, Vector3>, Level, int, int, Vector3>(GetPosition));

        private static Vector3 GetPosition(Func<Level, int, int, Vector3> original, Level level, int position, int players)
        {
            if (position < PlayerLimit.Vanilla)
            {
                return original(level, position, players);
            }

            var row = position / Spots;
            var step = (Vector3.up * Modifiers.GetInstance().CharacterScale * RowHeight) + (Vector3.right * RowShift);
            return level.GetSpawnPosition(position % Spots) + (step * row);
        }
    }
}
