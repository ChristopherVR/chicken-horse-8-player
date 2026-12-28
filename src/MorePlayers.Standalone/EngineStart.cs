using System;
using MonoMod.RuntimeDetour;
using MorePlayers.Core;
using MorePlayers.Hooks;
using UnityEngine;

namespace MorePlayers.Standalone
{
    /// <summary>
    /// Waits for Unity. Doorstop starts the mod before the engine can be used, so this hooks a method
    /// that the engine calls once it is ready, before the first scene.
    /// </summary>
    public sealed class EngineStart
    {
        private readonly IModLog log;
        private Hook hook;
        private Action waiting;

        public EngineStart(IModLog log) => this.log = log;

        public void Then(Action action)
        {
            waiting = action;
            var ready = new GameCode(typeof(UnitySynchronizationContext).Assembly).Find(
                GameMethod.Named(typeof(UnitySynchronizationContext).FullName, nameof(UnitySynchronizationContext.InitializeSynchronizationContext)));
            hook = new Hook(ready, new Action<Action>(original =>
            {
                original();
                RunWaiting();
            }));
        }

        private void RunWaiting()
        {
            var action = waiting;
            waiting = null;
            try
            {
                action?.Invoke();
            }
            catch (Exception e)
            {
                log.Error($"Something went wrong at the start of the game. {e}");
            }
        }
    }
}
