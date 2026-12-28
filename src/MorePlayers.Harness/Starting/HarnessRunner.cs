using MorePlayers.Harness.Running;
using UnityEngine;

namespace MorePlayers.Harness.Starting
{
    /// <summary>Does the work of a run, frame by frame, and closes the game at the end.</summary>
    internal sealed class HarnessRunner : MonoBehaviour
    {
        private HarnessRun run;

        public static void Create(HarnessRun run)
        {
            var holder = new GameObject(HarnessInfo.Name) { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(holder);
            holder.AddComponent<HarnessRunner>().run = run;
        }

        private void Update()
        {
            if (run != null && !run.Tick())
            {
                Application.Quit(run.ExitCode);
                run = null;
            }
        }
    }
}
