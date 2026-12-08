using System;
using System.Collections.Generic;
using System.Linq;

namespace modfivem2026;

public static class BuildInfo
{
    public const string Version = "st63-13fb22";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// pqvm-50a8
