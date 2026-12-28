using MorePlayers.Hooks;

namespace MorePlayers.Features
{
    /// <summary>One part of the game that has to learn about more than four players.</summary>
    public interface IFeature
    {
        /// <summary>Throws when the game is not what the feature expects.</summary>
        void Install(IGameHooks hooks);
    }
}
