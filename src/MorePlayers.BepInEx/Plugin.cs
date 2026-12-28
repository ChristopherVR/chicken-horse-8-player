using BepInEx;

namespace MorePlayers.BepInExEdition
{
    /// <summary>Where BepInEx starts the mod.</summary>
    [BepInPlugin(ModInfo.Id, ModInfo.Name, ModInfo.Version)]
    [BepInProcess(ModInfo.GameProcess)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private void Awake() => new Mod(new BepInExLog(Logger)).Start(new BepInExSettings(Config));
    }
}
