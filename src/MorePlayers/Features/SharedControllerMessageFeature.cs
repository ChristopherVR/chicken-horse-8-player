using System;
using System.Runtime.CompilerServices;
using MorePlayers.Core;
using MorePlayers.Hooks;
using MorePlayers.Layout;
using UnityEngine.UI;

namespace MorePlayers.Features
{
    /// <summary>
    /// The "sharing a controller" message has fixed layouts for two, three and four portraits. For
    /// more, it gets a row of smaller portraits while the game fills it in.
    /// </summary>
    public sealed class SharedControllerMessageFeature : IFeature
    {
        private readonly SlotExtender slots;
        private readonly ConditionalWeakTable<HotseatMessage, PortraitRow> rows = new ConditionalWeakTable<HotseatMessage, PortraitRow>();

        public SharedControllerMessageFeature(SlotExtender slots) => this.slots = slots;

        public delegate void ShowMessage(HotseatMessage message, Player added, Player[] previous, float time, bool canChooseAnother);

        private delegate void ShowMessageHook(ShowMessage original, HotseatMessage message, Player added, Player[] previous, float time, bool canChooseAnother);

        public void Install(IGameHooks hooks) =>
            hooks.Around(GameMethod.Named(nameof(HotseatMessage), nameof(HotseatMessage.ShowMessage)), new ShowMessageHook(Show));

        private void Show(ShowMessage original, HotseatMessage message, Player added, Player[] previous, float time, bool canChooseAnother)
        {
            var count = previous.Length + 1;
            if (count <= PlayerLimit.Vanilla)
            {
                original(message, added, previous, time, canChooseAnother);
                return;
            }

            var row = rows.GetValue(message, CreateRow);
            row.ArrangeFor(count);
            var (portraits, pluses) = (message.CharacterPortraits, message.Pluses);
            (message.CharacterPortraits, message.Pluses) = (row.Portraits, row.Pluses);
            try
            {
                original(message, added, previous, time, canChooseAnother);
            }
            finally
            {
                (message.CharacterPortraits, message.Pluses) = (portraits, pluses);
            }
        }

        private PortraitRow CreateRow(HotseatMessage message)
        {
            var row = new PortraitRow(message, PlayerLimit.Vanilla, slots);

            // The message hides and fades the images it found when it woke up. Look again.
            message.imgs = message.GetComponentsInChildren<Image>();
            return row;
        }
    }
}
