extern alias Mod;

using System.IO;
using System.Reflection;
using MorePlayers.Harness;
using MorePlayers.Harness.Starting;
using MorePlayers.Standalone;

namespace Doorstop
{
    /// <summary>Starts the standalone edition as Doorstop would, and the harness after it.</summary>
    public static class Entrypoint
    {
        public static void Start()
        {
            Mod::Doorstop.Entrypoint.Start();
            var folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var log = new FileLog(Path.Combine(folder, HarnessInfo.LogFile));
            new EngineStart(log).Then(new HarnessStarter(log).Start);
        }
    }
}
