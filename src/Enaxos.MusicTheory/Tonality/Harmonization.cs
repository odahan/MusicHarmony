using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Represents a melodic pitch with optional relative duration or emphasis.</summary>
public readonly record struct MelodyNote
{
    /// <summary>Creates a note with a written pitch, relative weight, and accent.</summary>
    public MelodyNote(SpelledPitch pitch, double weight = 1, bool isAccented = true)
    {
        Pitch = pitch;
        Weight = weight;
        IsAccented = isAccented;
    }

    /// <summary>Uses the written pitch of a note whose octave is known.</summary>
    public MelodyNote(Note note, double weight = 1, bool isAccented = true) : this(note.Pitch, weight, isAccented)
    {
        AbsoluteNote = note;
    }

    /// <summary>Gets the written melodic pitch.</summary>
    public SpelledPitch Pitch { get; }

    /// <summary>Gets the positive relative duration or analytical weight.</summary>
    public double Weight { get; }

    /// <summary>Gets whether the pitch is metrically accented.</summary>
    public bool IsAccented { get; }

    /// <summary>Gets the original note when an octave was supplied.</summary>
    public Note? AbsoluteNote { get; }
}

/// <summary>Identifies a chord's broad tonal role in a major or minor key.</summary>
public enum HarmonicRole
{
    /// <summary>Tonic or a chord from the tonic family.</summary>
    Tonic,
    /// <summary>A chord typically used to prepare the dominant.</summary>
    Predominant,
    /// <summary>Dominant or leading-tone harmony.</summary>
    Dominant,
    /// <summary>A role that depends on a broader context.</summary>
    Other,
}

/// <summary>Classifies a melody note in a proposed harmonization.</summary>
public enum MelodyFitKind
{
    /// <summary>The melody pitch is part of the chord.</summary>
    ChordTone,
    /// <summary>An unaccented note between two chord tones in stepwise motion.</summary>
    PassingTone,
    /// <summary>An accented note approached by leap and resolved by step in the opposite direction.</summary>
    Appoggiatura,
    /// <summary>A repeated or held pitch resolving down by step to a chord tone.</summary>
    Suspension,
}

/// <summary>Explains the role of one melodic pitch over a candidate chord.</summary>
/// <param name="Note">The written melody note and its emphasis.</param>
/// <param name="Kind">Its interpretation over the candidate chord.</param>
/// <param name="ChordDegree">The chord formula degree for chord tones, including extensions.</param>
public sealed record MelodyFit(MelodyNote Note, MelodyFitKind Kind, FormulaDegree? ChordDegree);

/// <summary>Describes a possible chord for a particular melodic slot.</summary>
/// <param name="Chord">The suggested chord.</param>
/// <param name="Degree">The chord root relative to the tonic's major scale.</param>
/// <param name="Role">The chord's plausible tonal role.</param>
/// <param name="Melody">The interpretation of each melody note.</param>
/// <param name="Score">The relative ranking score.</param>
/// <param name="RequiredBass">The original bass note when the bass is preserved and known.</param>
/// <param name="BorrowedFrom">The mode supplying an optional borrowed chord.</param>
public sealed record HarmonizationCandidate(
    Chord Chord, FormulaDegree Degree, HarmonicRole Role, IReadOnlyList<MelodyFit> Melody, double Score,
    Note? RequiredBass, Scale? BorrowedFrom);

/// <summary>Controls the palette and preservation rules of a tonal harmonization.</summary>
public sealed record HarmonizationOptions
{
    /// <summary>Gets whether to include diatonic seventh chords in the palette.</summary>
    public bool IncludeSevenths { get; init; } = true;

    /// <summary>Gets whether to include chords borrowed from the parallel major or natural minor.</summary>
    public bool IncludeBorrowedChords { get; init; }

    /// <summary>Gets whether to consider stepwise non-chord tones supported by the melody.</summary>
    public bool AllowNonChordTones { get; init; } = true;

