using Enaxos.MusicTheory.Analysis;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Pairs a chord interpretation with any observed outer voices.</summary>
public sealed class HarmonicChord
{
    /// <summary>Creates a harmonic observation from an identified chord and optional outer voices.</summary>
    public HarmonicChord(Chord chord, Note? bass = null, Note? soprano = null)
    {
        ArgumentNullException.ThrowIfNull(chord);
        if (bass is { } low && soprano is { } high && low.AbsoluteSemitone > high.AbsoluteSemitone)
            throw new ArgumentException("The bass must not be above the soprano.", nameof(bass));

        Chord = chord;
        Bass = bass;
        Soprano = soprano;
    }

    /// <summary>Gets the identified chord.</summary>
    public Chord Chord { get; }

    /// <summary>Gets the observed bass, when available.</summary>
    public Note? Bass { get; }

    /// <summary>Gets the observed soprano, when available.</summary>
    public Note? Soprano { get; }

    /// <summary>Parses an invariant chord symbol, without assuming its voicing.</summary>
    public static HarmonicChord Parse(string text)
    {
        var symbol = ChordSymbol.Parse(text);
        var definition = StandardChords.All.Single(chord => chord.Id == symbol.DefinitionId);
        return new HarmonicChord(Chord.Create(symbol.Root, definition));
    }

    /// <summary>Uses the lowest and highest notes of an explicit realization.</summary>
    public static HarmonicChord FromRealization(ChordRealization realization)
    {
        ArgumentNullException.ThrowIfNull(realization);
        return new HarmonicChord(realization.CurrentChord, realization.Bass, realization.Notes[^1]);
    }

    /// <summary>Returns exact chord interpretations of an unordered pitch collection.</summary>
    public static IReadOnlyList<HarmonicChord> RecognizePitches(IEnumerable<SpelledPitch> pitches)
    {
        ArgumentNullException.ThrowIfNull(pitches);
        var observed = pitches.Distinct().OrderBy(pitch => pitch.PitchClass.Value).ThenBy(pitch => pitch.Letter)
            .ThenBy(pitch => pitch.Accidental.Semitones).ToArray();
        var interpretations = ChordRecognizer.Recognize(observed.Select(pitch => new Note(pitch, 0)),
                new ChordRecognitionOptions { MaximumResults = int.MaxValue })
            .Where(candidate => candidate.MissingPitches.Count == 0)
            .OrderByDescending(candidate => candidate.Chord.Pitches.Count(observed.Contains))
            .ThenBy(candidate => candidate.Chord.Root.PitchClass.Value)
            .ThenBy(candidate => candidate.Chord.Definition.Id, StringComparer.Ordinal)
            .Select(candidate => new HarmonicChord(candidate.Chord)).ToArray();
        return Array.AsReadOnly(interpretations);
    }

    /// <summary>Returns ranked chord interpretations of absolute notes, retaining their outer voices.</summary>
    public static IReadOnlyList<HarmonicChord> RecognizeNotes(IEnumerable<Note> notes, ChordRecognitionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(notes);
        var ordered = notes.OrderBy(note => note.AbsoluteSemitone).ToArray();
        return Array.AsReadOnly(ChordRecognizer.Recognize(ordered, options)
            .Select(candidate => new HarmonicChord(candidate.Chord, ordered[0], ordered[^1])).ToArray());
    }
}
