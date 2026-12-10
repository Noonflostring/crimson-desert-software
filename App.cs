using System;
using System.Collections.Generic;
using System.Linq;

namespace crimsondesertsoftware;

public static class BuildInfo
{
    public const string Version = "sr87-07d25b";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// w75r-bd9a
