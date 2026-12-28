using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Intervals;
using Enaxos.MusicTheory.Primitives;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Describes an applied dominant and its diatonic target.</summary>
/// <param name="Key">The home key.</param>
/// <param name="Dominant">The applied dominant chord.</param>
/// <param name="Target">The expected target, or the observed chord if it resolves.</param>
/// <param name="TargetDegree">The scale degree of the target in the home key.</param>
/// <param name="LeadingTone">The raised or diatonic third of the applied dominant.</param>
/// <param name="Index">The zero-based position of the dominant, when it was analyzed.</param>
/// <param name="ResolvesToTarget">Whether the next chord realizes the expected target.</param>
/// <param name="ReturnsToHome">Whether a home dominant and tonic immediately follow the target.</param>
public sealed record SecondaryDominantMatch(
    MusicalKey Key, Chord Dominant, Chord Target, ScaleDegreeNumber TargetDegree, SpelledPitch LeadingTone,
    int? Index, bool ResolvesToTarget, bool ReturnsToHome);

/// <summary>Analyzes and proposes dominants of diatonic major and minor chords.</summary>
public static class SecondaryDominants
{
    /// <summary>Finds applied dominants and reports whether their expected targets follow.</summary>
    public static IReadOnlyList<SecondaryDominantMatch> Analyze(
        MusicalKey key, IReadOnlyList<HarmonicChord> progression)
    {
        ArgumentNullException.ThrowIfNull(progression);
        var scale = TonalHarmony.ScaleFor(key);
        var targets = Targets(key);
        var result = new List<SecondaryDominantMatch>();
        for (var index = 0; index < progression.Count; index++)
        {
            var chord = progression[index].Chord;
            foreach (var target in targets)
            {
                if (!TonalHarmony.IsDominant(chord, target.Chord.Root))
                    continue;

                var next = index + 1 < progression.Count ? progression[index + 1].Chord : null;
                var resolved = next is not null && MatchesTarget(next, target.Chord);
                if (TonalHarmony.IsContained(chord, scale) && (!resolved || !TonalHarmony.HasDegree(chord, 7, -1)))
                    continue;

                var returns = resolved && index + 3 < progression.Count &&
                    TonalHarmony.IsDominant(progression[index + 2].Chord, key.Tonic) &&
                    TonalHarmony.IsTonic(progression[index + 3].Chord, key);
                result.Add(new SecondaryDominantMatch(key, chord, resolved ? next! : target.Chord,
                    target.Degree, LeadingToneOf(target.Chord.Root), index, resolved, returns));
            }
        }

        return result.AsReadOnly();
    }

    /// <summary>Analyzes a single chord with an optional observed successor.</summary>
    public static IReadOnlyList<SecondaryDominantMatch> Analyze(MusicalKey key, Chord chord, Chord? next = null) =>
        TonalHarmony.ReadOnly(Analyze(key, next is null
            ? [new HarmonicChord(chord)]
            : [new HarmonicChord(chord), new HarmonicChord(next)]).Where(match => match.Index == 0));

    /// <summary>Proposes an applied dominant for an eligible diatonic target degree.</summary>
    public static SecondaryDominantMatch? Suggest(MusicalKey key, ScaleDegreeNumber target, bool seventh = true)
    {
        var candidate = Targets(key).FirstOrDefault(chord => chord.Degree == target);
        return candidate is null ? null : Suggest(key, candidate.Chord, seventh);
    }

    /// <summary>Proposes an applied dominant for an eligible diatonic target chord.</summary>
    public static SecondaryDominantMatch? Suggest(MusicalKey key, Chord target, bool seventh = true)
    {
        ArgumentNullException.ThrowIfNull(target);
        var candidate = Targets(key).FirstOrDefault(chord => MatchesTarget(target, chord.Chord));
        if (candidate is null)
            return null;

        var dominant = TonalHarmony.Dominant(target.Root, seventh);
        return new SecondaryDominantMatch(key, dominant, target, candidate.Degree,
            LeadingToneOf(target.Root), null, false, false);
    }

    private static IReadOnlyList<ScaleChord> Targets(MusicalKey key) => ScaleHarmony
        .GetDiatonicTriads(TonalHarmony.ScaleFor(key))
        .Where(chord => chord.Degree.Value != 1 &&
            chord.Quality is HarmonicChordQuality.Major or HarmonicChordQuality.Minor).ToArray();

    private static bool MatchesTarget(Chord actual, Chord expected) =>
        actual.Root == expected.Root && expected.Pitches.All(actual.Pitches.Contains);

    internal static SpelledPitch LeadingToneOf(SpelledPitch tonic) =>
        Transposition.Transpose(tonic, CommonIntervals.MinorSecond, IntervalDirection.Descending);
}
