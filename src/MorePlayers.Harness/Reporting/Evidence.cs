using System.IO;
using UnityEngine;

namespace MorePlayers.Harness.Reporting
{
    /// <summary>Screenshots, for what a check cannot judge.</summary>
    internal sealed class Evidence
    {
        private readonly string folder;

        public Evidence(string folder)
        {
            this.folder = folder;
            Directory.CreateDirectory(folder);
        }

        public void Screenshot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"{name}.png"));
    }
}
