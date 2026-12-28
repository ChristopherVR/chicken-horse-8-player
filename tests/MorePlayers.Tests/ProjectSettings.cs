using System.Linq;
using System.Reflection;

namespace MorePlayers.Tests;

/// <summary>Values that the project file passes to the tests.</summary>
internal static class ProjectSettings
{
    public static string Get(string key) =>
        typeof(ProjectSettings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value;
}
