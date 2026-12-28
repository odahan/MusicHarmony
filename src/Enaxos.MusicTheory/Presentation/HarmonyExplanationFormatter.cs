using System.Globalization;
using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

namespace Enaxos.MusicTheory.Presentation;

/// <summary>Renders structured harmonic results without changing their musical interpretation.</summary>
public static class HarmonyExplanationFormatter
{
    /// <summary>Explains the cadence and the distinction between an observed phrase ending and a harmonic pattern.</summary>
    public static string Format(CadenceMatch cadence, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(cadence);
        var format = new FormatSettings(options);
        var label = format.Cadence(cadence.Kind);
        var chords = format.Chord(cadence.From.Chord) + " → " + format.Chord(cadence.To.Chord);
        if (cadence.Preparation is { } preparation)
            chords = format.Chord(preparation) + " → " + chords;
        var key = format.Key(cadence.Key);
        var detail = cadence.Kind switch
        {
            CadenceKind.Authentic => format.Text(
                "The outer voices are needed to distinguish a perfect cadence from an imperfect one.",
                "Les voix extrêmes permettent de distinguer une cadence parfaite d’une cadence imparfaite."),
            CadenceKind.PerfectAuthentic => format.Text(
                "Both chords are in root position and the soprano ends on the tonic.",
                "Les deux accords sont à l’état fondamental et le soprano termine sur la tonique."),
            CadenceKind.ImperfectAuthentic => format.Text(
                "The known outer voices show an inversion or a soprano ending away from the tonic.",
                "Les voix extrêmes indiquent un renversement ou une arrivée du soprano sur un degré autre que la tonique."),
            CadenceKind.Half => format.Text("The phrase can pause on the dominant.", "La phrase peut rester ouverte sur la dominante."),
            CadenceKind.Deceptive => format.Text(
                "The dominant moves to scale degree six.", "La dominante se résout sur le sixième degré."),
            _ => format.Text("The subdominant moves to the tonic.", "La sous-dominante rejoint la tonique."),
        };
        var status = cadence.IsPhraseEnding
            ? format.Text("Phrase ending", "Fin de phrase")
            : format.Text("Possible cadence", "Cadence possible");
        var readings = format.Roman(cadence.From.Chord, cadence.FromDegree) + " → " +
            format.Roman(cadence.To.Chord, cadence.ToDegree);
        return $"{status} — {chords} ({readings}), {label} {format.Text("in", "en")} {key}. {detail}";
    }

    /// <summary>Explains the shared tonic and changed notes of two parallel scales.</summary>
    public static string Format(ParallelScaleComparison comparison, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(comparison);
        var format = new FormatSettings(options);
        var home = format.ScaleDefinition(comparison.Home.Definition);
        var parallel = format.ScaleDefinition(comparison.Parallel.Definition);
        var tonic = format.Pitch(comparison.Home.Tonic);
        var notes = string.Join(", ", comparison.ChangedDegrees.Select(change =>
            $"{change.Degree.ToString(CultureInfo.InvariantCulture)} ({format.Pitches(change.HomePitches)} → {format.Pitches(change.ParallelPitches)})"));
        var shared = format.Text($"{home} and {parallel} share the tonic {tonic}.",
            $"Les gammes ou modes « {home} » et « {parallel} » partagent la tonique {tonic}.");
        return comparison.ChangedDegrees.Count == 0
            ? shared + " " + format.Text("Their scale degrees are identical.", "Leurs degrés sont identiques.")
            : shared + " " + format.Text($"Changed degrees: {notes}.", $"Degrés modifiés : {notes}.");
    }

    /// <summary>Explains a borrowed chord, its source mode, and its possible chromatic lines.</summary>
    public static string Format(BorrowedChord borrowed, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(borrowed);
        var format = new FormatSettings(options);
        var chord = format.Chord(borrowed.Chord);
        var mode = format.ScaleDefinition(borrowed.SourceMode.Definition);
        var degree = format.Roman(borrowed.Chord, borrowed.Degree);
        var tonic = format.Pitch(borrowed.SourceMode.Tonic);
        var notes = format.Pitches(borrowed.ForeignNotes);
        var text = format.Text($"{chord} ({degree}) is borrowed from {mode} on {tonic}. Outside tones: {notes}.",
            $"{chord} ({degree}) vient de la gamme ou du mode « {mode} » sur {tonic}. Notes empruntées : {notes}.");
        var lines = borrowed.ChromaticLines.Select(line =>
            $"{format.Pitch(line.Previous)} → {format.Pitch(line.Borrowed)}" +
            (line.Next is { } next ? $" → {format.Pitch(next)}" : ""));
        return borrowed.ChromaticLines.Count == 0 ? text : text + " " + format.Text(
            $"Possible chromatic motion: {string.Join(", ", lines)}.",
            $"Mouvement chromatique possible : {string.Join(", ", lines)}.");
    }