    /// <summary>Gets whether known original bass notes must remain available as bass notes.</summary>
    public bool PreserveBass { get; init; }

    /// <summary>Gets whether replacements must retain the broad harmonic role of the original chord.</summary>
    public bool PreserveFunction { get; init; }

    /// <summary>Gets whether to keep the chord pairs of recognized cadences at explicit phrase ends.</summary>
    public bool PreserveCadences { get; init; }

    /// <summary>Gets the maximum number of candidates or progressions, from 1 to 50.</summary>
    public int MaximumResults { get; init; } = 8;
}

/// <summary>Describes a ranked chord sequence for a melody or reharmonization.</summary>
/// <param name="Chords">The chosen chord and melodic interpretation at each slot.</param>
/// <param name="Score">The relative fit of the complete sequence.</param>
public sealed record HarmonizationPath(IReadOnlyList<HarmonizationCandidate> Chords, double Score);

/// <summary>Suggests tonal harmonies for notes or progressions using a spelled major or minor collection.</summary>
public static class Harmonization
{
    /// <summary>Suggests chords for one melodic pitch and optional neighboring chords.</summary>
    public static IReadOnlyList<HarmonizationCandidate> Suggest(
        MusicalKey key, SpelledPitch melody, Chord? previous = null, Chord? next = null,
        HarmonizationOptions? options = null) =>
        Suggest(key, [new MelodyNote(melody)], previous, next, options);

    /// <summary>Suggests chords for one absolutely placed melody note.</summary>
    public static IReadOnlyList<HarmonizationCandidate> Suggest(
        MusicalKey key, Note melody, Chord? previous = null, Chord? next = null,
        HarmonizationOptions? options = null) =>
        Suggest(key, [new MelodyNote(melody)], previous, next, options);

    /// <summary>Suggests chords for the ordered notes of one harmonic slot.</summary>
    public static IReadOnlyList<HarmonizationCandidate> Suggest(
        MusicalKey key, IReadOnlyList<MelodyNote> melody, Chord? previous = null, Chord? next = null,
        HarmonizationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(melody);
        options ??= new HarmonizationOptions();
        Validate(options, melody);
        var candidates = Select(key, Palette(key, options), melody, null, null, null, options);
        return TonalHarmony.ReadOnly(candidates.Select(candidate => candidate with
        {
            Score = candidate.Score + (previous is null ? 0 : Transition(Role(key, previous), candidate.Role))
                + (next is null ? 0 : Transition(candidate.Role, Role(key, next))),
        }).OrderByDescending(candidate => candidate.Score).Take(options.MaximumResults));
    }

    /// <summary>Suggests chords for one pitch using a precise scale or mode as the harmonic collection.</summary>
    public static IReadOnlyList<HarmonizationCandidate> Suggest(
        Scale scale, SpelledPitch melody, HarmonizationOptions? options = null) =>
        Suggest(scale, [new MelodyNote(melody)], options);

    /// <summary>Suggests harmonies from a precise scale for the ordered notes of one harmonic slot.</summary>
    public static IReadOnlyList<HarmonizationCandidate> Suggest(
        Scale scale, IReadOnlyList<MelodyNote> melody, HarmonizationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(scale);
        ArgumentNullException.ThrowIfNull(melody);
        options ??= new HarmonizationOptions();
        Validate(options, melody);

        var major = TonalHarmony.ScaleFor(MusicalKey.Major(scale.Tonic));
        var minor = TonalHarmony.ScaleFor(MusicalKey.Minor(scale.Tonic));
        var isMajor = scale.Pitches.SequenceEqual(major.Pitches);
        var isMinor = scale.Pitches.SequenceEqual(minor.Pitches) ||
            scale.Pitches.SequenceEqual(Scale.Create(scale.Tonic, StandardScales.HarmonicMinor).Pitches) ||
            scale.Pitches.SequenceEqual(Scale.Create(scale.Tonic, StandardScales.MelodicMinorAscending).Pitches);
        var key = isMinor ? MusicalKey.Minor(scale.Tonic) : MusicalKey.Major(scale.Tonic);
        return TonalHarmony.ReadOnly(Select(key, CollectionPalette(scale, options), melody, null, null, null, options,
                useTonalRoles: isMajor || isMinor)
            .OrderByDescending(candidate => candidate.Score).Take(options.MaximumResults));
    }

