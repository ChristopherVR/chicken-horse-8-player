using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace MorePlayers.Core.Settings
{
    /// <summary>A text file with "name = value" lines. Written with the defaults when it does not exist.</summary>
    public sealed class SettingsFile : IModSettings
    {
        private const char Separator = '=';
        private const string Comment = "# ";

        private readonly string path;
        private readonly IModLog log;

        public SettingsFile(string path, IModLog log)
        {
            this.path = path;
            this.log = log;
            MaxPlayers = Read();
        }

        public int MaxPlayers { get; }

        private int Read()
        {
            try
            {
                if (!File.Exists(path))
                {
                    File.WriteAllLines(path, new[] { Comment + MaxPlayersSetting.Description, $"{MaxPlayersSetting.Key} {Separator} {MaxPlayersSetting.Default}" });
                    return MaxPlayersSetting.Default;
                }

                return Allowed(ValueOf(MaxPlayersSetting.Key));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                log.Error($"Could not use {path}, so the default of {MaxPlayersSetting.Default} applies. {e.Message}");
                return MaxPlayersSetting.Default;
            }
        }

        private string ValueOf(string key) => File.ReadLines(path)
            .Select(line => line.Split(new[] { Separator }, 2))
            .Where(parts => parts.Length == 2 && parts[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
            .Select(parts => parts[1].Trim())
            .LastOrDefault();

        private int Allowed(string text)
        {
            var isNumber = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number);
            var allowed = isNumber ? Math.Min(Math.Max(number, PlayerLimit.Vanilla), PlayerLimit.Highest) : MaxPlayersSetting.Default;
            if (!isNumber || allowed != number)
            {
                log.Error($"{MaxPlayersSetting.Key} is '{text}' in {path}, which is not allowed. Using {allowed}.");
            }

            return allowed;
        }
    }
}