    /// <summary>Explains an applied dominant and the leading tone that indicates its target.</summary>
    public static string Format(SecondaryDominantMatch match, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(match);
        var format = new FormatSettings(options);
        var dominant = format.Chord(match.Dominant);
        var target = format.Chord(match.Target);
        var degree = format.Roman(match.Target, Modulations.DegreeFor(match.Key.Tonic, match.Target.Root), includeSeventh: false);
        var applied = (TonalHarmony.HasDegree(match.Dominant, 7, -1) ? "V⁷/" : "V/") + degree;
        var leadingTone = format.Pitch(match.LeadingTone);
        var tonic = format.Pitch(match.Target.Root);
        var opening = match.ResolvesToTarget
            ? format.Text($"{dominant} ({applied}) resolves to {target}.", $"{dominant} ({applied}) se résout sur {target}.")
            : format.Text($"{dominant} ({applied}) can prepare {target}.", $"{dominant} ({applied}) peut préparer {target}.");
        var leading = format.Text($"{leadingTone} is the leading tone of {tonic}.", $"{leadingTone} est la sensible de {tonic}.");
        var returns = match.ReturnsToHome
            ? format.Text($" The home key of {format.Key(match.Key)} follows.",
                $" La suite revient à la tonalité de {format.Key(match.Key)}.")
            : "";
        return $"{opening} {leading}{returns}";
    }

    /// <summary>Explains the pivot or direct approach and the cadence proposed for the destination.</summary>
    public static string Format(ModulationPath path, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        var format = new FormatSettings(options);
        var from = format.Key(path.From);
        var to = format.Key(path.To);
        var progression = string.Join(" → ", path.Progression.Select(format.Chord));
        var text = format.Text($"Possible route from {from} to {to}: {progression}.",
            $"Passage possible de {from} à {to} : {progression}.");
        if (path.Pivot is { } pivot)
        {
            var symbol = format.Chord(pivot.Chord);
            var sourceDegree = format.Roman(pivot.Chord, pivot.SourceDegree);
            var targetDegree = format.Roman(pivot.Chord, pivot.TargetDegree);
            text += " " + format.Text($"{symbol} links {sourceDegree} in the source to {targetDegree} in the destination.",
                $"{symbol} relie le degré {sourceDegree} de la tonalité de départ au degré {targetDegree} de la tonalité d’arrivée.");
            if (pivot.BorrowedFrom is { } mode)
            {
                var name = format.ScaleDefinition(mode.Definition);
                text += " " + format.Text($"The source borrows the chord from {name}.", $"La tonalité de départ emprunte l’accord au mode « {name} ».");
            }
        }

        return text + " " + Format(path.Arrival, options);
    }

    /// <summary>Explains common pitches, voice motions, and harmonic tendencies.</summary>
    public static string Format(VoiceLeadingAnalysis analysis, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        var format = new FormatSettings(options);
        var source = format.Chord(analysis.Source);
        var target = format.Chord(analysis.Target);
        var common = format.Pitches(analysis.CommonNotes);
        var sentences = new List<string>
        {
            format.Text($"{source} → {target}. Common tones: {common}.", $"{source} → {target}. Notes communes : {common}."),
        };
        foreach (var resolution in analysis.Resolutions)
        {
            var from = format.Pitch(resolution.From);
            var to = format.Pitch(resolution.To);
            var reason = resolution.Kind == ResolutionKind.LeadingTone
                ? format.Text("leading tone", "sensible") : format.Text("dominant seventh", "septième de dominante");
            var realized = analysis.Motions.Any(motion => motion.From.Pitch == resolution.From &&
                VoiceLeading.Realizes(resolution, motion.To.Pitch, motion.Semitones));
            sentences.Add(realized
                ? format.Text($"{from} resolves to {to} ({reason}).", $"{from} se résout sur {to} ({reason}).")
                : format.Text($"{from} tends to resolve to {to} ({reason}).", $"{from} tend à se résoudre sur {to} ({reason})."));
        }

        if (analysis.Motions.Count > 0)
        {
            var motions = string.Join(", ", analysis.Motions.Select(motion => $"{format.Note(motion.From)} → {format.Note(motion.To)}"));
            sentences.Add(format.Text($"Voice motions: {motions}.", $"Mouvements des voix : {motions}."));
        }

        return string.Join(" ", sentences);
    }

