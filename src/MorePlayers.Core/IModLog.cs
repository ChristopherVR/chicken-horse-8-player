namespace MorePlayers.Core
{
    /// <summary>Where the mod tells the player what it did.</summary>
    public interface IModLog
    {
        void Info(string message);

        void Error(string message);
    }
}
