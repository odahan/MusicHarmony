using Enaxos.MusicTheory.Circle;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Identifies a tonal clue found in a progression.</summary>
public enum TonalEvidenceKind
{
    /// <summary>A chord belonging to the natural key collection.</summary>
    DiatonicChord,
    /// <summary>A tonic chord with the expected major or minor quality.</summary>
    TonicChord,
    /// <summary>A chord with the major dominant's function and spelling.</summary>
    DominantChord,
    /// <summary>A dominant followed by the tonic.</summary>
    AuthenticArrival,
    /// <summary>A tonic arrival at a declared phrase end.</summary>
    PhraseEnding,
    /// <summary>A chord outside the natural collection and outside the primary dominant function.</summary>
    ChromaticChord,
    /// <summary>An applied dominant that resolves to a chord of the current key.</summary>
    AppliedDominant,
}

/// <summary>Associates a clue with a chord in the original progression.</summary>
/// <param name="Index">The zero-based position of the chord.</param>
/// <param name="Kind">The evidence category.</param>
/// <param name="Chord">The observed chord.</param>
/// <param name="LeadingTone">The note supporting a dominant or dominant-to-tonic reading, when applicable.</param>
public sealed record TonalChordEvidence(int Index, TonalEvidenceKind Kind, Chord Chord, SpelledPitch? LeadingTone = null);

/// <summary>Describes a tonal interpretation and the clues used to rank it.</summary>
/// <param name="Key">The candidate key.</param>
/// <param name="Score">The relative evidence score for this region.</param>
/// <param name="Evidence">The evidence in original progression order.</param>
public sealed record TonalCenterCandidate(MusicalKey Key, int Score, IReadOnlyList<TonalChordEvidence> Evidence)
{
    /// <summary>Gets whether the candidate matches the supplied key signature.</summary>
    public bool MatchesKeySignature { get; init; }
}

/// <summary>Describes the possible center of a consecutive passage.</summary>
/// <param name="StartIndex">The zero-based index of the first chord.</param>
/// <param name="EndIndex">The inclusive, zero-based index of the final chord.</param>
/// <param name="Candidates">The ranked tonal interpretations.</param>
/// <param name="Pivot">A common chord near the boundary with the previous region, when found.</param>
/// <param name="Tonicizations">Resolved applied dominants within the region's strongest reading.</param>
/// <param name="IsAmbiguous">Whether the evidence is close or the passage offers only a brief, unconfirmed arrival.</param>
public sealed record TonalRegion(
    int StartIndex, int EndIndex, IReadOnlyList<TonalCenterCandidate> Candidates,
    ModulationPivot? Pivot, IReadOnlyList<SecondaryDominantMatch> Tonicizations, bool IsAmbiguous);

/// <summary>Reports how well a key explains pitches or an ordered melody.</summary>
/// <param name="Key">The candidate key.</param>
/// <param name="Score">The relative evidence score, not a probability.</param>
/// <param name="CompatiblePitches">The observed pitches explained by the key.</param>
/// <param name="OutsidePitches">The observed pitches outside the interpreted collection.</param>
/// <param name="HasLeadingToneArrival">Whether an ordered melody ends with a raised or diatonic leading tone resolving to the tonic.</param>
public sealed record MelodicKeyCandidate(
    MusicalKey Key, double Score, IReadOnlyList<SpelledPitch> CompatiblePitches,
    IReadOnlyList<SpelledPitch> OutsidePitches, bool HasLeadingToneArrival)
{
    /// <summary>Gets whether the candidate matches the supplied key signature.</summary>
    public bool MatchesKeySignature { get; init; }
}

/// <summary>Ranks major and minor tonal centers using collections, cadences, and phrase boundaries.</summary>
public static class TonalCenters
{
    private static readonly CircleKeyPair[] StandardKeyPairs =
        CircleOfFifths.Standard.Segments.SelectMany(segment => segment.Spellings).ToArray();

    private static readonly MusicalKey[] StandardKeys = StandardKeyPairs.SelectMany(pair => new[] { pair.Major, pair.RelativeMinor })
        .Distinct().ToArray();

    /// <summary>Ranks centers for each explicit phrase, or uses strong arrivals to propose phrase boundaries.</summary>
    public static IReadOnlyList<TonalRegion> Analyze(
        IReadOnlyList<HarmonicChord> progression, IEnumerable<int>? phraseEnds = null,
        MusicalKey? startingKey = null, int maximumCandidates = 3, KeySignature? signature = null)
    {
        ArgumentNullException.ThrowIfNull(progression);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumCandidates, 1);
        var knownEndings = phraseEnds?.ToHashSet();
        if (knownEndings?.Any(index => index < 0 || index >= progression.Count) == true)
            throw new ArgumentOutOfRangeException(nameof(phraseEnds));
        if (progression.Count == 0)
            return [];

