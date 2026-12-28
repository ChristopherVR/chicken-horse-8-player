using System;
using BepInEx;
using BepInEx.Bootstrap;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Levels;
using MorePlayers.Harness.Reporting;
using MorePlayers.Harness.Running;
using MorePlayers.Harness.Stages;
using MorePlayers.Hooks;
using UnityEngine;

namespace MorePlayers.Harness
{
    /// <summary>Where BepInEx starts the harness. Puts the parts together and ticks the run.</summary>
    [BepInPlugin(HarnessInfo.Id, HarnessInfo.Name, PluginInfo.Version)]
    [BepInDependency(PluginInfo.Id)]
    public sealed class HarnessPlugin : BaseUnityPlugin
    {
        private HarnessRun run;

        private void Awake()
        {
            if (Application.productName != HarnessInfo.SandboxProductName)
            {
                Logger.LogError("The harness only runs in the sandbox copy of the game. Doing nothing.");
                return;
            }

            var options = new RunOptionsParser().Parse(Environment.GetCommandLineArgs());
            if (options == null)
            {
                Logger.LogInfo($"No {RunOptionsParser.Switch} argument, so the game runs normally.");
                return;
            }

            Application.runInBackground = true;
            try
            {
                new SandboxIsolation(options).Install(new MonoModGameHooks(new GameCode(typeof(LobbyManager).Assembly)));
                run = CreateRun(options, ((Plugin)Chainloader.PluginInfos[PluginInfo.Id].Instance).Limit);
            }
            catch (Exception e)
            {
                Logger.LogError($"The harness could not start. {e}");
                Application.Quit(HarnessRun.Failure);
            }
        }

        private void Update()
        {
            if (run != null && !run.Tick())
            {
                Application.Quit(run.ExitCode);
                run = null;
            }
        }

        private static HarnessRun CreateRun(RunOptions options, Core.PlayerLimit limit)
        {
            var report = new Report(options, limit);
            var evidence = new Evidence(options.OutputFolder);
            var kit = new StageKit(options, report, new Waiter(() => Time.realtimeSinceStartup), new PadRack(), evidence);
            var steps = new ILevelStep[]
            {
                new ScoreboardStep(kit), new PickItemsStep(kit), new PlaceItemsStep(kit), new RaceStep(kit), new ScoreStep(kit), new SecondRoundStep(kit),
            };

            var sequence = new StageSequence(report, Debug.Log);
            sequence.Add(new MainMenuStage(kit, limit));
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