    /// <summary>Explains the most likely key of a region and the clues supporting it.</summary>
    public static string Format(TonalRegion region, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(region);
        var format = new FormatSettings(options);
        if (region.Candidates.Count == 0)
            return format.Text("No tonal candidate.", "Aucune tonalité candidate.");

        var candidate = region.Candidates[0];
        var key = format.Key(candidate.Key);
        var text = region.IsAmbiguous ? format.Text($"Possible center: {key}.", $"Centre tonal possible : {key}.")
            : format.Text($"Likely center: {key}.", $"Centre tonal probable : {key}.");
        if (region.IsAmbiguous && region.Candidates.Count > 1)
        {
            var other = format.Key(region.Candidates[1].Key);
            text += " " + format.Text($"{other} also fits the passage.", $"{other} est également plausible.");
        }

        if (candidate.Evidence.LastOrDefault(item => item.Kind == TonalEvidenceKind.AuthenticArrival) is { } arrival)
        {
            var chord = format.Chord(arrival.Chord);
            var note = format.Pitch(arrival.LeadingTone!.Value);
            text += " " + format.Text($"The dominant approaches {chord} with {note} as the leading tone.",
                $"La dominante prépare {chord} avec {note} comme sensible.");
        }

        if (region.Pivot is { } pivot)
        {
            var chord = format.Chord(pivot.Chord);
            text += " " + format.Text($"{chord} can serve as a pivot.", $"{chord} peut servir d’accord pivot.");
        }

        return text;
    }

    /// <summary>Explains why an ordered melody or pitch collection is compatible with a candidate key.</summary>
    public static string Format(MelodicKeyCandidate candidate, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        var format = new FormatSettings(options);
        var key = format.Key(candidate.Key);
        var pitches = format.Pitches(candidate.CompatiblePitches);
        var text = format.Text($"Pitches compatible with {key}: {pitches}.", $"Notes compatibles avec {key} : {pitches}.");
        if (candidate.OutsidePitches.Count > 0)
        {
            var outside = format.Pitches(candidate.OutsidePitches);
            text += " " + format.Text($"Outside pitches: {outside}.", $"Notes hors de la tonalité : {outside}.");
        }
        if (candidate.HasLeadingToneArrival)
        {
            var leading = format.Pitch(SecondaryDominants.LeadingToneOf(candidate.Key.Tonic));
            var tonic = format.Pitch(candidate.Key.Tonic);
            text += " " + format.Text($"The melody ends with {leading} → {tonic}.", $"La mélodie se termine sur {leading} → {tonic}.");
        }

        return text;
    }

    /// <summary>Explains a proposed harmonization using harmonic function and melody-to-chord relationships.</summary>
    public static string Format(HarmonizationCandidate candidate, HarmonyExplanationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        var format = new FormatSettings(options);
        var chord = format.Chord(candidate.Chord);
        var degree = format.Roman(candidate.Chord, candidate.Degree);
        var role = candidate.Role switch
        {
            HarmonicRole.Tonic => format.Text("tonic family", "famille de la tonique"),
            HarmonicRole.Predominant => format.Text("prepares the dominant", "prépare la dominante"),
            HarmonicRole.Dominant => format.Text("dominant function", "fonction de dominante"),
            _ => format.Text("contextual function", "fonction selon le contexte"),
        };
        var sentences = new List<string> { $"{chord} ({degree}) — {role}." };
        foreach (var fit in candidate.Melody)
        {
            var pitch = fit.Note.AbsoluteNote is { } placed ? format.Note(placed) : format.Pitch(fit.Note.Pitch);
            var detail = fit.Kind switch
            {
                MelodyFitKind.ChordTone when fit.ChordDegree is { } chordDegree => format.ChordTone(chordDegree),
                MelodyFitKind.PassingTone => format.Text("passing tone", "note de passage"),
                MelodyFitKind.Appoggiatura => format.Text("possible appoggiatura", "appoggiature possible"),
                MelodyFitKind.Suspension => format.Text("possible suspension", "retard possible"),
                _ => format.Text("chord tone", "note de l’accord"),
            };
            sentences.Add($"{pitch} — {detail}.");
        }

        if (candidate.RequiredBass is { } bass)
        {
            var pitch = format.Note(bass);
            sentences.Add(format.Text($"Keep {pitch} in the bass.", $"Conserver {pitch} à la basse."));
        }
        if (candidate.BorrowedFrom is { } source)
        {
            var mode = format.ScaleDefinition(source.Definition);
            sentences.Add(format.Text($"Borrowed from {mode}.", $"Accord emprunté à « {mode} »."));
        }

        return string.Join(" ", sentences);
    }

