using System;
using System.Collections;
using System.Collections.Generic;
using MorePlayers.Harness.Reporting;

namespace MorePlayers.Harness.Stages
{
    internal sealed class StageSequence
    {
        private readonly List<IStage> stages = new List<IStage>();
        private readonly Report report;
        private readonly Action<string> log;

        public StageSequence(Report report, Action<string> log)
        {
            this.report = report;
            this.log = log;
        }

        public void Add(IStage stage) => stages.Add(stage);

        public IEnumerator Run()
        {
            foreach (var stage in stages)
            {
                log($"Stage: {stage.Name}");
                report.Enter(stage.Name);
                yield return stage.Run();
            }
        }
    }
}
