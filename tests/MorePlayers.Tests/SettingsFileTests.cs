using System;
using System.Collections.Generic;
using System.IO;
using MorePlayers.Core;
using MorePlayers.Core.Settings;
using Xunit;

namespace MorePlayers.Tests
{
    public sealed class SettingsFileTests : IDisposable
    {
        private readonly string folder = Directory.CreateTempSubdirectory().FullName;
        private readonly ListLog log = new ListLog();

        private string FilePath => Path.Combine(folder, "settings.cfg");

        public void Dispose() => Directory.Delete(folder, true);

        [Fact]
        public void A_missing_file_is_written_and_can_be_read_back()
        {
            Assert.Equal(MaxPlayersSetting.Default, Read());
            Assert.True(File.Exists(FilePath));
            Assert.Equal(MaxPlayersSetting.Default, Read());
            Assert.Empty(log.Errors);
        }

        [Theory]
        [InlineData("MaxPlayers = 6", 6)]
        [InlineData("maxplayers=4", 4)]
        [InlineData("# MaxPlayers = 5\n[General]\n  MaxPlayers =  7  ", 7)]
        public void An_allowed_value_is_used(string text, int expected)
        {
            File.WriteAllText(FilePath, text);
            Assert.Equal(expected, Read());
            Assert.Empty(log.Errors);
        }

        [Theory]
        [InlineData("MaxPlayers = 99", PlayerLimit.Highest)]
        [InlineData("MaxPlayers = 1", PlayerLimit.Vanilla)]
        [InlineData("MaxPlayers = many", MaxPlayersSetting.Default)]
        [InlineData("", MaxPlayersSetting.Default)]
        public void Any_other_value_is_corrected_and_reported(string text, int expected)
        {
            File.WriteAllText(FilePath, text);
            Assert.Equal(expected, Read());
            Assert.Single(log.Errors);
        }

        [Fact]
        public void A_file_that_cannot_be_used_does_not_stop_the_mod()
        {
            Directory.CreateDirectory(FilePath);
            Assert.Equal(MaxPlayersSetting.Default, Read());
            Assert.Single(log.Errors);
        }

        private int Read() => new SettingsFile(FilePath, log).MaxPlayers;

        private sealed class ListLog : IModLog
        {
            public List<string> Errors { get; } = new List<string>();

            public void Info(string message)
            {
            }

            public void Error(string message) => Errors.Add(message);
        }
    }
}
