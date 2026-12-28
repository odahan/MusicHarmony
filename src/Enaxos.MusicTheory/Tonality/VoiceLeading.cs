using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Identifies the harmonic reason for an expected voice motion.</summary>
public enum ResolutionKind
{
    /// <summary>A leading tone rising to its tonic.</summary>
    LeadingTone,
    /// <summary>A dominant seventh descending by a diatonic step.</summary>
    DominantSeventh,
}

/// <summary>Describes a tonal tendency supported by the source and destination chords.</summary>
/// <param name="From">The pitch that has the tendency.</param>
/// <param name="To">The expected destination pitch.</param>
/// <param name="Kind">The reason for the tendency.</param>
public sealed record TendencyResolution(SpelledPitch From, SpelledPitch To, ResolutionKind Kind);

/// <summary>Describes the absolute movement of one voice.</summary>
/// <param name="From">The source note.</param>
/// <param name="To">The destination note.</param>
public sealed record VoiceMotion(Note From, Note To)
{
    /// <summary>Gets the signed chromatic displacement.</summary>
    public long Semitones => (long)To.AbsoluteSemitone - From.AbsoluteSemitone;
}

/// <summary>Describes the harmonic tendencies of a transition and any observed movements.</summary>
/// <param name="Source">The source chord.</param>
/// <param name="Target">The destination chord.</param>
/// <param name="CommonNotes">The shared written pitches.</param>
/// <param name="Resolutions">The expected tonal resolutions supported by the destination.</param>
/// <param name="Motions">The observed motions, when both voicings are known.</param>
public sealed record VoiceLeadingAnalysis(
    Chord Source, Chord Target, IReadOnlyList<SpelledPitch> CommonNotes,
    IReadOnlyList<TendencyResolution> Resolutions, IReadOnlyList<VoiceMotion> Motions);

/// <summary>Specifies the inclusive absolute range for one voice.</summary>
/// <param name="Lowest">The lowest permitted note.</param>
/// <param name="Highest">The highest permitted note.</param>
public sealed record VoiceRange(Note Lowest, Note Highest);

/// <summary>Constrains how a target chord may be voiced.</summary>
public sealed record VoiceLeadingOptions
{
    /// <summary>Gets a required target bass.</summary>
    public Note? Bass { get; init; }

    /// <summary>Gets a required target soprano.</summary>
    public Note? Soprano { get; init; }

    /// <summary>Gets optional per-voice ranges in ascending voice order.</summary>
    public IReadOnlyList<VoiceRange>? Ranges { get; init; }

    /// <summary>Gets the greatest permitted chromatic displacement per voice, from 0 to 24.</summary>
    public int MaximumSemitoneMotion { get; init; } = 12;

    /// <summary>Gets whether the realization must include all tones of the destination chord.</summary>
    public bool RequireAllChordTones { get; init; } = true;

    /// <summary>Gets whether to exclude parallel perfect fifths and octaves between moving voices.</summary>
    public bool AvoidParallelPerfectIntervals { get; init; }

    /// <summary>Gets the maximum number of realizations to return, from 1 to 100.</summary>
    public int MaximumResults { get; init; } = 5;
}

/// <summary>Describes a concrete destination voicing and its movement cost.</summary>
/// <param name="Realization">The proposed destination voicing.</param>
/// <param name="Analysis">Its harmonic and voice-by-voice analysis.</param>
/// <param name="Cost">Semitone distance with penalties for unresolved tendencies, lower is closer.</param>
public sealed record VoiceLeadingSuggestion(ChordRealization Realization, VoiceLeadingAnalysis Analysis, int Cost);

/// <summary>Analyzes tonal resolutions and finds close, ordered realizations.</summary>
public static class VoiceLeading
{
    /// <summary>Proposes authentic, deceptive, or applied dominant destinations from a source chord.</summary>
    public static IReadOnlyList<VoiceLeadingAnalysis> SuggestResolutions(Chord source, MusicalKey key)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (TonalHarmony.IsDominant(source, key.Tonic))
        {
            var sixth = ScaleHarmony.GetDiatonicTriads(TonalHarmony.ScaleFor(key))[5].Chord;
            return TonalHarmony.ReadOnly(new[] { TonalHarmony.Tonic(key), sixth }.Select(target => Analyze(source, target, key)));
        }

