using System;
using System.Collections.Generic;
using System.Linq;

namespace MorePlayers.Harness.Running
{
    /// <summary>Reads "-harness players=8 max=8 levels=FARM,PIER instance=0 out=C:\folder".</summary>
    internal sealed class RunOptionsParser
    {
        public const string Switch = "-harness";

        private const string PlayersKey = "players";
        private const string MaxPlayersKey = "max";
        private const string LevelsKey = "levels";
        private const string InstanceKey = "instance";
        private const string OutputKey = "out";
        private const char KeySeparator = '=';
        private const char ListSeparator = ',';

        /// <summary>Returns null when the switch is absent. Throws when a value is missing.</summary>
        public RunOptions Parse(IEnumerable<string> arguments)
        {
            var own = arguments.SkipWhile(a => a != Switch).ToList();
            if (own.Count == 0)
            {
                return null;
            }

            var values = own.Select(a => a.Split(new[] { KeySeparator }, 2)).Where(p => p.Length == 2).ToDictionary(p => p[0], p => p[1]);
            var levels = values[LevelsKey].Split(ListSeparator).Select(name => (GameState.LevelName)Enum.Parse(typeof(GameState.LevelName), name, true));
            return new RunOptions(int.Parse(values[PlayersKey]), int.Parse(values[MaxPlayersKey]), levels.ToList(), int.Parse(values[InstanceKey]), values[OutputKey]);
        }
    }
}
