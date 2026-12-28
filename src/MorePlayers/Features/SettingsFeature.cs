using System;
using System.Linq;
using MorePlayers.Core;
using MorePlayers.Hooks;
using UnityEngine;

namespace MorePlayers.Features
{
    /// <summary>Sets the limit and the player colours in the settings that most of the game reads.</summary>
    public sealed class SettingsFeature : IFeature
    {
        private readonly Color orange = new Color(1.00f, 0.55f, 0.10f);
        private readonly Color purple = new Color(0.70f, 0.35f, 0.95f);
        private readonly Color turquoise = new Color(0.20f, 0.90f, 0.85f);
        private readonly Color pink = new Color(1.00f, 0.50f, 0.75f);

        private readonly PlayerLimit limit;
        private GameSettings changed;

        public SettingsFeature(PlayerLimit limit) => this.limit = limit;

        public void Install(IGameHooks hooks) =>
            hooks.Around(GameMethod.Named(nameof(GameSettings), nameof(GameSettings.GetInstance)), new Func<Func<GameSettings>, GameSettings>(GetInstance));

        private GameSettings GetInstance(Func<GameSettings> original)
        {
            // The game calls this all the time, so only compare references.
            var settings = original();
            if (!ReferenceEquals(settings, changed))
            {
                changed = settings;
                settings.MaxPlayers = limit.Max;
                settings.PlayerColors = settings.PlayerColors.Concat(new[] { orange, purple, turquoise, pink }).Take(limit.Max).ToArray();
            }

            return settings;
        }
    }
}
