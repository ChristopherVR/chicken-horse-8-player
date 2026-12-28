namespace MorePlayers.Core.Layout
{
    /// <summary>
    /// Fits more entries in the space that a few evenly spaced ones took up. Works in fractions of
    /// the way from the first original entry (0) to the last (1), so it suits any direction.
    /// </summary>
    public sealed class EvenRow
    {
        private readonly int original;
        private readonly int count;

        public EvenRow(int original, int count)
        {
            this.original = original;
            this.count = count;
        }

        /// <summary>How much smaller each entry has to be.</summary>
        public float Scale => (float)original / count;

        /// <summary>Where the centre of an entry goes. The outer entries can lie beyond 0 and 1.</summary>
        public float PositionOf(int index)
        {
            var step = 1f / (original - 1);
            return (step * original * (index + 0.5f) / count) - (step / 2f);
        }
    }
}
