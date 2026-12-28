namespace Enaxos.MusicTheory.Presentation;

/// <summary>Specifies the language of a harmonic explanation.</summary>
public enum ExplanationLanguage
{
    /// <summary>Uses English sentences and harmonic vocabulary.</summary>
    English,
    /// <summary>Uses French sentences and harmonic vocabulary.</summary>
    French,
}

/// <summary>Specifies how notes, chord roots, and key tonics are written.</summary>
public enum NoteNaming
{
    /// <summary>Uses the note letters C, D, E, F, G, A, and B.</summary>
    LetterNames,
    /// <summary>Uses the fixed-do names Do, Ré, Mi, Fa, Sol, La, and Si.</summary>
    FixedDo,
}

/// <summary>Controls the independent choices for the prose and the note notation of one explanation.</summary>
public sealed record HarmonyExplanationOptions
{
    /// <summary>Gets the explanation language, English by default.</summary>
    public ExplanationLanguage Language { get; init; } = ExplanationLanguage.English;

    /// <summary>Gets the note naming convention, letter names by default.</summary>
    public NoteNaming NoteNaming { get; init; } = NoteNaming.LetterNames;

    /// <summary>Gets the accidental glyph convention.</summary>
    public AccidentalGlyphStyle Accidentals { get; init; } = AccidentalGlyphStyle.Unicode;
}
