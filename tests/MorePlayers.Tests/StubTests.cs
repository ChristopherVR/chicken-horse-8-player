using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Xunit;

namespace MorePlayers.Tests;

/// <summary>
/// The build server compiles against the stubs, so a stub that differs from the game would give a
/// release that fails in the game only.
/// </summary>
[Trait(InstalledGame.Trait, InstalledGame.Needed)]
public class StubTests
{
    /// <summary>Set in the project file.</summary>
    private const string StubFolderKey = "GameStubs";

    public static TheoryData<string> Assemblies => new("Assembly-CSharp", "com.unity.multiplayer-hlapi.Runtime", "UnityEngine.UI");

    [Theory]
    [MemberData(nameof(Assemblies))]
    public void Stubs_match_the_game(string assembly)
    {
        using var stubs = Read(StubFolderKey, assembly);
        using var game = Read(InstalledGame.GameFolderKey, assembly);
        var wrong = WithNested(stubs.Types)
            .Where(t => t.Name != "<Module>" && !t.CustomAttributes.Any(a => a.AttributeType.Name == "CompilerGeneratedAttribute"))
            .SelectMany(t => Differences(t, game.GetType(t.FullName)))
            .ToList();

        Assert.True(wrong.Count == 0, string.Join("\n", wrong));
    }

    private static IEnumerable<string> Differences(TypeDefinition stub, TypeDefinition real)
    {
        if (real == null)
        {
            return [$"{stub.FullName} is not in the game"];
        }

        var fields = real.Fields.Select(Describe).ToHashSet();
        var methods = real.Methods.Select(Describe).ToHashSet();
        var names = real.Methods.Select(m => m.Name).ToHashSet();
        return stub.Fields.Select(Describe).Where(f => !fields.Contains(f))
            .Concat(stub.Methods.Where(m => !m.IsConstructor && !(OnlyNamesIt(m) ? names.Contains(m.Name) : methods.Contains(Describe(m)))).Select(Describe))
            .Concat(stub.BaseType?.FullName == real.BaseType?.FullName ? [] : [$"{stub.FullName} : {stub.BaseType}"]);
    }

    /// <summary>The mod uses these with nameof, so the stub leaves out the parameters and the result.</summary>
    private static bool OnlyNamesIt(MethodDefinition stub) => stub.Parameters.Count == 0 && stub.ReturnType.MetadataType == MetadataType.Void;

    private static string Describe(FieldDefinition field) => $"{(field.IsStatic ? "static " : string.Empty)}{field.FullName}";

    private static string Describe(MethodDefinition method) => $"{(method.IsStatic ? "static " : string.Empty)}{method.FullName}";

    private static ModuleDefinition Read(string folderKey, string assembly) =>
        ModuleDefinition.ReadModule(Path.Combine(ProjectSettings.Get(folderKey), $"{assembly}.dll"));

    private static IEnumerable<TypeDefinition> WithNested(IEnumerable<TypeDefinition> types) =>
        types.SelectMany(t => WithNested(t.NestedTypes).Prepend(t));
}
