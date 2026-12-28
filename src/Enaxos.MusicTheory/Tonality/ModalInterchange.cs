using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Describes the notes associated with a degree that differs between parallel scales.</summary>
/// <param name="Degree">The one-based written degree.</param>
/// <param name="HomePitches">The home scale's spellings for that degree.</param>
/// <param name="ParallelPitches">The parallel scale's spellings for that degree.</param>
public sealed record ParallelDegreeChange(
    int Degree, IReadOnlyList<SpelledPitch> HomePitches, IReadOnlyList<SpelledPitch> ParallelPitches);

/// <summary>Compares two collections sharing the same written tonic.</summary>
/// <param name="Home">The original scale.</param>
/// <param name="Parallel">The scale with the same tonic.</param>
/// <param name="CommonNotes">The shared written pitches.</param>
/// <param name="ChangedDegrees">The added, removed, or altered scale degrees.</param>
public sealed record ParallelScaleComparison(
    Scale Home, Scale Parallel, IReadOnlyList<SpelledPitch> CommonNotes, IReadOnlyList<ParallelDegreeChange> ChangedDegrees);

/// <summary>Describes a possible chromatic line through a borrowed chord tone.</summary>
/// <param name="Previous">The pitch in the previous chord.</param>
/// <param name="Borrowed">The borrowed chord tone a semitone away.</param>
/// <param name="Next">The continuation in the same direction, when available.</param>
public sealed record BorrowedNoteMotion(SpelledPitch Previous, SpelledPitch Borrowed, SpelledPitch? Next);

/// <summary>Explains a chord borrowed from a particular parallel mode.</summary>
/// <param name="Chord">The borrowed chord.</param>
/// <param name="SourceMode">The parallel mode supplying the chord.</param>
/// <param name="Degree">The root degree relative to the tonic's major scale.</param>
/// <param name="ForeignNotes">The chord tones absent from the home scale.</param>
/// <param name="ChromaticLines">The semitone motions made possible by neighboring chords.</param>
public sealed record BorrowedChord(
    Chord Chord, Scale SourceMode, FormulaDegree Degree,
    IReadOnlyList<SpelledPitch> ForeignNotes, IReadOnlyList<BorrowedNoteMotion> ChromaticLines);

/// <summary>Compares parallel scales and finds chords supplied by their alternate modal collections.</summary>
public static class ModalInterchange
{
    private static readonly ScaleDefinition[] MajorModes =
    [
        StandardScales.Ionian, StandardScales.Dorian, StandardScales.Phrygian, StandardScales.Lydian,
        StandardScales.Mixolydian, StandardScales.Aeolian, StandardScales.Locrian,
    ];

    /// <summary>Compares written scale degrees on the same tonic, including added or missing degrees.</summary>
    public static ParallelScaleComparison Compare(Scale home, Scale parallel)
    {
        ValidateTonic(home, parallel);
        var from = ByDegree(home);
        var to = ByDegree(parallel);
        var changes = new List<ParallelDegreeChange>();
        foreach (var degree in from.Keys.Union(to.Keys).Order())
        {
            var homePitches = from.GetValueOrDefault(degree) ?? [];
            var parallelPitches = to.GetValueOrDefault(degree) ?? [];
            if (!homePitches.ToHashSet().SetEquals(parallelPitches))
                changes.Add(new ParallelDegreeChange(degree, Array.AsReadOnly(homePitches), Array.AsReadOnly(parallelPitches)));
        }

        return new ParallelScaleComparison(home, parallel,
            TonalHarmony.ReadOnly(home.Pitches.Intersect(parallel.Pitches)), changes.AsReadOnly());
    }

    /// <summary>Proposes borrowed chords using the seven parallel modes of the major collection by default.</summary>
    public static IReadOnlyList<BorrowedChord> Suggest(
        Scale home, IEnumerable<Scale>? from = null, bool sevenths = false, Chord? previous = null,
        Chord? next = null, SpelledPitch? melody = null)
    {
        ArgumentNullException.ThrowIfNull(home);
        var modes = from ?? MajorModes.Select(definition => Scale.Create(home.Tonic, definition));
        var suggestions = new List<BorrowedChord>();
        var major = Scale.Create(home.Tonic, StandardScales.Major);
        foreach (var mode in modes)
        {
            ValidateTonic(home, mode);
            foreach (var candidate in TonalHarmony.DegreeChords(mode, sevenths))
            {
                var chord = candidate.Chord;
                var foreign = chord.Pitches.Except(home.Pitches).ToArray();
                if (foreign.Length == 0 || (melody is { } pitch && !chord.Pitches.Contains(pitch)))
                    continue;

                var reference = major.Degree(candidate.Degree.Value);
                var alteration = chord.Root.Accidental.Semitones - reference.Accidental.Semitones;
                var degree = new FormulaDegree(candidate.Degree.Value, alteration);
                suggestions.Add(new BorrowedChord(chord, mode, degree, Array.AsReadOnly(foreign),
                    TonalHarmony.ReadOnly(ChromaticLines(foreign, previous, next))));
            }
        }

        return TonalHarmony.ReadOnly(suggestions.OrderByDescending(candidate =>
            candidate.ChromaticLines.Count(line => line.Next.HasValue))
            .ThenByDescending(candidate => candidate.ChromaticLines.Count)
            .ThenByDescending(candidate =>
                (previous?.Pitches.Intersect(candidate.Chord.Pitches).Count() ?? 0) +
                (next?.Pitches.Intersect(candidate.Chord.Pitches).Count() ?? 0))
            .ThenBy(candidate => candidate.ForeignNotes.Count));
    }

    /// <summary>Finds the parallel modes whose stacked triads or sevenths explain an observed chord.</summary>
    public static IReadOnlyList<BorrowedChord> Analyze(
        Scale home, Chord chord, IEnumerable<Scale>? from = null, Chord? previous = null, Chord? next = null)
    {
        ArgumentNullException.ThrowIfNull(chord);
        return TonalHarmony.ReadOnly(Suggest(home, from, chord.Pitches.Count == 4, previous, next)
            .Where(candidate => TonalHarmony.SameChord(candidate.Chord, chord)));
    }

    private static Dictionary<int, SpelledPitch[]> ByDegree(Scale scale) => scale.Definition.Degrees
        .Zip(scale.Pitches).GroupBy(pair => pair.First.Number)
        .ToDictionary(group => group.Key, group => group.Select(pair => pair.Second).ToArray());

    private static IEnumerable<BorrowedNoteMotion> ChromaticLines(
        IEnumerable<SpelledPitch> foreign, Chord? previous, Chord? next)
    {
        if (previous is null)
            yield break;

        foreach (var borrowed in foreign)
        foreach (var before in previous.Pitches)
        {
            var direction = before.PitchClass.DistanceUpTo(borrowed.PitchClass);
            if (direction is not (1 or 11))
                continue;

            var continuations = next?.Pitches.Where(pitch =>
                borrowed.PitchClass.DistanceUpTo(pitch.PitchClass) == direction).ToArray() ?? [];
            if (continuations.Length == 0)
                yield return new BorrowedNoteMotion(before, borrowed, null);
            foreach (var continuation in continuations)
                yield return new BorrowedNoteMotion(before, borrowed, continuation);
        }
    }

    private static void ValidateTonic(Scale home, Scale parallel)
    {
        ArgumentNullException.ThrowIfNull(home);
        ArgumentNullException.ThrowIfNull(parallel);
        if (home.Tonic != parallel.Tonic)
            throw new ArgumentException("Parallel scales must have the same written tonic.", nameof(parallel));
    }
}