    /// <summary>
    /// Ranks sequences for one set of melodic notes per harmonic slot, an existing chord sequence, or both.
    /// Supplied chord and phrase indices are zero-based.
    /// </summary>
    public static IReadOnlyList<HarmonizationPath> SuggestProgressions(
        MusicalKey key, IReadOnlyList<IReadOnlyList<MelodyNote>>? melody = null,
        IReadOnlyList<HarmonicChord>? original = null, IEnumerable<int>? fixedChords = null,
        IEnumerable<int>? phraseEnds = null, HarmonizationOptions? options = null)
    {
        options ??= new HarmonizationOptions();
        var length = melody?.Count ?? original?.Count ?? 0;
        if (melody is not null && original is not null && melody.Count != original.Count)
            throw new ArgumentException("Supply one melody slot per original chord.", nameof(melody));

        var fixedIndices = ValidateIndices(fixedChords, length, nameof(fixedChords));
        var endings = ValidateIndices(phraseEnds, length, nameof(phraseEnds));
        if (original is null && fixedIndices.Count > 0)
            throw new ArgumentException("Fixed chord indices require an original progression.", nameof(fixedChords));
        if (original is not null && options.PreserveCadences && endings.Count > 0)
        {
            foreach (var cadence in Cadences.Analyze(key, original, endings))
            {
                fixedIndices.Add(cadence.StartIndex);
                fixedIndices.Add(cadence.EndIndex);
            }
        }

        Validate(options, melody?.SelectMany(slot => slot) ?? []);
        if (length == 0)
            return [];

        var palette = Palette(key, options);
        IReadOnlyList<HarmonizationPath> paths = [new HarmonizationPath([], 0)];
        for (var index = 0; index < length; index++)
        {
            var slot = melody?[index] ?? [];
            var before = index > 0 && melody?[index - 1].Count > 0 ? melody[index - 1][^1] : (MelodyNote?)null;
            var after = index + 1 < length && melody?[index + 1].Count > 0 ? melody[index + 1][0] : (MelodyNote?)null;
            var chord = original?[index];
            var available = fixedIndices.Contains(index) ? [(chord!.Chord, (Scale?)null)] : palette;
            if (chord is not null && !fixedIndices.Contains(index))
                available = available.Append((chord.Chord, null)).DistinctBy(item => item.Item1).ToArray();

            var candidates = Select(key, available, slot, before, after, chord, options);
            var nextPaths = new List<HarmonizationPath>();
            foreach (var candidate in candidates)
            {
                var previous = paths.Select(path => (Path: path, Score: path.Score + candidate.Score +
                    (path.Chords.Count == 0 ? 0 : Transition(path.Chords[^1].Role, candidate.Role)) +
                    (endings.Contains(index) && TonalHarmony.IsTonic(candidate.Chord, key) ? 2 : 0)))
                    .OrderByDescending(item => item.Score).Take(options.MaximumResults);
                foreach (var item in previous)
                    nextPaths.Add(new HarmonizationPath(
                        TonalHarmony.ReadOnly(item.Path.Chords.Append(candidate)), item.Score));
            }

            paths = nextPaths;
        }

        return TonalHarmony.ReadOnly(paths.OrderByDescending(path => path.Score).Take(options.MaximumResults));
    }

