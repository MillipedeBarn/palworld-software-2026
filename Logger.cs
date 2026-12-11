using System;
using System.Collections.Generic;
using System.Linq;

namespace palworldsoftware2026;

public static class BuildInfo
{
    public const string Version = "8np4-35073e";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// xt9g-abd4