    private sealed class FormatSettings
    {
        private readonly bool _french;
        private readonly MusicFormatOptions _notes;
        private readonly MusicFormatOptions _prose;

        internal FormatSettings(HarmonyExplanationOptions? options)
        {
            options ??= new HarmonyExplanationOptions();
            if (!Enum.IsDefined(options.Language) || !Enum.IsDefined(options.NoteNaming) || !Enum.IsDefined(options.Accidentals))
                throw new ArgumentOutOfRangeException(nameof(options));

            _french = options.Language == ExplanationLanguage.French;
            _notes = new MusicFormatOptions
            {
                TerminologyOverride = options.NoteNaming == NoteNaming.FixedDo ? MusicTerminology.French : MusicTerminology.American,
                Accidentals = options.Accidentals,
            };
            _prose = _notes with { TerminologyOverride = _french ? MusicTerminology.French : MusicTerminology.American };
        }

        internal string Text(string en, string fr) => _french ? fr : en;
        internal string Pitch(SpelledPitch pitch) => MusicFormatter.Format(pitch, _notes);
        internal string Note(Note note) => MusicFormatter.Format(note, _notes);
        internal string Chord(Chord chord) => Pitch(chord.Root) + ChordSuffixes.CanonicalSuffix(chord.Definition.Id);
        internal string Pitches(IEnumerable<SpelledPitch> pitches) => string.Join(", ", pitches.Select(Pitch).DefaultIfEmpty("∅"));
        internal string Key(MusicalKey key) => Pitch(key.Tonic) + " " +
            (key.Mode == KeyMode.Major ? Text("major", "majeur") : Text("minor", "mineur"));
        internal string ScaleDefinition(ScaleDefinition definition) => (_french, definition.Id) switch
        {
            (true, "mode.major.1") => "ionien",
            (true, "mode.major.2") => "dorien",
            (true, "mode.major.3") => "phrygien",
            (true, "mode.major.4") => "lydien",
            (true, "mode.major.5") => "mixolydien",
            (true, "mode.major.6") => "éolien",
            (true, "mode.major.7") => "locrien",
            _ => MusicFormatter.Format(definition, _prose),
        };

        internal string ChordTone(FormulaDegree degree) => (degree.Number, degree.Alteration) switch
        {
            (1, 0) => Text("root", "fondamentale"),
            (3, 0) => Text("major third", "tierce majeure"),
            (3, -1) => Text("minor third", "tierce mineure"),
            (5, 0) => Text("perfect fifth", "quinte juste"),
            (7, 0) => Text("major seventh", "septième majeure"),
            (7, -1) => Text("minor seventh", "septième mineure"),
            _ => Text("chord tone", "note de l’accord") + " " +
                MusicFormatter.AccidentalText(degree.Alteration, _notes.Accidentals) +
                degree.Number.ToString(CultureInfo.InvariantCulture),
        };

        internal string Roman(Chord chord, FormulaDegree degree, bool includeSeventh = true)
        {
            var quality = TonalHarmony.HasDegree(chord, 5, -1)
                ? TonalHarmony.HasDegree(chord, 7, -1) ? HarmonicChordQuality.HalfDiminished : HarmonicChordQuality.Diminished
                : TonalHarmony.HasDegree(chord, 5, 1) ? HarmonicChordQuality.Augmented
                : TonalHarmony.HasDegree(chord, 3, -1) ? HarmonicChordQuality.Minor : HarmonicChordQuality.Major;
            var numeral = MusicFormatter.Format(new HarmonicFunction(new ScaleDegreeNumber(degree.Number), quality, 0), _notes);
            return MusicFormatter.AccidentalText(degree.Alteration, _notes.Accidentals) + numeral +
                (includeSeventh && chord.Definition.Degrees.Any(tone => tone.Number == 7) ? "⁷" : "");
        }

        internal string Cadence(CadenceKind kind) => kind switch
        {
            CadenceKind.Authentic => Text("authentic cadence", "cadence authentique"),
            CadenceKind.PerfectAuthentic => Text("perfect authentic cadence", "cadence parfaite"),
            CadenceKind.ImperfectAuthentic => Text("imperfect authentic cadence", "cadence imparfaite"),
            CadenceKind.Half => Text("half cadence", "demi-cadence"),
            CadenceKind.Deceptive => Text("deceptive cadence", "cadence rompue"),
            CadenceKind.Plagal => Text("plagal cadence", "cadence plagale"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}