    private static IReadOnlyList<(Chord Chord, Scale? Mode)> CollectionPalette(Scale scale, HarmonizationOptions options)
    {
        var chords = TonalHarmony.AvailableChords(scale, false).Select(chord => (Chord: chord, Mode: (Scale?)null)).ToList();
        if (options.IncludeSevenths)
            chords.AddRange(TonalHarmony.AvailableChords(scale, true).Select(chord => (chord, (Scale?)null)));

        if (options.IncludeBorrowedChords)
        {
            chords.AddRange(ModalInterchange.Suggest(scale).Select(chord => (chord.Chord, (Scale?)chord.SourceMode)));
            if (options.IncludeSevenths)
                chords.AddRange(ModalInterchange.Suggest(scale, sevenths: true)
                    .Select(chord => (chord.Chord, (Scale?)chord.SourceMode)));
        }

        return chords.DistinctBy(item => item.Chord).ToArray();
    }

    private static IReadOnlyList<(Chord Chord, Scale? Mode)> Palette(MusicalKey key, HarmonizationOptions options)
    {
        var scale = TonalHarmony.ScaleFor(key);
        var chords = CollectionPalette(scale, options with { IncludeBorrowedChords = false }).ToList();
        chords.Add((TonalHarmony.Dominant(key.Tonic, false), null));
        if (options.IncludeSevenths)
            chords.Add((TonalHarmony.Dominant(key.Tonic, true), null));

        if (options.IncludeBorrowedChords)
        {
            var parallel = TonalHarmony.ScaleFor(KeyRelationships.ParallelOf(key));
            chords.AddRange(ModalInterchange.Suggest(scale, [parallel]).Select(chord => (chord.Chord, (Scale?)chord.SourceMode)));
            if (options.IncludeSevenths)
                chords.AddRange(ModalInterchange.Suggest(scale, [parallel], sevenths: true)
                    .Select(chord => (chord.Chord, (Scale?)chord.SourceMode)));
        }

        return chords.DistinctBy(item => item.Chord).ToArray();
    }

    private static IEnumerable<HarmonizationCandidate> Select(
        MusicalKey key, IEnumerable<(Chord Chord, Scale? Mode)> palette, IReadOnlyList<MelodyNote> melody,
        MelodyNote? before, MelodyNote? after, HarmonicChord? original, HarmonizationOptions options, bool useTonalRoles = true)
    {
        var bass = options.PreserveBass ? original?.Bass : null;
        var weight = melody.Count > 0 ? melody.Max(note => note.Weight) : 1;
        foreach (var (chord, mode) in palette)
        {
            var role = useTonalRoles ? Role(key, chord) : HarmonicRole.Other;
            if ((bass is { } note && !chord.Pitches.Contains(note.Pitch)) ||
                (options.PreserveFunction && original is not null && role != Role(key, original.Chord)))
                continue;

            var fits = new List<MelodyFit>();
            for (var index = 0; index < melody.Count; index++)
            {
                var preceding = index > 0 ? melody[index - 1] : before;
                var succeeding = index + 1 < melody.Count ? melody[index + 1] : after;
                var fit = Fit(chord, melody[index], preceding, succeeding, options.AllowNonChordTones);
                if (fit is null)
                    break;
                fits.Add(fit);
            }

            if (fits.Count != melody.Count)
                continue;

            var score = fits.Sum(fit => (fit.Note.Weight / weight) *
                (fit.Kind == MelodyFitKind.ChordTone ? (fit.Note.IsAccented ? 4 : 3) : 1));
            if (mode is not null)
                score -= 0.5;
            yield return new HarmonizationCandidate(chord, Modulations.DegreeFor(key.Tonic, chord.Root),
                role, fits.AsReadOnly(), score, bass, mode);
        }
    }

