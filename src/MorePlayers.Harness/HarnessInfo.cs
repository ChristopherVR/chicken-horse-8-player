namespace MorePlayers.Harness
{
    internal static class HarnessInfo
    {
        public const string Id = ModInfo.Id + ".harness";
        public const string Name = ModInfo.Name + " Harness";

        public const string LogFile = "UchMorePlayers.Harness.log";

        /// <summary>scripts/New-Sandbox.ps1 renames its copy to this, which also gives it its own save folder.</summary>
        public const string SandboxProductName = "Ultimate Chicken Tests";
    }
}
