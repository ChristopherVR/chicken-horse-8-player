using System;
using MorePlayers.Harness.Reporting;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Running
{
    /// <summary>One run from start to report.</summary>
    internal sealed class HarnessRun
    {
        public const int Failure = 1;
        private const int Success = 0;

        private readonly Routine routine;
        private readonly Report report;
        private readonly IReportWriter writer;
        private readonly Evidence evidence;

        public HarnessRun(StageSequence stages, Report report, IReportWriter writer, Evidence evidence)
        {
            routine = new Routine(stages.Run());
            this.report = report;
            this.writer = writer;
            this.evidence = evidence;
            Application.logMessageReceived += report.RecordLog;
        }

        public int ExitCode => report.Passed ? Success : Failure;

        /// <summary>Does one frame of work. Returns false when the run is over and the report is written.</summary>
        public bool Tick()
        {
            try
            {
                if (routine.Step())
                {
                    return true;
                }

                report.Finish();
            }
            catch (Exception e)
            {
                report.Abort(e is StageFailedException ? e.Message : e.ToString());
                evidence.Screenshot("aborted");
            }

            Application.logMessageReceived -= report.RecordLog;
            writer.Write(report);
            return false;
        }
    }
}
