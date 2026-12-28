using System;
using System.IO;
using System.Reflection;
using MorePlayers;
using MorePlayers.Core.Settings;
using MorePlayers.Standalone;

namespace Doorstop
{
    /// <summary>Where winhttp.dll starts the mod. Doorstop looks for exactly this class and method.</summary>
    public static class Entrypoint
    {
        public static void Start()
        {
            var folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var log = new FileLog(Path.Combine(folder, StandaloneFiles.Log));
            try
            {
                new EngineStart(log).Then(() => new Mod(log).Start(new SettingsFile(Path.Combine(folder, StandaloneFiles.Settings), log)));
            }
            catch (Exception e)
            {
                log.Error($"The mod could not start, so the game is left as it is. {e}");
            }
        }
    }
}
