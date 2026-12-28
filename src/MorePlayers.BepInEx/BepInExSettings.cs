using BepInEx.Configuration;
using MorePlayers.Core;
using MorePlayers.Core.Settings;

namespace MorePlayers.BepInExEdition
{
    /// <summary>Settings in BepInEx's own file for the mod. BepInEx corrects values that are not allowed.</summary>
    public sealed class BepInExSettings : IModSettings
    {
        private readonly ConfigEntry<int> maxPlayers;

        public BepInExSettings(ConfigFile file) => maxPlayers = file.Bind(
            MaxPlayersSetting.Section,
            MaxPlayersSetting.Key,
            MaxPlayersSetting.Default,
            new ConfigDescription(MaxPlayersSetting.Description, new AcceptableValueRange<int>(PlayerLimit.Vanilla, PlayerLimit.Highest)));

        public int MaxPlayers => maxPlayers.Value;
    }
}