        var signatureKeys = KeysWithSignature(signature);
        var keys = StandardKeys.Concat(progression.SelectMany(chord => KeysFor(chord.Chord.Root)));
        if (startingKey is { } initial)
            keys = keys.Prepend(initial);
        var scales = keys.Distinct().Select(key => (Key: key, Scale: TonalHarmony.ScaleFor(key))).ToArray();
        var endings = (knownEndings ?? InferBoundaries(progression).ToHashSet()).Append(progression.Count - 1)
            .Distinct().Order();
        var regions = new List<TonalRegion>();
        MusicalKey? previousKey = null;
        var start = 0;
        foreach (var end in endings)
        {
            var hint = previousKey ?? startingKey;
            var confirmedEnding = knownEndings?.Contains(end) == true;
            var ranking = scales.Select(candidate => Rank(
                progression, start, end, candidate.Key, candidate.Scale, confirmedEnding, hint, signatureKeys.Contains(candidate.Key)))
                .OrderByDescending(candidate => candidate.Score)
                .ThenBy(candidate => candidate.Key.Mode).ThenBy(candidate => candidate.Key.Tonic.PitchClass.Value)
                .ThenBy(candidate => Math.Abs((long)candidate.Key.Tonic.Accidental.Semitones)).ToArray();
            var strongest = ranking[0].Key;
            var pivot = previousKey is { } source && source != strongest
                ? FindPivot(progression, start, source, strongest)
                : null;
            var applied = SecondaryDominants.Analyze(strongest, progression.Skip(start).Take(end - start + 1).ToArray())
                .Where(match => match.ResolvesToTarget).Select(match => match with { Index = match.Index + start });
            var briefArrival = !confirmedEnding && end - start <= 2 &&
                ranking[0].Evidence.Count(item => item.Kind == TonalEvidenceKind.AuthenticArrival) == 1;
            var ambiguous = briefArrival || (ranking.Length > 1 && ranking[0].Score - ranking[1].Score <= 2);
            regions.Add(new TonalRegion(start, end, TonalHarmony.ReadOnly(ranking.Take(maximumCandidates)),
                pivot, TonalHarmony.ReadOnly(applied), ambiguous));
            previousKey = strongest;
            start = end + 1;
        }

