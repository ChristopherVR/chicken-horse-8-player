using System;
using System.Collections.Generic;
using System.Linq;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using MorePlayers.Core;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace MorePlayers.Hooks
{
    /// <summary>Changes the running game with MonoMod. Disposing it undoes everything.</summary>
    public sealed class MonoModGameHooks : IGameHooks, IDisposable
    {
        private readonly GameCode code;
        private readonly Stack<Action> undo = new Stack<Action>();

        public MonoModGameHooks(GameCode code) => this.code = code;

        public void Around(GameMethod method, Delegate replacement)
        {
            var hook = new Hook(code.Find(method), replacement);
            undo.Push(hook.Dispose);
        }

        public void Rewrite(GameMethod method, Action<ILContext> edit)
        {
            var hook = new ILHook(code.Find(method), new ILContext.Manipulator(edit));
            undo.Push(hook.Dispose);
        }

        public void SceneLoadedWith<T>(Action<T> action)
        {
            UnityAction<Scene, LoadSceneMode> handler = (scene, _) =>
            {
                foreach (var component in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToList())
                {
                    action(component);
                }
            };
            SceneManager.sceneLoaded += handler;
            undo.Push(() => SceneManager.sceneLoaded -= handler);
        }

        public void Dispose()
        {
            while (undo.Count > 0)
            {
                undo.Pop()();
            }
        }
    }
}