        return TonalHarmony.ReadOnly(SecondaryDominants.Analyze(key, source)
            .Select(match => Analyze(source, match.Target, key)));
    }

    /// <summary>Analyzes two chord spellings for common notes and expected resolutions.</summary>
    public static VoiceLeadingAnalysis Analyze(Chord source, Chord target, MusicalKey? key = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        var tonic = key is { } home && TonalHarmony.IsDominant(source, home.Tonic) ? home.Tonic : target.Root;
        var resolutions = new List<TendencyResolution>();
        if (TonalHarmony.IsDominant(source, tonic))
        {
            if (target.Pitches.Contains(tonic))
                resolutions.Add(new TendencyResolution(SecondaryDominants.LeadingToneOf(tonic), tonic, ResolutionKind.LeadingTone));

            if (TonalHarmony.HasDegree(source, 7, -1))
            {
                var seventh = source.Pitches.Zip(source.Definition.Degrees).First(pair => pair.Second.Number == 7).First;
                var lowerLetter = (NoteLetter)(((int)seventh.Letter + 6) % 7);
                foreach (var pitch in target.Pitches.Where(pitch => pitch.Letter == lowerLetter &&
                    pitch.PitchClass.DistanceUpTo(seventh.PitchClass) is 1 or 2))
                    resolutions.Add(new TendencyResolution(seventh, pitch, ResolutionKind.DominantSeventh));
            }
        }

        return new VoiceLeadingAnalysis(source, target, TonalHarmony.ReadOnly(source.Pitches.Intersect(target.Pitches)),
            resolutions.AsReadOnly(), []);
    }

    /// <summary>Analyzes two voiced chords with the same number of voices.</summary>
    public static VoiceLeadingAnalysis Analyze(ChordRealization source, ChordRealization target, MusicalKey? key = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        if (source.Notes.Count != target.Notes.Count)
            throw new ArgumentException("Both realizations must have the same number of voices.", nameof(target));

        var analysis = Analyze(source.CurrentChord, target.CurrentChord, key);
        return analysis with { Motions = TonalHarmony.ReadOnly(source.Notes.Zip(target.Notes, (from, to) => new VoiceMotion(from, to))) };
    }

    /// <summary>Proposes scored target realizations, preserving the number and order of voices.</summary>
    public static IReadOnlyList<VoiceLeadingSuggestion> Suggest(
        ChordRealization source, Chord target, MusicalKey? key = null, VoiceLeadingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        options ??= new VoiceLeadingOptions();
        Validate(options, source.Notes.Count);
        var analysis = Analyze(source.CurrentChord, target, key);
        var notes = source.Notes;
        var targetPitches = target.Pitches.DistinctBy(pitch => pitch.PitchClass).ToArray();
        if (options.RequireAllChordTones && notes.Count < targetPitches.Length)
            return [];

        var choices = Enumerable.Range(0, notes.Count).Select(index =>
            GetChoices(notes[index], targetPitches, analysis.Resolutions, options, index, notes.Count)).ToArray();
        if (choices.Any(voice => voice.Length == 0))
            return [];

        var uncoveredCost = new int[notes.Count + 1];
        for (var index = notes.Count - 1; index >= 0; index--)
            uncoveredCost[index] = uncoveredCost[index + 1] + choices[index][0].Cost;

        var best = new List<(Note[] Notes, int Cost)>();
        var proposed = new Note[notes.Count];
        var used = new int[targetPitches.Length];
        Visit(0, 0, 0);

        return TonalHarmony.ReadOnly(best.Select(candidate =>
        {
            var realization = ChordRealization.Create(target, candidate.Notes);
            var motions = TonalHarmony.ReadOnly(notes.Zip(realization.Notes, (from, to) => new VoiceMotion(from, to)));
            return new VoiceLeadingSuggestion(realization, analysis with { Motions = motions }, candidate.Cost);
        }));

        void Visit(int index, int cost, int covered)
        {
            if ((options.RequireAllChordTones && targetPitches.Length - covered > notes.Count - index) ||
                (best.Count == options.MaximumResults && cost + uncoveredCost[index] >= best[^1].Cost))
                return;

            if (index == notes.Count)
            {
                var position = best.FindIndex(item => item.Cost > cost);
                best.Insert(position < 0 ? best.Count : position, ((Note[])proposed.Clone(), cost));
                if (best.Count > options.MaximumResults)
                    best.RemoveAt(best.Count - 1);
                return;
            }

            foreach (var choice in choices[index])
            {
                if (index > 0 && proposed[index - 1].AbsoluteSemitone > choice.Note.AbsoluteSemitone)
                    continue;
                if (options.AvoidParallelPerfectIntervals && HasParallel(notes, proposed, index, choice.Note))
                    continue;

                proposed[index] = choice.Note;
                var isNew = used[choice.PitchIndex]++ == 0;
                Visit(index + 1, cost + choice.Cost, covered + (isNew ? 1 : 0));
                used[choice.PitchIndex]--;
            }
        }
    }

    private static void Validate(VoiceLeadingOptions options, int voiceCount)
    {
        if (voiceCount is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(voiceCount), "Voicing search supports one to eight voices.");
        if (options.MaximumSemitoneMotion is < 0 or > 24 || options.MaximumResults is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(options));
        if (options.Ranges is { } ranges && (ranges.Count != voiceCount ||
            ranges.Any(range => range.Lowest.AbsoluteSemitone > range.Highest.AbsoluteSemitone)))
            throw new ArgumentException("Supply an ordered range for each voice.", nameof(options));
    }

    private static (Note Note, int PitchIndex, int Cost)[] GetChoices(
        Note source, IReadOnlyList<SpelledPitch> pitches, IReadOnlyList<TendencyResolution> resolutions,
        VoiceLeadingOptions options, int index, int voiceCount)
    {
        var choices = new List<(Note Note, int PitchIndex, int Cost)>();
        var start = (long)source.AbsoluteSemitone - options.MaximumSemitoneMotion;
        var end = (long)source.AbsoluteSemitone + options.MaximumSemitoneMotion;
        if (options.Ranges is { } ranges)
        {
            start = Math.Max(start, ranges[index].Lowest.AbsoluteSemitone);
            end = Math.Min(end, ranges[index].Highest.AbsoluteSemitone);
        }

        var bass = index == 0 ? options.Bass : null;
        var soprano = index == voiceCount - 1 ? options.Soprano : null;
        for (var pitchIndex = 0; pitchIndex < pitches.Count; pitchIndex++)
        {
            var pitch = pitches[pitchIndex];
            var offset = (long)NoteLetterInfo.NaturalSemitone(pitch.Letter) + pitch.Accidental.Semitones;
            for (var absolute = Math.Max(start, int.MinValue); absolute <= Math.Min(end, int.MaxValue); absolute++)
            {
                if ((absolute - offset) % 12 != 0 || (bass is { } low && low.AbsoluteSemitone != absolute) ||
                    (soprano is { } high && high.AbsoluteSemitone != absolute))
                    continue;

                var note = new Note(pitch, (int)((absolute - offset) / 12));
                var motion = (int)(absolute - source.AbsoluteSemitone);
                var penalty = resolutions.Count(resolution => resolution.From == source.Pitch &&
                    !Realizes(resolution, note.Pitch, motion)) * 6;
                choices.Add((note, pitchIndex, Math.Abs(motion) + penalty));
            }
        }

        return choices.OrderBy(choice => choice.Cost).ThenBy(choice => choice.Note.AbsoluteSemitone)
            .ThenBy(choice => choice.PitchIndex).ToArray();
    }

    internal static bool Realizes(TendencyResolution resolution, SpelledPitch to, long motion) =>
        resolution.To == to && (resolution.Kind == ResolutionKind.LeadingTone ? motion == 1 : motion is -1 or -2);

    private static bool HasParallel(IReadOnlyList<Note> source, Note[] proposed, int index, Note candidate)
    {
        var direction = Math.Sign((long)candidate.AbsoluteSemitone - source[index].AbsoluteSemitone);
        if (direction == 0)
            return false;

        for (var lower = 0; lower < index; lower++)
        {
            var lowerDirection = Math.Sign((long)proposed[lower].AbsoluteSemitone - source[lower].AbsoluteSemitone);
            var before = ((long)source[index].AbsoluteSemitone - source[lower].AbsoluteSemitone) % 12;
            var after = ((long)candidate.AbsoluteSemitone - proposed[lower].AbsoluteSemitone) % 12;
            if (lowerDirection == direction && before == after && before is 0 or 7)
                return true;
        }

        return false;
    }
}
