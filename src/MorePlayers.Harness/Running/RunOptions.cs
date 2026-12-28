using System.Collections.Generic;

namespace MorePlayers.Harness.Running
{
    internal sealed class RunOptions
    {
        public RunOptions(int players, IReadOnlyList<GameState.LevelName> levels, int instance, string outputFolder)
        {
            Players = players;
            Levels = levels;
            Instance = instance;
            OutputFolder = outputFolder;
        }

        public int Players { get; }

        public IReadOnlyList<GameState.LevelName> Levels { get; }

        /// <summary>Which of the games running side by side this is, from 0.</summary>
        public int Instance { get; }

        public bool IsFirstInstance => Instance == 0;

        public string OutputFolder { get; }
    }
}
