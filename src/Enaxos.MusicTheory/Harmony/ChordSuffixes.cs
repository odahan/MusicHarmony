namespace Enaxos.MusicTheory.Harmony;

/// <summary>
/// Single source of truth for the canonical lead-sheet suffixes and the accepted parse
/// aliases of every standard chord identifier.
/// </summary>
internal static class ChordSuffixes
{
    /// <summary>Maps every standard identifier to its canonical lead-sheet suffix.</summary>
    private static readonly Dictionary<string, string> Canonical = CreateCanonicalMap();

    /// <summary>Maps every accepted parse suffix, including aliases, to a standard identifier.</summary>
    private static readonly Dictionary<string, string> Parsed = CreateParsedMap();

    /// <summary>Gets the canonical suffix for an identifier, or the bracketed identifier when unknown.</summary>
    internal static string CanonicalSuffix(string id) =>
        Canonical.TryGetValue(id, out var suffix) ? suffix : string.Concat("[", id, "]");

    /// <summary>Gets the canonical suffix for an identifier, or null when unknown.</summary>
    internal static string? TryGetCanonicalSuffix(string id) =>
        Canonical.TryGetValue(id, out var suffix) ? suffix : null;

    /// <summary>Maps a parsed suffix, including aliases, to a standard identifier.</summary>
    internal static string? TryGetId(ReadOnlySpan<char> suffix) =>
        Parsed.TryGetValue(suffix.ToString(), out var id) ? id : null;

    private static Dictionary<string, string> CreateCanonicalMap() => new(StringComparer.Ordinal)
    {
        [StandardChords.Major.Id] = "",
        [StandardChords.Minor.Id] = "m",
        [StandardChords.Diminished.Id] = "°",
        [StandardChords.Augmented.Id] = "+",
        [StandardChords.SuspendedSecond.Id] = "sus2",
        [StandardChords.SuspendedFourth.Id] = "sus4",
        [StandardChords.MajorSixth.Id] = "6",
        [StandardChords.MinorSixth.Id] = "m6",
        [StandardChords.DominantSeventh.Id] = "7",
        [StandardChords.MajorSeventh.Id] = "maj7",
        [StandardChords.MinorSeventh.Id] = "m7",
        [StandardChords.HalfDiminishedSeventh.Id] = "ø7",
        [StandardChords.DiminishedSeventh.Id] = "°7",
        [StandardChords.DominantNinth.Id] = "9",
        [StandardChords.MajorNinth.Id] = "maj9",
        [StandardChords.MinorNinth.Id] = "m9",
        [StandardChords.DominantEleventh.Id] = "11",
        [StandardChords.MajorEleventh.Id] = "maj11",
        [StandardChords.MinorEleventh.Id] = "m11",
        [StandardChords.DominantThirteenth.Id] = "13",
        [StandardChords.MajorThirteenth.Id] = "maj13",
        [StandardChords.MinorThirteenth.Id] = "m13",
    };

    private static Dictionary<string, string> CreateParsedMap() => new(StringComparer.Ordinal)
    {
        [""] = StandardChords.Major.Id,
        ["m"] = StandardChords.Minor.Id,
        ["dim"] = StandardChords.Diminished.Id,
        ["°"] = StandardChords.Diminished.Id,
        ["aug"] = StandardChords.Augmented.Id,
        ["+"] = StandardChords.Augmented.Id,
        ["sus2"] = StandardChords.SuspendedSecond.Id,
        ["sus4"] = StandardChords.SuspendedFourth.Id,
        ["sus"] = StandardChords.SuspendedFourth.Id,
        ["6"] = StandardChords.MajorSixth.Id,
        ["m6"] = StandardChords.MinorSixth.Id,
        ["7"] = StandardChords.DominantSeventh.Id,
        ["maj7"] = StandardChords.MajorSeventh.Id,
        ["m7"] = StandardChords.MinorSeventh.Id,
        ["ø7"] = StandardChords.HalfDiminishedSeventh.Id,
        ["m7b5"] = StandardChords.HalfDiminishedSeventh.Id,
        ["°7"] = StandardChords.DiminishedSeventh.Id,
        ["dim7"] = StandardChords.DiminishedSeventh.Id,
        ["9"] = StandardChords.DominantNinth.Id,
        ["maj9"] = StandardChords.MajorNinth.Id,
        ["m9"] = StandardChords.MinorNinth.Id,
        ["11"] = StandardChords.DominantEleventh.Id,
        ["maj11"] = StandardChords.MajorEleventh.Id,
        ["m11"] = StandardChords.MinorEleventh.Id,
        ["13"] = StandardChords.DominantThirteenth.Id,
        ["maj13"] = StandardChords.MajorThirteenth.Id,
        ["m13"] = StandardChords.MinorThirteenth.Id,
    };
}
