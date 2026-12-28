namespace MorePlayers.Core.Settings
{
    /// <summary>How the limit appears in a settings file.</summary>
    public static class MaxPlayersSetting
    {
        public const string Section = "General";
        public const string Key = "MaxPlayers";
        public const int Default = PlayerLimit.Highest;

        public static string Description { get; } =
            $"Most players in one game, from {PlayerLimit.Vanilla} to {PlayerLimit.Highest}. {PlayerLimit.Vanilla} leaves the game untouched. " +
            "Everyone in an online game needs the mod with the same value. Restart the game to apply.";
    }
}
