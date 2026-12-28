// Names and signatures only, for builds without the game. See docs/architecture.md.

public class BaseScoreboard : UnityEngine.MonoBehaviour
{
}

public class BeeSwarm : UnityEngine.MonoBehaviour
{
    private void Awake() => throw null;
}

public class ChallengeScoreboard : BaseScoreboard
{
    public UnityEngine.UI.Image[] CharacterSprites;
    public UnityEngine.UI.Image[] CharacterSpritesBG;
    protected void Start() => throw null;
    public void SetPlayerCharacter() => throw null;
    public void SetPlayerAlive() => throw null;
    public void SetPlayerCoins() => throw null;
    public void SetPlayerEndTime() => throw null;
    public void SetPlayerGSID() => throw null;
    public void SetPlayerDisconnected() => throw null;
    public void ResetRound() => throw null;
    public void SetWorldRecord() => throw null;
    private void CountCoins() => throw null;
    private void RunWasSuccessful() => throw null;
    public void CollectPlayerIds() => throw null;
    private void showResult() => throw null;
}

public class Character : UnityEngine.Networking.NetworkBehaviour
{
    public enum Animals
    {
    }
}

public abstract class Controller : UnityEngine.MonoBehaviour
{
    public void AddPlayer() => throw null;
    public void RemovePlayer() => throw null;
    public void GetLastPlayerNumber() => throw null;
    public void GetLastPlayerNumberAfter() => throw null;
    public void ClearPlayers() => throw null;
    public void AssociateCharacter() => throw null;
}

public class ControllerDisconnect : UnityEngine.MonoBehaviour
{
    public XboxReconnectPrompt[] ConnectPrompts;
    private static bool[] showingPrompts;
    private System.Collections.Generic.List<InputReceiver>[] orphanedReceivers;
    private Character.Animals[][] orphanedCharacters;
    public static void SetPromptForPlayer() => throw null;
    private void Start() => throw null;
    private void assignControllerToPlayer() => throw null;
}

public class Cursor : UnityEngine.Networking.NetworkBehaviour
{
}

public class DiscordListener : UnityEngine.MonoBehaviour
{
    private void DiscordListener_OnActivityJoin() => throw null;
    private void setPartyOnline() => throw null;
}

public class GameControl : UnityEngine.Networking.NetworkBehaviour
{
    protected int inputPlayerNumber;
    public void ReceiveEvent() => throw null;
}

public class GameSettings : UnityEngine.ScriptableObject
{
    public int MaxPlayers;
    public UnityEngine.Color[] PlayerColors;
    public float partyBoxItemScale;
    public string MatchmakingNumber { get => throw null; }
    public static GameSettings GetInstance() => throw null;
}

public class GamesparksMatchmaker : UnityMatchmaker
{
}

public class GraphScoreBoard : BaseScoreboard
{
    protected ScoreLine[] playerScoreLines;
    public UnityEngine.RectTransform[] ScorePositions;
    public void SetPlayerCharacter() => throw null;
    public void SetPlayerCount() => throw null;
}

public class handicap : UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform[] HandicapLineSlots;
    private void Start() => throw null;
}

public class HotSeat : UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform[] SeatPositions;
    private void Start() => throw null;
    public void SitPlayer() => throw null;
    public void UnsitPlayer() => throw null;
    public void PlayerSitting() => throw null;
    public void PlayersWithController() => throw null;
    public void GetLastPlayerWithController() => throw null;
}

public class HotseatMessage : UIGraphic
{
    public UnityEngine.UI.Image[] CharacterPortraits;
    public UnityEngine.UI.Image[] Pluses;
    public void ShowMessage() => throw null;
}

public abstract class InControlController : Controller
{
}

public class InputEvent
{
    public int PlayerBitMask { get => throw null; set => throw null; }
}

public interface InputReceiver
{
}

public class InventoryBook : UnityEngine.MonoBehaviour
{
    public UnityEngine.Transform[] cursorSpawnLocation;
    private void Awake() => throw null;
    public void HasCursor() => throw null;
    public void GetCursor() => throw null;
    public void AddPlayer() => throw null;
}

public class KeyboardInput : InControlController
{
    public void Reset() => throw null;
}

