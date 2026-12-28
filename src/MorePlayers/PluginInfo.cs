namespace MorePlayers
{
    /// <summary>How BepInEx and the settings file know the mod. The build adds the version.</summary>
    public static partial class PluginInfo
    {
        public const string Id = "christophervr.uch.moreplayers";
        public const string Name = "More Players";
        public const string GameProcess = "UltimateChickenHorse.exe";
        public const string SettingsSection = "General";
        public const string MaxPlayersSetting = "MaxPlayers";
    }
}
