using System;
using MorePlayers.Core;
using MorePlayers.Core.Layout;
using UnityEngine;
using UnityEngine.UI;

namespace MorePlayers.Layout
{
    /// <summary>Grows the per-player arrays that the game keeps in its scenes and prefabs.</summary>
    public sealed class SlotExtender
    {
        private readonly PlayerLimit limit;

        public SlotExtender(PlayerLimit limit) => this.limit = limit;

        /// <summary>
        /// Returns the array with an entry for every player. Existing entries stay; new ones come
        /// from <paramref name="create"/>, which gets the index. Does nothing to a full array.
        /// </summary>
        public T[] Extend<T>(T[] slots, Func<int, T> create)
        {
            var extended = new T[Math.Max(slots.Length, limit.Max)];
            slots.CopyTo(extended, 0);
            for (var i = slots.Length; i < extended.Length; i++)
            {
                extended[i] = create(i);
            }

            return extended;
        }

        public T[] Extend<T>(T[] slots) => Extend(slots, _ => default);

        /// <summary>Extends with copies of the existing objects, each moved from its original by an offset per extra row.</summary>
        public T[] ExtendInRows<T>(T[] slots, Vector3 offset)
            where T : Component => Extend(slots, i =>
            {
                var copy = Copy(slots[i % slots.Length], i);
                copy.transform.position += offset * (i / slots.Length);
                return copy;
            });

        /// <summary>Extends a straight row, spreading all entries over the space of the original ones.</summary>
        /// <param name="shrink">Direction in which entries get smaller, as a vector of ones and zeros.</param>
        public T[] ExtendInPlace<T>(T[] slots, Vector3 shrink)
            where T : Component
        {
            var extended = Extend(slots, i => Copy(slots[0], i));
            if (extended.Length > slots.Length)
            {
                var row = new EvenRow(slots.Length, extended.Length);
                Spread(extended, slots[0].transform.localPosition, slots[slots.Length - 1].transform.localPosition, row);
                foreach (var slot in extended)
                {
                    slot.transform.localScale = Vector3.Scale(slot.transform.localScale, Vector3.one - (shrink * (1f - row.Scale)));
                }
            }

            return extended;
        }

        /// <summary>Extends a row that a layout group positions, and shrinks its entries until they fit.</summary>
        /// <param name="room">How many entries of full size the row has room for.</param>
        public T[] ExtendInGroup<T>(T[] slots, float room)
            where T : Component
        {
            var last = slots[slots.Length - 1].transform.GetSiblingIndex();
            var extended = Extend(slots, i =>
            {
                var copy = Copy(slots[i % slots.Length], i);
                copy.transform.SetSiblingIndex(last + i - slots.Length + 1);
                return copy;
            });
            var group = slots[0].GetComponentInParent<HorizontalOrVerticalLayoutGroup>(true);
            group.childScaleWidth = true;
            group.childScaleHeight = true;
            var scale = Mathf.Min(1f, room / extended.Length);
            foreach (var slot in extended)
            {
                slot.transform.localScale = new Vector3(scale, scale, 1f);
            }

            return extended;
        }

        public void Spread<T>(T[] entries, Vector3 first, Vector3 last, EvenRow row)
            where T : Component
        {
            for (var i = 0; i < entries.Length; i++)
            {
                entries[i].transform.localPosition = Vector3.LerpUnclamped(first, last, row.PositionOf(i));
            }
        }

        public T Copy<T>(T original, int index)
            where T : Component
        {
            var copy = UnityEngine.Object.Instantiate(original, original.transform.parent);
            copy.name = $"{original.name} (player {index + 1})";
            return copy;
        }
    }
}
