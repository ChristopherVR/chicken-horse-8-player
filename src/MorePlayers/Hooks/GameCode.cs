using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MorePlayers.Core;

namespace MorePlayers.Hooks
{
    /// <summary>Finds methods in the running game.</summary>
    public sealed class GameCode
    {
        private const BindingFlags Declared =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private readonly Assembly assembly;

        public GameCode(Assembly assembly) => this.assembly = assembly;

        public MethodBase Find(GameMethod method)
        {
            var type = assembly.GetType(method.Type) ?? throw new GameChangedException($"{method}: class not found");
            var owner = method.IteratorClassPrefix == null
                ? type
                : Only(type.GetNestedTypes(Declared).Where(t => t.Name.StartsWith(method.IteratorClassPrefix, StringComparison.Ordinal)), method);
            return Only(owner.GetMembers(Declared).OfType<MethodBase>().Where(m => m.Name == method.Name), method);
        }

        private static T Only<T>(IEnumerable<T> candidates, GameMethod method)
        {
            var found = candidates.ToList();
            return found.Count == 1 ? found[0] : throw new GameChangedException($"{method}: expected one, found {found.Count}");
        }
    }
}