public class KickTracker
{
    public void ClearPlayer() => throw null;
    public void CountVotes() => throw null;
    public void VotesFromNetworkNumber() => throw null;
}

public class Level : UnityEngine.MonoBehaviour
{
    public UnityEngine.Vector3 GetSpawnPosition(float desiredPosition) => throw null;
    public void GetLargeCharacterSpawnPosition() => throw null;
}

public class LevelSelectController : UnityEngine.Networking.NetworkBehaviour
{
    public int MaxPlayers;
    public playerJoinIndicator[] PlayerJoinIndicators;
    public UnityEngine.Transform[] CursorSpawnPoint;
    public LobbyPlayer[] JoinedPlayers;
    public UnityEngine.Transform[] UndergroundCharacterPosition;
    private void SetupLobbyAfterWait() => throw null;
}

public class LobbyManager : UnityEngine.Networking.NetworkLobbyManager
{
    public static LobbyManager instance { get => throw null; }
    private void Awake() => throw null;
    public void OnLobbyClientAddPlayerFailed() => throw null;
}

public class LobbyPlayer : UnityEngine.Networking.NetworkLobbyPlayer
{
}

public class LobbyPointCounter : UnityEngine.MonoBehaviour
{
    private bool[] playerPlayedGame;
    public void Reset() => throw null;
    public void handleEvent() => throw null;
}

public class LobbySkillTracker : UnityEngine.Networking.NetworkBehaviour
{
    public void UpdateLobbyInfo() => throw null;
    public void RecalculateScores() => throw null;
}

public class MainMenuControl : UnityEngine.MonoBehaviour
{
    protected void Start() => throw null;
}

public abstract class Matchmaker : UnityEngine.MonoBehaviour
{
    public static void CleanUpPlayers() => throw null;
}

public class Modifiers : UnityEngine.ScriptableObject
{
    public float CharacterScale { get => throw null; }
    public static Modifiers GetInstance() => throw null;
}

public class PartyBox : UIGraphic
{
    private PartyPickCursor[] cursors;
    public float PlacementRadius;
    public float CursorRadius;
    protected void Awake() => throw null;
    public void SetPlayerCount() => throw null;
    public void AddPlayer() => throw null;
    private void openFlaps() => throw null;
}

public class PartyPickCursor : PickCursor
{
}

public class PickableButton : UnityEngine.MonoBehaviour
{
}

public class PickableNetworkButton : PickableButton
{
    public void OnAccept() => throw null;
    protected void Update() => throw null;
    public void SetSearchResultInfo() => throw null;
}

public class PickCursor : Cursor
{
}

public class Player
{
}

public class playerJoinIndicator : UnityEngine.Networking.NetworkBehaviour
{
}

public class PlayerStatusDisplay : UnityEngine.MonoBehaviour
{
    public StatusSlot[] Slots;
    public void SetupSlot() => throw null;
    public void SetSlotCount() => throw null;
}

public class ScoreLine : UnityEngine.MonoBehaviour
{
    public UnityEngine.UI.Image animalImage;
    public UnityEngine.UI.Text animalName;
}

public class StatTracker
{
    public void OnLocalPlayerAdded() => throw null;
    public void GetSaveFileDataForLocalPlayer() => throw null;
    public void SaveGameForAnimal() => throw null;
}

public class StatusSlot : UnityEngine.MonoBehaviour
{
}

public class SteamLobbySearchList : UnityEngine.MonoBehaviour
{
    private void checkForListUpdates() => throw null;
}

public class SteamMatchmaker : GamesparksMatchmaker
{
    protected void createSocialLobby() => throw null;
    private void OnSteamLobbyJoinRequested() => throw null;
}

public class SwitchController : Controller
{
    public void Reset() => throw null;
}

public abstract class UIElement : UnityEngine.MonoBehaviour
{
}

public class UIGraphic : UIElement
{
    private UnityEngine.UI.Image[] imgs;
}

public class UnityMatchmaker : Matchmaker
{
    public void CheckHostConnectivity() => throw null;
    protected void onLobbyJoined() => throw null;
}

public class VersusControl : GameControl
{
    protected bool playersLeftToPlace { get => throw null; }
}

public class X360Controller : InControlController
{
    public void Reset() => throw null;
}

public class XboxReconnectPrompt : UnityEngine.MonoBehaviour
{
}
