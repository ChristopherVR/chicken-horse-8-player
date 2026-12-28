using System;
using MonoMod.Cil;
using MorePlayers.Core;

namespace MorePlayers.Hooks
{
    /// <summary>The ways a feature can change the game.</summary>
    public interface IGameHooks
    {
        /// <summary>
        /// Puts a method in place of the game's. Its first parameter is a delegate for the
        /// original, followed by the instance and the original parameters.
        /// </summary>
        void Around(GameMethod method, Delegate replacement);

        /// <summary>Edits the code of a method.</summary>
        void Rewrite(GameMethod method, Action<ILContext> edit);

        /// <summary>
        /// Runs for each component of a type in a newly loaded scene, switched off or not, before
        /// the server and clients register the scene's networked objects.
        /// </summary>
        void SceneLoadedWith<T>(Action<T> action);
    }
}