        return regions.AsReadOnly();
    }

    /// <summary>Ranks compatible keys from an unordered pitch collection.</summary>
    public static IReadOnlyList<MelodicKeyCandidate> FindCompatibleKeys(
        IEnumerable<SpelledPitch> pitches, int maximumCandidates = 6, KeySignature? signature = null)
    {
        ArgumentNullException.ThrowIfNull(pitches);
        return RankMelody(pitches.Distinct().Select(pitch => new MelodyNote(pitch)).ToArray(), false, maximumCandidates, signature);
    }

    /// <summary>Ranks keys from weighted melodic notes and an optional phrase-ending inference.</summary>
    public static IReadOnlyList<MelodicKeyCandidate> AnalyzeMelody(
        IReadOnlyList<MelodyNote> melody, bool endsPhrase = true, int maximumCandidates = 6, KeySignature? signature = null) =>
        RankMelody(melody, endsPhrase, maximumCandidates, signature);

    private static TonalCenterCandidate Rank(
        IReadOnlyList<HarmonicChord> progression, int start, int end, MusicalKey key, Scale scale,
        bool endsPhrase, MusicalKey? hint, bool matchesSignature)
    {
        var score = (hint == key ? 2 : 0) + (matchesSignature ? 2 : 0);
        var evidence = new List<TonalChordEvidence>();
        for (var index = start; index <= end; index++)
        {
            var chord = progression[index].Chord;
            if (TonalHarmony.IsTonic(chord, key))
            {
                Add(TonalEvidenceKind.TonicChord, 4);
                if (index > 0 && TonalHarmony.IsDominant(progression[index - 1].Chord, key.Tonic))
                    Add(TonalEvidenceKind.AuthenticArrival, 8, SecondaryDominants.LeadingToneOf(key.Tonic));
                if (index == end && endsPhrase)
                    Add(TonalEvidenceKind.PhraseEnding, 5);
            }
            else if (TonalHarmony.IsDominant(chord, key.Tonic))
                Add(TonalEvidenceKind.DominantChord, 3, SecondaryDominants.LeadingToneOf(key.Tonic));
            else if (TonalHarmony.IsContained(chord, scale))
                Add(TonalEvidenceKind.DiatonicChord, 2);
            else if (index < end && SecondaryDominants.Analyze(key, chord, progression[index + 1].Chord)
                .FirstOrDefault(match => match.ResolvesToTarget) is { } applied)
                Add(TonalEvidenceKind.AppliedDominant, 1, applied.LeadingTone);
            else
                Add(TonalEvidenceKind.ChromaticChord, -2);

            void Add(TonalEvidenceKind kind, int weight, SpelledPitch? leading = null)
            {
                score += weight;
                evidence.Add(new TonalChordEvidence(index, kind, chord, leading));
            }
        }

        return new TonalCenterCandidate(key, score, evidence.AsReadOnly()) { MatchesKeySignature = matchesSignature };
    }

    private static IEnumerable<int> InferBoundaries(IReadOnlyList<HarmonicChord> progression)
    {
        for (var index = 1; index < progression.Count - 1; index++)
        {
            var from = progression[index - 1].Chord;
            var to = progression[index].Chord;
            if (!TonalHarmony.HasDegree(from, 7, -1) || !TonalHarmony.IsDominant(from, to.Root) ||
                !KeysFor(to.Root).Any(key => TonalHarmony.IsTonic(to, key)))
                continue;

            var next = progression[index + 1].Chord;
            if (index + 2 < progression.Count && next.Root == to.Root &&
                TonalHarmony.IsDominant(next, progression[index + 2].Chord.Root))
                continue;

            yield return index;
        }
    }

    private static ModulationPivot? FindPivot(
        IReadOnlyList<HarmonicChord> progression, int start, MusicalKey previous, MusicalKey current)
    {
        var from = TonalHarmony.ScaleFor(previous);
        var to = TonalHarmony.ScaleFor(current);
        for (var index = start; index >= Math.Max(0, start - 1); index--)
        {
            var chord = progression[index].Chord;
            if (TonalHarmony.IsContained(chord, from) && TonalHarmony.IsContained(chord, to))
                return new ModulationPivot(chord, Modulations.DegreeFor(from.Tonic, chord.Root),
                    Modulations.DegreeFor(to.Tonic, chord.Root), Index: index);
        }

        return null;
    }

    private static MusicalKey[] KeysFor(SpelledPitch tonic) => [MusicalKey.Major(tonic), MusicalKey.Minor(tonic)];

    private static HashSet<MusicalKey> KeysWithSignature(KeySignature? signature) => signature is null
        ? []
        : StandardKeyPairs.Where(pair => pair.Signature.Equals(signature))
            .SelectMany(pair => new[] { pair.Major, pair.RelativeMinor }).ToHashSet();

    private static IReadOnlyList<MelodicKeyCandidate> RankMelody(
        IReadOnlyList<MelodyNote> melody, bool endsPhrase, int maximumCandidates, KeySignature? signature)
    {
        ArgumentNullException.ThrowIfNull(melody);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumCandidates, 1);
        if (melody.Count == 0)
            return [];
        if (melody.Any(note => !double.IsFinite(note.Weight) || note.Weight <= 0))
            throw new ArgumentException("Melodic weights must be positive and finite.", nameof(melody));

        var keys = StandardKeys.Concat(melody.SelectMany(note => KeysFor(note.Pitch))).Distinct();
        var signatureKeys = KeysWithSignature(signature);
        var maximumWeight = melody.Max(note => note.Weight);
        var pitches = melody.Select(note => note.Pitch).Distinct().ToArray();
        var ranked = keys.Select(key =>
        {
            var scale = TonalHarmony.ScaleFor(key);
            var leadingTone = SecondaryDominants.LeadingToneOf(key.Tonic);
            var hasArrival = endsPhrase && melody.Count > 1 &&
                melody[^2].Pitch == leadingTone && melody[^1].Pitch == key.Tonic &&
                (melody[^2].AbsoluteNote is not { } leading || melody[^1].AbsoluteNote is not { } final ||
                    (long)final.AbsoluteSemitone - leading.AbsoluteSemitone == 1);
            var matched = pitches.Where(pitch => scale.Pitches.Contains(pitch) || (hasArrival && pitch == leadingTone)).ToHashSet();
            var matchesSignature = signatureKeys.Contains(key);
            var score = melody.Sum(note => (note.Weight / maximumWeight) *
                (note.IsAccented ? 1 : 0.75) * (matched.Contains(note.Pitch) ? 1 : -2));
            if (matchesSignature)
                score += 2;
            if (endsPhrase && melody[^1].Pitch == key.Tonic)
                score += hasArrival ? 4 : 1;
            return new MelodicKeyCandidate(key, score, TonalHarmony.ReadOnly(pitches.Where(matched.Contains)),
                TonalHarmony.ReadOnly(pitches.Where(pitch => !matched.Contains(pitch))), hasArrival)
            {
                MatchesKeySignature = matchesSignature,
            };
        });

        return TonalHarmony.ReadOnly(ranked.OrderByDescending(candidate => candidate.Score)
            .ThenBy(candidate => Math.Abs((long)candidate.Key.Tonic.Accidental.Semitones)).Take(maximumCandidates));
    }
}
