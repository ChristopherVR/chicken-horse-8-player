namespace MorePlayers.Core.Settings
{
    /// <summary>What a player can choose. The values are always allowed ones.</summary>
    public interface IModSettings
    {
        int MaxPlayers { get; }
    }
}