    private static MelodyFit? Fit(Chord chord, MelodyNote note, MelodyNote? before, MelodyNote? after, bool allowNonChord)
    {
        foreach (var (pitch, degree) in chord.Pitches.Zip(chord.Definition.Degrees))
        {
            if (pitch == note.Pitch)
                return new MelodyFit(note, MelodyFitKind.ChordTone, degree);
        }

        if (!allowNonChord || before is not { } previous || after is not { } next || !chord.Pitches.Contains(next.Pitch))
            return null;

        var stepOut = StepDirection(note, next);
        if (stepOut == 0)
            return null;
        if (stepOut < 0 && previous.Pitch == note.Pitch &&
            (previous.AbsoluteNote is not { } held || note.AbsoluteNote is not { } current || held.IsEnharmonicWith(current)))
            return new MelodyFit(note, MelodyFitKind.Suspension, null);

        var stepIn = StepDirection(previous, note);
        if (!note.IsAccented && stepIn == stepOut && chord.Pitches.Contains(previous.Pitch))
            return new MelodyFit(note, MelodyFitKind.PassingTone, null);

        var upwardDistance = previous.Pitch.PitchClass.DistanceUpTo(note.Pitch.PitchClass);
        var leapsOpposite = previous.AbsoluteNote is { } approach && note.AbsoluteNote is { } dissonance
            ? ((long)dissonance.AbsoluteSemitone - approach.AbsoluteSemitone) * stepOut <= -3
            : stepOut < 0 ? upwardDistance is >= 3 and <= 6 : upwardDistance is >= 6 and <= 9;
        if (note.IsAccented && stepIn == 0 && leapsOpposite)
            return new MelodyFit(note, MelodyFitKind.Appoggiatura, null);

        return null;
    }

    private static int StepDirection(MelodyNote from, MelodyNote to)
    {
        var letters = ((int)to.Pitch.Letter - (int)from.Pitch.Letter + 7) % 7;
        var distance = from.Pitch.PitchClass.DistanceUpTo(to.Pitch.PitchClass);
        var direction = (letters, distance) switch
        {
            (1, 1 or 2) => 1,
            (6, 10 or 11) => -1,
            _ => 0,
        };
        if (from.AbsoluteNote is not { } low || to.AbsoluteNote is not { } high)
            return direction;

        var motion = (long)high.AbsoluteSemitone - low.AbsoluteSemitone;
        return Math.Abs(motion) <= 2 && Math.Sign(motion) == direction ? direction : 0;
    }

    private static HarmonicRole Role(MusicalKey key, Chord chord)
    {
        var degree = Modulations.DegreeFor(key.Tonic, chord.Root).Number;
        if (TonalHarmony.IsDominant(chord, key.Tonic) ||
            (chord.Root == SecondaryDominants.LeadingToneOf(key.Tonic) && TonalHarmony.HasDegree(chord, 5, -1)))
            return HarmonicRole.Dominant;
        return degree switch
        {
            1 or 3 or 6 => HarmonicRole.Tonic,
            2 or 4 => HarmonicRole.Predominant,
            _ => HarmonicRole.Other,
        };
    }

    private static int Transition(HarmonicRole from, HarmonicRole to) => (from, to) switch
    {
        (HarmonicRole.Dominant, HarmonicRole.Tonic) => 4,
        (HarmonicRole.Predominant, HarmonicRole.Dominant) => 3,
        (HarmonicRole.Tonic, HarmonicRole.Predominant) => 2,
        (HarmonicRole.Tonic, HarmonicRole.Dominant) => 1,
        (HarmonicRole.Dominant, HarmonicRole.Predominant) => -2,
        _ => 0,
    };

    private static void Validate(HarmonizationOptions options, IEnumerable<MelodyNote> notes)
    {
        if (options.MaximumResults is < 1 or > 50)
            throw new ArgumentOutOfRangeException(nameof(options));
        if (notes.Any(note => !double.IsFinite(note.Weight) || note.Weight <= 0))
            throw new ArgumentException("Melodic weights must be positive and finite.", nameof(notes));
    }

    private static HashSet<int> ValidateIndices(IEnumerable<int>? indices, int length, string parameter)
    {
        var set = indices?.ToHashSet() ?? [];
        if (set.Any(index => index < 0 || index >= length))
            throw new ArgumentOutOfRangeException(parameter);
        return set;
    }
}
