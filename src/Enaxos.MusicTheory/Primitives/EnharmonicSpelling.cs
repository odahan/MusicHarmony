namespace Enaxos.MusicTheory.Primitives;

/// <summary>Maps normalized pitch classes to deterministic conventional spellings.</summary>
internal static class EnharmonicSpelling
{
    /// <summary>Returns the canonical spelling selected by the requested accidental preference.</summary>
    internal static SpelledPitch For(PitchClass pitchClass, EnharmonicPreference preference)
    {
        if (!Enum.IsDefined(preference))
        {
            throw new ArgumentOutOfRangeException(nameof(preference));
        }

        return (preference == EnharmonicPreference.PreferFlats ? Flats : Sharps)[pitchClass.Value];
    }

    // The natural notes are shared by both tables. FewestAccidentals intentionally
    // falls back to the sharp table for the enharmonic ties on black keys.
    private static readonly SpelledPitch[] Sharps =
    [
        new(NoteLetter.C, Accidental.Natural),
        new(NoteLetter.C, Accidental.Sharp),
        new(NoteLetter.D, Accidental.Natural),
        new(NoteLetter.D, Accidental.Sharp),
        new(NoteLetter.E, Accidental.Natural),
        new(NoteLetter.F, Accidental.Natural),
        new(NoteLetter.F, Accidental.Sharp),
        new(NoteLetter.G, Accidental.Natural),
        new(NoteLetter.G, Accidental.Sharp),
        new(NoteLetter.A, Accidental.Natural),
        new(NoteLetter.A, Accidental.Sharp),
        new(NoteLetter.B, Accidental.Natural),
    ];

    private static readonly SpelledPitch[] Flats =
    [
        Sharps[0], new(NoteLetter.D, Accidental.Flat), Sharps[2],
        new(NoteLetter.E, Accidental.Flat), Sharps[4], Sharps[5],
        new(NoteLetter.G, Accidental.Flat), Sharps[7],
        new(NoteLetter.A, Accidental.Flat), Sharps[9],
        new(NoteLetter.B, Accidental.Flat), Sharps[11],
    ];
}
