using System.Collections.Generic;
using MorePlayers.Hooks;
using MorePlayers.Layout;

namespace MorePlayers.Features
{
    /// <summary>The "reconnect your controller" prompts at the bottom of the screen.</summary>
    public sealed class ReconnectPromptsFeature : IFeature
    {
        private const float RoomForPrompts = 4.8f;

        private readonly SlotExtender slots;

        public ReconnectPromptsFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks)
        {
            hooks.Before<ControllerDisconnect>(nameof(ControllerDisconnect.Start), MakeRoom);
            ControllerDisconnect.showingPrompts = slots.Extend(ControllerDisconnect.showingPrompts);
        }

        private void MakeRoom(ControllerDisconnect prompts)
        {
            prompts.orphanedReceivers = slots.Extend(prompts.orphanedReceivers, _ => new List<InputReceiver>());
            prompts.orphanedCharacters = slots.Extend(prompts.orphanedCharacters);
            prompts.ConnectPrompts = slots.ExtendInGroup(prompts.ConnectPrompts, RoomForPrompts);
        }
    }
}
