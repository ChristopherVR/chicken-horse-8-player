using MorePlayers.Core.Layout;
using UnityEngine;
using UnityEngine.UI;

namespace MorePlayers.Layout
{
    /// <summary>A row of portraits with a plus between each, in the space of the message's own row of four.</summary>
    public sealed class PortraitRow
    {
        private readonly Vector3 first;
        private readonly Vector3 last;
        private readonly int original;
        private readonly Vector3 portraitScale;
        private readonly Vector3 plusScale;

        public PortraitRow(HotseatMessage message, int original, SlotExtender slots)
        {
            this.original = original;
            first = message.CharacterPortraits[0].transform.localPosition;
            last = message.CharacterPortraits[original - 1].transform.localPosition;
            portraitScale = message.CharacterPortraits[0].transform.localScale;
            plusScale = message.Pluses[0].transform.localScale;

            // The pluses come second so that they are drawn over the portraits.
            Portraits = slots.Extend(new Image[0], i => slots.Copy(message.CharacterPortraits[0], i));
            Pluses = slots.Extend(new Image[0], i => slots.Copy(message.Pluses[0], i));
        }

        public Image[] Portraits { get; }

        public Image[] Pluses { get; }

        public void ArrangeFor(int count)
        {
            var row = new EvenRow(original, count);
            for (var i = 0; i < count; i++)
            {
                Place(Portraits[i], row.PositionOf(i), portraitScale * row.Scale);
                Place(Pluses[i], (row.PositionOf(i) + row.PositionOf(i + 1)) / 2f, plusScale * row.Scale);
            }
        }

        private void Place(Image image, float position, Vector3 scale)
        {
            image.transform.localPosition = Vector3.LerpUnclamped(first, last, position);
            image.transform.localScale = scale;
        }
    }
}
