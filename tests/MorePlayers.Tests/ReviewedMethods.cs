using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MorePlayers.Tests;

/// <summary>Reads ReviewedMethods.txt.</summary>
internal sealed class ReviewedMethods : IEnumerable<string>
{
    private const char Comment = '#';

    private readonly string[] names = File.ReadLines(Path.Combine(AppContext.BaseDirectory, $"{nameof(ReviewedMethods)}.txt"))
        .Where(line => line.Length > 0 && line[0] != Comment)
        .ToArray();

    public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)names).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
