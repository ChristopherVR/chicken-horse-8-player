using BepInEx;
using BepInEx.Logging;
using MorePlayers.Core;

namespace MorePlayers.Harness.Starting
{
    /// <summary>Starts the harness next to the BepInEx edition.</summary>
    [BepInPlugin(HarnessInfo.Id, HarnessInfo.Name, ModInfo.Version)]
    [BepInDependency(ModInfo.Id)]
    public sealed class HarnessPlugin : BaseUnityPlugin
    {
        private void Awake() => new HarnessStarter(new PluginLog(Logger)).Start();

        private sealed class PluginLog : IModLog
        {
            private readonly ManualLogSource source;

            public PluginLog(ManualLogSource source) => this.source = source;

            public void Info(string message) => source.LogInfo(message);

            public void Error(string message) => source.LogError(message);
        }
    }
}
