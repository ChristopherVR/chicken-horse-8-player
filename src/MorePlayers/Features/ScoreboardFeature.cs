using System;
using MorePlayers.Core;
using MorePlayers.Core.Layout;
using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>The scoreboard between rounds. Rows get thinner; their length still means points.</summary>
    public sealed class ScoreboardFeature : IFeature
    {
        private readonly SlotExtender slots;

        public ScoreboardFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks) => hooks.Around(
            GameMethod.Named(nameof(GraphScoreBoard), nameof(GraphScoreBoard.SetPlayerCount)),
            new Action<Action<GraphScoreBoard, int>, GraphScoreBoard, int>(SetPlayerCount));

        private void SetPlayerCount(Action<GraphScoreBoard, int> original, GraphScoreBoard board, int count)
        {
            if (count <= PlayerLimit.Vanilla)
            {
                original(board, count);
                return;
            }

            var first = board.ScorePositions[0].localPosition;
            var last = board.ScorePositions[PlayerLimit.Vanilla - 1].localPosition;
            var row = new EvenRow(PlayerLimit.Vanilla, count);
            board.ScorePositions = slots.Extend(board.ScorePositions, i => slots.Copy(board.ScorePositions[0], i));
            slots.Spread(board.ScorePositions, first, last, row);
            original(board, count);
            foreach (var line in board.playerScoreLines)
            {
                MakeThin(line, row.Scale);
            }
        }

        private static void MakeThin(ScoreLine line, float scale)
        {
            line.transform.localScale = new Vector3(1f, scale, 1f);

            // The picture and the name shrink both ways, or they would look squashed.
            Narrow(line.animalImage, scale);
            Narrow(line.animalName, scale);
        }

        private static void Narrow(Component part, float scale) =>
            part.transform.localScale = Vector3.Scale(part.transform.localScale, new Vector3(scale, 1f, 1f));
    }
}
