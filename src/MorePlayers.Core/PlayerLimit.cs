using System;

namespace MorePlayers.Core
{
    /// <summary>The most players in one game, and the values that follow from it.</summary>
    public sealed class PlayerLimit
    {
        /// <summary>The game's own limit.</summary>
        public const int Vanilla = 4;

        /// <summary>
        /// The game stores the start order as one decimal digit per player, and it has 15 playable
        /// animals. Eight is the most the screens are laid out and tested for.
        /// </summary>
        public const int Highest = 8;

        public PlayerLimit(int max)
        {
            if (max < Vanilla || max > Highest)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, $"The limit must be from {Vanilla} to {Highest}.");
            }

            Max = max;
        }

        /// <summary>What the game does without the mod.</summary>
        public static PlayerLimit OfTheGame { get; } = new PlayerLimit(Vanilla);

        public int Max { get; }

        public int LastIndex => Max - 1;

        public int OnePastMax => Max + 1;

        /// <summary>One bit per player, as in the game's controller masks.</summary>
        public int Mask => (1 << Max) - 1;

        public bool IsRaised => Max > Vanilla;

        /// <summary>The lowest player above four in a controller mask, or 0 when there is none.</summary>
        public int FirstExtraPlayerIn(int mask)
        {
            for (var player = Vanilla + 1; player <= Max; player++)
            {
                if ((mask & (1 << (player - 1))) != 0)
                {
                    return player;
                }
            }

            return 0;
        }

        public override string ToString() => $"{Max} players";
    }
}
