using BepInEx.Logging;
using MorePlayers.Core;

namespace MorePlayers.BepInExEdition
{
    public sealed class BepInExLog : IModLog
    {
        private readonly ManualLogSource source;

        public BepInExLog(ManualLogSource source) => this.source = source;

        public void Info(string message) => source.LogInfo(message);

        public void Error(string message) => source.LogError(message);
    }
}
