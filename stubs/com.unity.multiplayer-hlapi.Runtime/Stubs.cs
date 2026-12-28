// Names and signatures only, for builds without the game. See docs/architecture.md.

namespace UnityEngine.Networking
{
    public class NetworkBehaviour : UnityEngine.MonoBehaviour
    {
    }

    public class NetworkIdentity : UnityEngine.MonoBehaviour
    {
        public void ForceSceneId(int newSceneId) => throw null;
    }

    public class NetworkLobbyManager : UnityEngine.Networking.NetworkManager
    {
        public UnityEngine.Networking.NetworkLobbyPlayer[] lobbySlots;
        public int maxPlayers { get => throw null; set => throw null; }
        public int maxPlayersPerConnection { get => throw null; set => throw null; }
    }

    public class NetworkLobbyPlayer : UnityEngine.Networking.NetworkBehaviour
    {
    }

    public class NetworkManager : UnityEngine.MonoBehaviour
    {
        public int maxConnections { get => throw null; set => throw null; }
    }
}
