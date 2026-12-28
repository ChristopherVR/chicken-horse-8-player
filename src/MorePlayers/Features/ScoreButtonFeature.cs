using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MorePlayers.Core;
using MorePlayers.Hooks;

namespace MorePlayers.Features
{
    /// <summary>
    /// GameControl.ReceiveEvent works out who pressed a button by testing for players 1 to 4, and
    /// starts from 0. For a gamepad that only drives player 5 it stays 0, and the game then reads
    /// showScoreButtons[-1]. Start from the right player instead; the tests still win for 1 to 4.
    /// </summary>
    public sealed class ScoreButtonFeature : IFeature
    {
        private readonly PlayerLimit limit;

        public ScoreButtonFeature(PlayerLimit limit) => this.limit = limit;

        public void Install(IGameHooks hooks) =>
            hooks.Rewrite(GameMethod.Named(nameof(GameControl), nameof(GameControl.ReceiveEvent)), StartFromExtraPlayer);

        private void StartFromExtraPlayer(ILContext code)
        {
            var cursor = new ILCursor(code);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdcI4(0), i => i.MatchStfld<GameControl>(nameof(GameControl.inputPlayerNumber))))
            {
                throw new GameChangedException($"{nameof(GameControl.ReceiveEvent)}: {nameof(GameControl.inputPlayerNumber)} is not set to 0");
            }

            cursor.Index++;
            cursor.Emit(OpCodes.Pop);
            cursor.Emit(OpCodes.Ldarg_1);
            cursor.EmitDelegate<Func<InputEvent, int>>(input => limit.FirstExtraPlayerIn(input.PlayerBitMask));
        }
    }
}
