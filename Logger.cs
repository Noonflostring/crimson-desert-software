using System;
using System.Collections.Generic;
using System.Linq;

namespace crimsondesertsoftware;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "sr87-07d25b";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// fh3a-63f7
