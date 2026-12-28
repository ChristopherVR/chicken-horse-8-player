using System;
using MorePlayers.Core;
using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>The alive and dead icons and the results screen of challenge mode.</summary>
    public sealed class ChallengeFeature : IFeature
    {
        private readonly SlotExtender slots;

        public ChallengeFeature(SlotExtender slots) => this.slots = slots;

        public void Install(IGameHooks hooks)
        {
            hooks.Around(
                GameMethod.Named(nameof(PlayerStatusDisplay), nameof(PlayerStatusDisplay.SetSlotCount)),
                new Action<Action<PlayerStatusDisplay, int>, PlayerStatusDisplay, int>((original, display, count) =>
                {
                    ExtendStatus(display);
                    original(display, count);
                }));
            hooks.Around(
                GameMethod.Named(nameof(PlayerStatusDisplay), nameof(PlayerStatusDisplay.SetupSlot)),
                new Action<Action<PlayerStatusDisplay, int, Sprite, Sprite>, PlayerStatusDisplay, int, Sprite, Sprite>((original, display, player, alive, dead) =>
                {
                    ExtendStatus(display);
                    original(display, player, alive, dead);
                }));
            hooks.Before<ChallengeScoreboard>(nameof(ChallengeScoreboard.Start), ExtendResults);
        }

        private void ExtendStatus(PlayerStatusDisplay display) =>
            display.Slots = slots.Extend(display.Slots, i => slots.Copy(display.Slots[0], i));

        private void ExtendResults(ChallengeScoreboard results)
        {
            results.CharacterSpritesBG = slots.ExtendInPlace(results.CharacterSpritesBG, Vector3.right);
            results.CharacterSprites = slots.ExtendInPlace(results.CharacterSprites, Vector3.right);
        }
    }
}
