namespace MorePlayers.Harness
{
    internal static class HarnessInfo
    {
        public const string Id = PluginInfo.Id + ".harness";
        public const string Name = PluginInfo.Name + " Harness";

        /// <summary>scripts/New-Sandbox.ps1 renames its copy to this, which also gives it its own save folder.</summary>
        public const string SandboxProductName = "Ultimate Chicken Tests";
    }
}
