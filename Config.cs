using System;
using System.Collections.Generic;
using System.Linq;

namespace palworldsoftware2026;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "8np4-35073e";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// rqca-6e0e
