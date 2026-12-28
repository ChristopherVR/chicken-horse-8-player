using System.Collections.Generic;

namespace MorePlayers.Harness.Running
{
    internal sealed class RunOptions
    {
        public RunOptions(int players, int maxPlayers, IReadOnlyList<GameState.LevelName> levels, int instance, string outputFolder)
        {
            Players = players;
            MaxPlayers = maxPlayers;
            Levels = levels;
            Instance = instance;
            OutputFolder = outputFolder;
        }

        public int Players { get; }

        /// <summary>The limit that the mod is set to.</summary>
        public int MaxPlayers { get; }

        public IReadOnlyList<GameState.LevelName> Levels { get; }

        /// <summary>Which of the games running side by side this is, from 0.</summary>
        public int Instance { get; }

        public bool IsFirstInstance => Instance == 0;

        public string OutputFolder { get; }
    }
}
