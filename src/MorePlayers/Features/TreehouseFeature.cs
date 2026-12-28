using MorePlayers.Core;
using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;
using UnityEngine.Networking;

namespace MorePlayers.Features
{
    /// <summary>The treehouse, where players join and pick a character and a level.</summary>
    public sealed class TreehouseFeature : IFeature
    {
        /// <summary>Far above the ids that Unity gives to scene objects, which count up from 1.</summary>
        private const int FirstSceneId = 1_000_000;

        /// <summary>The row of labels has space left for almost one more.</summary>
        private const float RoomForLabels = 4.8f;

        private const float CursorRowHeight = 2f;
        private const float CharacterRowHeight = 1.5f;

        private readonly PlayerLimit limit;
        private readonly SlotExtender slots;

        public TreehouseFeature(PlayerLimit limit, SlotExtender slots)
        {
            this.limit = limit;
            this.slots = slots;
        }

        public void Install(IGameHooks hooks) => hooks.SceneLoadedWith<LevelSelectController>(MakeRoom);

        private void MakeRoom(LevelSelectController treehouse)
        {
            treehouse.MaxPlayers = limit.Max;
            treehouse.JoinedPlayers = slots.Extend(treehouse.JoinedPlayers);
            treehouse.CursorSpawnPoint = slots.ExtendInRows(treehouse.CursorSpawnPoint, Vector3.up * CursorRowHeight);
            treehouse.UndergroundCharacterPosition = slots.ExtendInRows(treehouse.UndergroundCharacterPosition, Vector3.up * CharacterRowHeight);

            var original = treehouse.PlayerJoinIndicators.Length;
            treehouse.PlayerJoinIndicators = slots.ExtendInGroup(treehouse.PlayerJoinIndicators, RoomForLabels);
            for (var i = original; i < treehouse.PlayerJoinIndicators.Length; i++)
            {
                // Clients find the server's object by this id, so every machine has to use the same.
                treehouse.PlayerJoinIndicators[i].GetComponent<NetworkIdentity>().ForceSceneId(FirstSceneId + i);
            }
        }
    }
}
