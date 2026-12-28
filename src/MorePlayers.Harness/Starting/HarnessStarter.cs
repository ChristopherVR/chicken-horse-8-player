using System;
using MorePlayers.Core;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Levels;
using MorePlayers.Harness.Reporting;
using MorePlayers.Harness.Running;
using MorePlayers.Harness.Stages;
using MorePlayers.Hooks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MorePlayers.Harness.Starting
{
    /// <summary>Starts a run if the command line asks for one. Puts the parts together.</summary>
    internal sealed class HarnessStarter
    {
        private readonly IModLog log;

        public HarnessStarter(IModLog log) => this.log = log;

        public void Start()
        {
            if (Application.productName != HarnessInfo.SandboxProductName)
            {
                log.Error("The harness only runs in the sandbox copy of the game. Doing nothing.");
                return;
            }

            var options = new RunOptionsParser().Parse(Environment.GetCommandLineArgs());
            if (options == null)
            {
                log.Info($"No {RunOptionsParser.Switch} argument, so the game runs normally.");
                return;
            }

            Application.runInBackground = true;
            try
            {
                new SandboxIsolation(options).Install(new MonoModGameHooks(new GameCode(typeof(LobbyManager).Assembly)));
                RunFromFirstScene(CreateRun(options));
            }
            catch (Exception e)
            {
                log.Error($"The harness could not start. {e}");
                Application.Quit(HarnessRun.Failure);
            }
        }

        /// <summary>Objects made before the first scene do not always survive it.</summary>
        private static void RunFromFirstScene(HarnessRun run)
        {
            void OnLoaded(Scene scene, LoadSceneMode mode)
            {
                SceneManager.sceneLoaded -= OnLoaded;
                HarnessRunner.Create(run);
            }

            SceneManager.sceneLoaded += OnLoaded;
        }

        private static HarnessRun CreateRun(RunOptions options)
        {
            var report = new Report(options);
            var evidence = new Evidence(options.OutputFolder);
            var kit = new StageKit(options, report, new Waiter(() => Time.realtimeSinceStartup), new PadRack(), evidence);
            var steps = new ILevelStep[]
            {
                new ScoreboardStep(kit), new PickItemsStep(kit), new PlaceItemsStep(kit), new RaceStep(kit), new ScoreStep(kit), new SecondRoundStep(kit),
            };

            var sequence = new StageSequence(report, Debug.Log);
            sequence.Add(new MainMenuStage(kit));
            sequence.Add(new TreehouseStage(kit));
            sequence.Add(new CouchStage(kit));
            foreach (var level in options.Levels)
            {
                sequence.Add(new LevelStage(kit, level, steps));
            }

            return new HarnessRun(sequence, report, new JsonReportWriter(options.OutputFolder), evidence);
        }
    }
}
