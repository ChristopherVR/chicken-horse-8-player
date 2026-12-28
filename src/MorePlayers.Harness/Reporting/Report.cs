using System.Collections.Generic;
using System.Linq;
using MorePlayers.Core;
using MorePlayers.Harness.Running;
using UnityEngine;

namespace MorePlayers.Harness.Reporting
{
    /// <summary>What a run found. Its properties are the fields of the report file.</summary>
    internal sealed class Report
    {
        private const int MostLogEntries = 100;

        private readonly List<Check> checks = new List<Check>();
        private readonly LogEntries exceptions = new LogEntries(MostLogEntries);
        private readonly LogEntries errors = new LogEntries(MostLogEntries);
        private string stage = "startup";
        private bool finished;

        public Report(RunOptions options, PlayerLimit limit)
        {
            Players = options.Players;
            MaxPlayers = limit.Max;
            Levels = options.Levels.Select(level => level.ToString()).ToList();
        }

        public bool Passed => finished && AbortedBecause == null && exceptions.Count == 0 && checks.Count > 0 && checks.All(check => check.Passed);

        public int Players { get; }

        public int MaxPlayers { get; }

        public IReadOnlyList<string> Levels { get; }

        public float Seconds { get; private set; }

        public string AbortedBecause { get; private set; }

        public IEnumerable<Check> Checks => checks;

        public IEnumerable<string> Exceptions => exceptions;

        public IEnumerable<string> Errors => errors;

        public void Enter(string name) => stage = name;

        public void Expect(bool passed, string name, string detail = "") => checks.Add(new Check(stage, name, passed, detail));

        public void ExpectAll(int count, string name) => Expect(count == Players, name, $"{count} of {Players}");

        public void Finish() => End(null);

        public void Abort(string reason) => End(reason);

        public void RecordLog(string message, string stack, LogType type)
        {
            switch (type)
            {
                case LogType.Exception:
                    exceptions.Add(stage, message, stack);
                    break;
                case LogType.Error:
                case LogType.Assert:
                    errors.Add(stage, message, stack);
                    break;
            }
        }

        private void End(string reason)
        {
            finished = reason == null;
            AbortedBecause = reason;
            Seconds = Time.realtimeSinceStartup;
        }
    }
}
