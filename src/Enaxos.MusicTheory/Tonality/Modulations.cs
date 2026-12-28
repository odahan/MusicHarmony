using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

namespace Enaxos.MusicTheory.Tonality;

/// <summary>Specifies the harmonic mechanism used to approach the destination.</summary>
public enum ModulationStrategy
{
    /// <summary>A chord belonging to both original scales.</summary>
    DiatonicPivot,
    /// <summary>A chord borrowed from a mode parallel to the source key, shared with the destination.</summary>
    BorrowedPivot,
    /// <summary>A direct approach through the destination's dominant.</summary>
    DirectDominant,
}

/// <summary>Describes a chord's two readings around a change of tonal center.</summary>
/// <param name="Chord">The shared chord.</param>
/// <param name="SourceDegree">Its root degree relative to the source tonic's major scale.</param>
/// <param name="TargetDegree">Its root degree relative to the target tonic's major scale.</param>
/// <param name="BorrowedFrom">The source's parallel mode when the chord is borrowed.</param>
/// <param name="Index">The zero-based position of the pivot, when it belongs to a progression.</param>
public sealed record ModulationPivot(
    Chord Chord, FormulaDegree SourceDegree, FormulaDegree TargetDegree, Scale? BorrowedFrom = null, int? Index = null);

/// <summary>Describes a possible modulation and the cadence proposed for its arrival.</summary>
/// <param name="From">The starting key.</param>
/// <param name="To">The proposed destination.</param>
/// <param name="Strategy">The transition mechanism.</param>
/// <param name="Progression">The suggested chord sequence.</param>
/// <param name="Pivot">The shared chord, when applicable.</param>
/// <param name="Arrival">The proposed arrival cadence in the destination.</param>
public sealed record ModulationPath(
    MusicalKey From, MusicalKey To, ModulationStrategy Strategy, IReadOnlyList<Chord> Progression,
    ModulationPivot? Pivot, CadenceMatch Arrival);

/// <summary>Finds common chords and proposes routes between tonal centers.</summary>
public static class Modulations
{
    /// <summary>Lists triads or seventh chords shared by two spelled scales.</summary>
    public static IReadOnlyList<ModulationPivot> FindPivots(Scale from, Scale to, bool sevenths = false)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        var target = TonalHarmony.AvailableChords(to, sevenths);
        return TonalHarmony.ReadOnly(TonalHarmony.AvailableChords(from, sevenths)
            .Where(chord => target.Any(candidate => TonalHarmony.SameChord(chord, candidate)))
            .Select(chord => new ModulationPivot(chord, DegreeFor(from.Tonic, chord.Root), DegreeFor(to.Tonic, chord.Root))));
    }

    /// <summary>
    /// Suggests routes with a requested arrival cadence. The chord budget includes the supplied starting chord.
    /// </summary>
    public static IReadOnlyList<ModulationPath> Suggest(
        MusicalKey from, MusicalKey to, ModulationStrategy strategy = ModulationStrategy.DiatonicPivot,
        Chord? startingChord = null, int maxChords = 4, SpelledPitch? heldPitch = null,
        CadenceKind arrival = CadenceKind.Authentic, bool sevenths = false)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxChords, 2);
        if (!Enum.IsDefined(strategy))
            throw new ArgumentOutOfRangeException(nameof(strategy));
        if (!Enum.IsDefined(arrival) || arrival is CadenceKind.Half or CadenceKind.Deceptive)
            throw new ArgumentOutOfRangeException(nameof(arrival), "A modulation arrival must end on the target tonic.");
        if (from == to)
            return [];

        var cadence = Cadences.Suggest(to, arrival).Single();
        if (strategy == ModulationStrategy.DirectDominant && arrival == CadenceKind.Plagal)
            return [];

        var source = TonalHarmony.ScaleFor(from);
        var target = TonalHarmony.ScaleFor(to);
        IEnumerable<ModulationPivot?> pivots;
        if (strategy == ModulationStrategy.DirectDominant)
            pivots = new ModulationPivot?[] { null };
        else if (strategy == ModulationStrategy.DiatonicPivot)
            pivots = FindPivots(source, target, sevenths);
        else
        {
            var targetChords = TonalHarmony.AvailableChords(target, sevenths);
            pivots = ModalInterchange.Suggest(source, sevenths: sevenths)
                .Where(chord => targetChords.Any(available => TonalHarmony.SameChord(chord.Chord, available)))
                .Select(chord => new ModulationPivot(chord.Chord, chord.Degree,
                    DegreeFor(target.Tonic, chord.Chord.Root), chord.SourceMode));
        }
        var paths = new List<ModulationPath>();
        foreach (var pivot in pivots.OrderBy(pivot => PivotPreference(pivot?.TargetDegree.Number)))
        {
            var progression = new List<Chord>(4);
            Append(progression, startingChord);
            Append(progression, pivot?.Chord);
            var locatedPivot = pivot is null ? null : pivot with { Index = progression.Count - 1 };
            Append(progression, cadence.From.Chord);
            Append(progression, cadence.To.Chord);
            if (progression.Count > maxChords || (heldPitch is { } pitch &&
                progression.Any(chord => !chord.Pitches.Contains(pitch))))
                continue;

            var located = cadence with { StartIndex = progression.Count - 2, EndIndex = progression.Count - 1 };
            paths.Add(new ModulationPath(from, to, strategy, progression.AsReadOnly(), locatedPivot, located));
        }

        return paths.AsReadOnly();
    }

    /// <summary>Explores both major and minor destinations on a specified tonic.</summary>
    public static IReadOnlyList<ModulationPath> Suggest(
        MusicalKey from, SpelledPitch targetTonic, ModulationStrategy strategy = ModulationStrategy.DiatonicPivot,
        Chord? startingChord = null, int maxChords = 4, SpelledPitch? heldPitch = null) =>
        TonalHarmony.ReadOnly(Suggest(from, MusicalKey.Major(targetTonic), strategy, startingChord, maxChords, heldPitch)
            .Concat(Suggest(from, MusicalKey.Minor(targetTonic), strategy, startingChord, maxChords, heldPitch)));

    internal static FormulaDegree DegreeFor(SpelledPitch tonic, SpelledPitch pitch)
    {
        var number = (((int)pitch.Letter - (int)tonic.Letter + 7) % 7) + 1;
        var reference = Scale.Create(tonic, StandardScales.Major).Degree(number);
        return new FormulaDegree(number, pitch.Accidental.Semitones - reference.Accidental.Semitones);
    }

    private static void Append(List<Chord> chords, Chord? chord)
    {
        if (chord is not null && (chords.Count == 0 || !TonalHarmony.SameChord(chords[^1], chord)))
            chords.Add(chord);
    }

    private static int PivotPreference(int? degree) => degree switch
    {
        2 => 0,
        4 => 1,
        6 => 2,
        3 => 3,
        5 => 4,
        7 => 5,
        _ => 6,
    };
}
