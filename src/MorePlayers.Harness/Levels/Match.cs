using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MorePlayers.Harness.Levels
{
    /// <summary>The match that is being played, as the game has it now.</summary>
    internal sealed class Match
    {
        public VersusControl Control => LobbyManager.instance == null ? null : LobbyManager.instance.CurrentGameController as VersusControl;

        public bool IsChoosing => IsIn(GameControl.GamePhase.PLACE);

        public bool IsRacing => IsIn(GameControl.GamePhase.PLAY) && Control.runStarted;

        public PartyBox Box => Control.PartyBox;

        public bool BoxIsOpen => Box != null && Box.Visible && Box.pieces.Count > 0;

        public IReadOnlyList<GamePlayer> Players => Control.CurrentPlayerQueue.Where(p => p != null).OrderBy(p => p.networkNumber).ToList();

        public IReadOnlyList<PartyPickCursor> BoxCursors => Object.FindObjectsOfType<PartyPickCursor>().Where(c => c.Enabled).ToList();

        public Placeable ItemOf(GamePlayer player) => ((PiecePlacementCursor)player.CursorInstance).Piece;

        private bool IsIn(GameControl.GamePhase phase) => Control != null && Control.Phase == phase;
    }
}
