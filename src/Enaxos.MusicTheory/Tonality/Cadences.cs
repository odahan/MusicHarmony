using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Identifies the harmonic pattern at a phrase ending.</summary>
public enum CadenceKind
{
    /// <summary>Dominant to tonic with insufficient voice information for a finer classification.</summary>
    Authentic,
    /// <summary>Root-position dominant and tonic with the tonic as the final soprano pitch.</summary>
    PerfectAuthentic,
    /// <summary>Dominant to tonic with a known inversion or a non-tonic final soprano pitch.</summary>
    ImperfectAuthentic,
    /// <summary>A phrase ending on the dominant.</summary>
    Half,
    /// <summary>Dominant to the chord on scale degree six.</summary>
    Deceptive,
    /// <summary>Subdominant to tonic.</summary>
    Plagal,
}

/// <summary>Describes a cadence pattern, its context, and its location.</summary>
/// <param name="Kind">The identified pattern.</param>
/// <param name="Key">The key used for the interpretation.</param>
/// <param name="StartIndex">The zero-based index of the first chord.</param>
/// <param name="EndIndex">The zero-based index of the final chord.</param>
/// <param name="IsPhraseEnding">Whether a phrase end was explicitly supplied.</param>
/// <param name="From">The first chord, with any observed outer voices.</param>
/// <param name="To">The final chord, with any observed outer voices.</param>
public sealed record CadenceMatch(
    CadenceKind Kind, MusicalKey Key, int StartIndex, int EndIndex, bool IsPhraseEnding,
    HarmonicChord From, HarmonicChord To)
{
    /// <summary>Gets an optional preparatory chord supplied for a suggested cadence.</summary>
    public Chord? Preparation { get; init; }

    /// <summary>Gets the root degree of the first chord relative to the key tonic's major scale.</summary>
    public FormulaDegree FromDegree => Modulations.DegreeFor(Key.Tonic, From.Chord.Root);

    /// <summary>Gets the root degree of the final chord relative to the key tonic's major scale.</summary>
    public FormulaDegree ToDegree => Modulations.DegreeFor(Key.Tonic, To.Chord.Root);
}

/// <summary>Recognizes and constructs common major and minor tonal cadences.</summary>
public static class Cadences
{
    /// <summary>Finds cadence patterns in adjacent chords, or only at supplied zero-based phrase ends.</summary>
    public static IReadOnlyList<CadenceMatch> Analyze(
        MusicalKey key, IReadOnlyList<HarmonicChord> progression, IEnumerable<int>? phraseEnds = null)
    {
        ArgumentNullException.ThrowIfNull(progression);
        var endings = phraseEnds?.ToHashSet();
        if (endings?.Any(index => index < 0 || index >= progression.Count) == true)
            throw new ArgumentOutOfRangeException(nameof(phraseEnds));

        var result = new List<CadenceMatch>();
        for (var index = 1; index < progression.Count; index++)
        {
            if (endings is not null && !endings.Contains(index))
                continue;

            var from = progression[index - 1];
            var to = progression[index];
            if (Classify(key, from, to) is { } kind)
                result.Add(new CadenceMatch(kind, key, index - 1, index, endings is not null, from, to));
        }

        return result.AsReadOnly();
    }

