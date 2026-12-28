using System;
using System.IO;
using MorePlayers.Core;

namespace MorePlayers.Standalone
{
    /// <summary>A new text file for every start of the game. Works before Unity does.</summary>
    public sealed class FileLog : IModLog
    {
        private readonly string path;

        public FileLog(string path)
        {
            this.path = path;
            Write(() => File.WriteAllText(path, $"{ModInfo.Name} {ModInfo.Version}{Environment.NewLine}"));
        }

        public void Info(string message) => Append(message);

        public void Error(string message) => Append($"ERROR: {message}");

        private void Append(string line) => Write(() => File.AppendAllText(path, line + Environment.NewLine));

        private static void Write(Action write)
        {
            try
            {
                write();
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // A log that cannot be written is no reason to stop the mod or the game.
            }
        }
    }
}
