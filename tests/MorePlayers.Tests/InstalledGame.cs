using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using MorePlayers.Core;

namespace MorePlayers.Tests;

/// <summary>Reads the installed game's code without running it. Each instance has its own copy to edit.</summary>
public sealed class InstalledGame
{
    /// <summary>Marks tests that need the game. The build server leaves them out.</summary>
    public const string Trait = "Game";
    public const string Needed = "Needed";

    /// <summary>Set in the project file.</summary>
    internal const string GameFolderKey = "GameManaged";
    private const string GameAssembly = "Assembly-CSharp.dll";

    private readonly ModuleDefinition module;

    public InstalledGame()
    {
        module = ModuleDefinition.ReadModule(Path.Combine(ProjectSettings.Get(GameFolderKey), GameAssembly));
    }

    public IEnumerable<MethodDefinition> AllMethods => WithNested(module.Types).SelectMany(t => t.Methods).Where(m => m.HasBody);

    public MethodDefinition Find(GameMethod method)
    {
        var type = module.GetType(method.Type);
        var owner = method.IteratorClassPrefix == null ? type : type.NestedTypes.Single(t => t.Name.StartsWith(method.IteratorClassPrefix));
        return owner.Methods.Single(m => m.Name == method.Name);
    }

    private static IEnumerable<TypeDefinition> WithNested(IEnumerable<TypeDefinition> types) =>
        types.SelectMany(t => WithNested(t.NestedTypes).Prepend(t));
}
