using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MorePlayers.Harness.Input;
using MorePlayers.Harness.Stages;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>Everyone starts and can run.</summary>
    internal sealed class RaceStep : ILevelStep
    {
        private const float StartSeconds = 45;
        private const float SettleSeconds = 0.3f;
        private const float RunSeconds = 0.6f;

        /// <summary>The game ignores the button for a second after it has shown the board.</summary>
        private const float ScoreboardSeconds = 3;

        private const float LeastDistanceApart = 0.05f;
        private const float LeastDistanceRun = 0.2f;

        private readonly StageKit kit;

        public RaceStep(StageKit kit) => this.kit = kit;

        public IEnumerator Run(Match match, string level)
        {
            yield return kit.Wait.Until("the race", StartSeconds, () => match.IsRacing);
            yield return kit.Wait.Seconds(SettleSeconds);
            kit.Evidence.Screenshot($"{level}-3-race");

            var racers = match.Players.Where(p => p.CharacterInstance != null && !p.CharacterInstance.Dead).Select(p => new Racer(p)).ToList();
            var closest = racers.SelectMany((a, i) => racers.Skip(i + 1).Select(b => Vector2.Distance(a.Start, b.Start))).Min();
            kit.Report.ExpectAll(racers.Count, "every character is in the level");
            kit.Report.Expect(closest > LeastDistanceApart, "characters start apart", $"closest two: {closest:F2}");

            var large = Enumerable.Range(0, racers.Count).Select(i => match.Control.LevelLayout.GetLargeCharacterSpawnPosition(i, racers.Count));
            kit.Report.ExpectAll(large.Distinct().Count(), "large characters have their own places to start");

            yield return LookAtScoreboard(match);

            // Both ways, so that a wall on one side is not a failure.
            yield return Push(racers, Vector2.right);
            yield return Push(racers, Vector2.left);
            kit.Pads.PushAllSticks(Vector2.zero);
            foreach (var racer in racers)
            {
                kit.Report.Expect(racer.Furthest > LeastDistanceRun, $"player {racer.Number} controls their character", $"ran {racer.Furthest:F2}");
            }

            // Some levels start on a narrow platform.
            racers.ForEach(racer => racer.Return());
        }

        /// <summary>Everyone presses the button in turn. The board only has to come up and go away again.</summary>
        private IEnumerator LookAtScoreboard(Match match)
        {
            var board = match.Control.graphScoreBoardInstance;
            foreach (var player in match.Players)
            {
                var pad = kit.Pads.Of(player.LocalPlayer);
                pad.Hold(VirtualPad.Scoreboard);
                yield return kit.Wait.AtMost(ScoreboardSeconds, () => board.Showing);
                var died = player.CharacterInstance.Dead;
                kit.Report.Expect(board.Showing || died, $"player {player.networkNumber} opens the scoreboard", died ? "died in the level, so the game does not allow it" : string.Empty);
                pad.Release(VirtualPad.Scoreboard);
                yield return kit.Wait.AtMost(ScoreboardSeconds, () => !board.Showing);
            }
        }

        private IEnumerator Push(IReadOnlyList<Racer> racers, Vector2 direction)
        {
            kit.Pads.PushAllSticks(direction);
            yield return kit.Wait.AtMost(RunSeconds, () =>
            {
                foreach (var racer in racers)
                {
                    racer.Measure();
                }

                return false;
            });
        }

        private sealed class Racer
        {
            private readonly Character character;

            public Racer(GamePlayer player)
            {
                character = player.CharacterInstance;
                Number = player.networkNumber;
                Start = character.transform.position;
            }

            public int Number { get; }

            public Vector2 Start { get; }

            public float Furthest { get; private set; }

            public void Measure() => Furthest = Mathf.Max(Furthest, Mathf.Abs(character.transform.position.x - Start.x));

            public void Return() => character.PositionCharacter(Start);
        }
    }
}