    /// <summary>Constructs cadence realizations with an optional preparatory chord and final outer voices.</summary>
    public static IReadOnlyList<CadenceMatch> Suggest(
        MusicalKey key, CadenceKind kind, Chord? startingChord = null,
        Note? finalSoprano = null, Note? finalBass = null)
    {
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if (finalSoprano is { } high && finalBass is { } low && low.AbsoluteSemitone > high.AbsoluteSemitone)
            return [];

        var scale = TonalHarmony.ScaleFor(key);
        var degreeChords = ScaleHarmony.GetDiatonicTriads(scale);
        var tonic = TonalHarmony.Tonic(key);
        var dominant = TonalHarmony.Dominant(key.Tonic, seventh: true);
        var fromChord = kind switch
        {
            CadenceKind.Half => startingChord ?? degreeChords[1].Chord,
            CadenceKind.Plagal => degreeChords[3].Chord,
            _ => dominant,
        };
        var toChord = kind switch
        {
            CadenceKind.Half => TonalHarmony.Dominant(key.Tonic, seventh: false),
            CadenceKind.Deceptive => degreeChords[5].Chord,
            _ => tonic,
        };
        if ((finalSoprano is { } top && !toChord.Pitches.Contains(top.Pitch)) ||
            (finalBass is { } bottom && !toChord.Pitches.Contains(bottom.Pitch)))
            return [];

        Chord? preparation = null;
        if (startingChord is not null)
        {
            if (TonalHarmony.SameChord(startingChord, fromChord) ||
                (TonalHarmony.IsDominant(startingChord, key.Tonic) && TonalHarmony.IsDominant(fromChord, key.Tonic)) ||
                (kind == CadenceKind.Plagal && Classify(key, new HarmonicChord(startingChord), new HarmonicChord(toChord)) == kind))
                fromChord = startingChord;
            else
                preparation = startingChord;
        }

        Note? fromBass = null;
        if (kind is CadenceKind.PerfectAuthentic or CadenceKind.ImperfectAuthentic)
        {
            fromBass = new Note(fromChord.Root, 3);
            if (finalBass is null)
            {
                var bassOctave = finalSoprano is { } knownTop ? knownTop.Octave - 1 : 3;
                finalBass = new Note(toChord.Root, bassOctave);
            }
            finalSoprano ??= new Note(kind == CadenceKind.PerfectAuthentic ? toChord.Root : toChord.Pitches[1],
                finalBass.Value.Octave + 1);
        }

        if (finalBass is { } filledLow && finalSoprano is { } filledHigh &&
            filledLow.AbsoluteSemitone > filledHigh.AbsoluteSemitone)
            return [];

        var from = new HarmonicChord(fromChord, fromBass);
        var to = new HarmonicChord(toChord, finalBass, finalSoprano);
        var classified = Classify(key, from, to);
        if (classified is null || (classified != kind && kind != CadenceKind.Authentic))
            return [];

        var startIndex = preparation is null ? 0 : 1;
        return TonalHarmony.ReadOnly([new CadenceMatch(classified.Value, key, startIndex, startIndex + 1, true, from, to)
        {
            Preparation = preparation,
        }]);
    }

    private static CadenceKind? Classify(MusicalKey key, HarmonicChord from, HarmonicChord to)
    {
        if (TonalHarmony.IsDominant(from.Chord, key.Tonic))
        {
            if (TonalHarmony.IsTonic(to.Chord, key))
                return ClassifyAuthentic(from, to);

            var sixth = ScaleHarmony.GetDiatonicTriads(TonalHarmony.ScaleFor(key))[5].Chord;
            if (sixth.Root == to.Chord.Root && sixth.Pitches.All(to.Chord.Pitches.Contains))
                return CadenceKind.Deceptive;
        }

        if (!TonalHarmony.IsDominant(from.Chord, key.Tonic) && TonalHarmony.IsDominant(to.Chord, key.Tonic))
            return CadenceKind.Half;

        var fourth = TonalHarmony.ScaleFor(key).Degree(4);
        if (TonalHarmony.IsTonic(to.Chord, key) && from.Chord.Root == fourth &&
            TonalHarmony.HasDegree(from.Chord, 5, 0) &&
            (TonalHarmony.HasDegree(from.Chord, 3, 0) || TonalHarmony.HasDegree(from.Chord, 3, -1)))
            return CadenceKind.Plagal;

        return null;
    }

    private static CadenceKind ClassifyAuthentic(HarmonicChord from, HarmonicChord to)
    {
        var fromRoot = from.Bass?.Pitch == from.Chord.Root;
        var toRoot = to.Bass?.Pitch == to.Chord.Root;
        var tonicOnTop = to.Soprano?.Pitch == to.Chord.Root;
        if (fromRoot && toRoot && tonicOnTop)
            return CadenceKind.PerfectAuthentic;
        if ((from.Bass.HasValue && !fromRoot) || (to.Bass.HasValue && !toRoot) ||
            (to.Soprano.HasValue && !tonicOnTop))
            return CadenceKind.ImperfectAuthentic;

        return CadenceKind.Authentic;
    }
}
