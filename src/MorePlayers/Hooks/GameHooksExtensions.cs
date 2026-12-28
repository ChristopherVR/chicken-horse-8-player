using System;
using MorePlayers.Core;

namespace MorePlayers.Hooks
{
    public static class GameHooksExtensions
    {
        /// <summary>Runs before a method that has no parameters and returns nothing.</summary>
        public static void Before<T>(this IGameHooks hooks, string method, Action<T> action) =>
            hooks.Around(GameMethod.Named(typeof(T).FullName, method), new Action<Action<T>, T>((original, self) =>
            {
                action(self);
                original(self);
            }));

        /// <summary>Runs after a method that has no parameters and returns nothing.</summary>
        public static void After<T>(this IGameHooks hooks, string method, Action<T> action) =>
            hooks.Around(GameMethod.Named(typeof(T).FullName, method), new Action<Action<T>, T>((original, self) =>
            {
                original(self);
                action(self);
            }));
    }
}
