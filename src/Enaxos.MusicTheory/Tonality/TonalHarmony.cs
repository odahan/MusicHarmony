using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Intervals;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Shares the spelling and harmonic rules of the tonal analyses.</summary>
internal static class TonalHarmony
{
    internal static Scale ScaleFor(MusicalKey key) => Scale.Create(
        key.Tonic, key.Mode == KeyMode.Major ? StandardScales.Major : StandardScales.NaturalMinor);

    internal static Chord Tonic(MusicalKey key) => Chord.Create(
        key.Tonic, key.Mode == KeyMode.Major ? StandardChords.Major : StandardChords.Minor);

    internal static Chord Dominant(SpelledPitch tonic, bool seventh) => Chord.Create(
        Transposition.Transpose(tonic, CommonIntervals.PerfectFifth),
        seventh ? StandardChords.DominantSeventh : StandardChords.Major);

    internal static bool IsDominant(Chord chord, SpelledPitch tonic) =>
        chord.Root == Transposition.Transpose(tonic, CommonIntervals.PerfectFifth) &&
        HasDegree(chord, 3, 0) && HasDegree(chord, 5, 0) &&
        (!chord.Definition.Degrees.Any(degree => degree.Number == 7) || HasDegree(chord, 7, -1));

    internal static bool HasDegree(Chord chord, int degree, int alteration) =>
        chord.Definition.Degrees.Contains(new FormulaDegree(degree, alteration));

    internal static bool SameChord(Chord left, Chord right) =>
        left.Root == right.Root && left.Pitches.ToHashSet().SetEquals(right.Pitches);

    internal static bool IsContained(Chord chord, Scale scale) => chord.Pitches.All(scale.Pitches.Contains);

    internal static bool IsTonic(Chord chord, MusicalKey key) =>
        chord.Root == key.Tonic && HasDegree(chord, 5, 0) &&
        HasDegree(chord, 3, key.Mode == KeyMode.Major ? 0 : -1);

    internal static int DegreeOf(Scale scale, SpelledPitch pitch)
    {
        for (var index = 0; index < scale.Pitches.Count; index++)
        {
            if (scale.Pitches[index] == pitch)
                return scale.Definition.Degrees[index].Number;
        }

        return 0;
    }

    internal static IReadOnlyList<ScaleChord> DegreeChords(Scale scale, bool sevenths)
    {
        if (scale.Pitches.Count != 7 || !scale.Definition.Degrees.Select(degree => degree.Number)
            .SequenceEqual(Enumerable.Range(1, 7)))
            throw new ArgumentException("Degree harmony requires a seven-degree scale.", nameof(scale));

        return sevenths ? ScaleHarmony.GetDiatonicSevenths(scale) : ScaleHarmony.GetDiatonicTriads(scale);
    }

    internal static IReadOnlyList<Chord> AvailableChords(Scale scale, bool sevenths)
    {
        if (scale.Definition.Degrees.Select(degree => degree.Number).SequenceEqual(Enumerable.Range(1, 7)))
            return DegreeChords(scale, sevenths).Select(degree => degree.Chord).ToArray();

        var catalog = StandardChords.All.Where(chord => chord.Degrees.Count == (sevenths ? 4 : 3) &&
            chord.Degrees.Any(degree => degree.Number == 3) &&
            (!sevenths || chord.Degrees.Any(degree => degree.Number == 7)));
        return ScaleHarmony.GetContainedChords(scale, catalog).Where(chord => IsContained(chord, scale)).ToArray();
    }

    internal static IReadOnlyList<T> ReadOnly<T>(IEnumerable<T> values) => Array.AsReadOnly(values.ToArray());
}
