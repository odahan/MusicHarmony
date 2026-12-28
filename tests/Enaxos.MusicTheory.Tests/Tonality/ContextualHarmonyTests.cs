using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Presentation;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

namespace Enaxos.MusicTheory.Tests.Tonality;

public sealed class ContextualHarmonyTests
{
    private static readonly MusicalKey CMajor = MusicalKey.Parse("C major");
    private static readonly MusicalKey AMinor = MusicalKey.Parse("A minor");
    private static readonly MusicalKey GMajor = MusicalKey.Parse("G major");

    [Fact]
    public void Harmonic_observations_keep_ambiguous_pitch_sets_and_observed_outer_voices()
    {
        var pitches = new[] { Pitch("C"), Pitch("E"), Pitch("G"), Pitch("A") };
        var interpretations = HarmonicChord.RecognizePitches(pitches);
        Assert.Contains(interpretations, chord => chord.Chord.Symbol.ToString() == "C6");
        Assert.Contains(interpretations, chord => chord.Chord.Symbol.ToString() == "Am7");
        Assert.All(interpretations, chord => Assert.Null(chord.Bass));
        Assert.Equal(interpretations.Select(chord => chord.Chord),
            HarmonicChord.RecognizePitches(pitches.Reverse()).Select(chord => chord.Chord));

        var recognized = HarmonicChord.RecognizeNotes([Note.Parse("C5"), Note.Parse("E4"), Note.Parse("G4")]);
        var voiced = Assert.Single(recognized, observation => observation.Chord.Symbol.ToString() == "C");
        Assert.Equal(Note.Parse("E4"), voiced.Bass);
        Assert.Equal(Note.Parse("C5"), voiced.Soprano);
    }

    [Theory]
    [InlineData("G7", "C", CadenceKind.Authentic)]
    [InlineData("G", "Am", CadenceKind.Deceptive)]
    [InlineData("G7", "Am", CadenceKind.Deceptive)]
    [InlineData("F", "C", CadenceKind.Plagal)]
    [InlineData("Fm", "C", CadenceKind.Plagal)]
    [InlineData("Dm", "G", CadenceKind.Half)]
    public void Cadence_patterns_report_if_a_phrase_ending_was_supplied(string from, string to, CadenceKind kind)
    {
        var possible = Assert.Single(Cadences.Analyze(CMajor, Progression(from, to)));
        Assert.Equal(kind, possible.Kind);
        Assert.False(possible.IsPhraseEnding);

        var observed = Assert.Single(Cadences.Analyze(CMajor, Progression(from, to), [1]));
        Assert.True(observed.IsPhraseEnding);
        Assert.Equal(0, observed.StartIndex);
        Assert.Equal(1, observed.EndIndex);
    }

    [Theory]
    [InlineData("G2", "C3", "C5", CadenceKind.PerfectAuthentic)]
    [InlineData("B2", "C3", "C5", CadenceKind.ImperfectAuthentic)]
    [InlineData("G2", "E3", "C5", CadenceKind.ImperfectAuthentic)]
    [InlineData("G2", "C3", "E5", CadenceKind.ImperfectAuthentic)]
    [InlineData(null, "C3", "C5", CadenceKind.Authentic)]
    [InlineData("G2", "C3", null, CadenceKind.Authentic)]
    public void Authentic_cadence_uses_known_outer_voices(
        string? dominantBass, string tonicBass, string? tonicSoprano, CadenceKind kind)
    {
        var from = new HarmonicChord(ChordOf("G7"), dominantBass is null ? null : Note.Parse(dominantBass));
        var to = new HarmonicChord(ChordOf("C"), Note.Parse(tonicBass),
            tonicSoprano is null ? null : Note.Parse(tonicSoprano));
        var cadence = Assert.Single(Cadences.Analyze(CMajor, [from, to], [1]));
        Assert.Equal(kind, cadence.Kind);
    }

    [Fact]
    public void Cadence_analysis_respects_phrase_boundaries_and_minor_dominants()
    {
        Assert.Empty(Cadences.Analyze(CMajor, Progression("G7", "C", "Dm"), [2]));
        var cadence = Assert.Single(Cadences.Analyze(AMinor, Progression("Dm", "E7", "Am"), [2]));
        Assert.Equal(CadenceKind.Authentic, cadence.Kind);
        Assert.Empty(Cadences.Analyze(AMinor, Progression("Em", "Am"), [1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => Cadences.Analyze(AMinor, Progression("Am"), [1]));
    }

    [Fact]
    public void Cadence_suggestions_preserve_preparation_and_soprano_constraints()
    {
        var cadence = Assert.Single(Cadences.Suggest(CMajor, CadenceKind.PerfectAuthentic, ChordOf("Dm7"), Note.Parse("C4")));
        Assert.Equal("Dm7", cadence.Preparation!.Symbol.ToString());
        Assert.Equal("G7", cadence.From.Chord.Symbol.ToString());
        Assert.Equal(Note.Parse("C4"), cadence.To.Soprano);
        Assert.Equal(2, cadence.EndIndex);
        Assert.Empty(Cadences.Suggest(CMajor, CadenceKind.PerfectAuthentic, finalSoprano: Note.Parse("E4")));
        Assert.Empty(Cadences.Suggest(CMajor, CadenceKind.Half, finalSoprano: Note.Parse("F4")));
        Assert.Equal(CadenceKind.ImperfectAuthentic,
            Assert.Single(Cadences.Suggest(CMajor, CadenceKind.ImperfectAuthentic)).Kind);
    }

    [Fact]
    public void Seventh_harmonization_distinguishes_chord_qualities_and_spelling()
    {
        var sevenths = ScaleHarmony.GetDiatonicSevenths(Scale.Create(Pitch("C"), StandardScales.Major));
        Assert.Equal(new[] { "Cmaj7", "Dm7", "Em7", "Fmaj7", "G7", "Am7", "Bø7" },
            sevenths.Select(chord => chord.Chord.Symbol.ToString()));
        Assert.Equal(HarmonicChordQuality.HalfDiminished, sevenths[6].Quality);
        Assert.True(MusicFormatter.TryFormatRomanNumeral(sevenths[4], out var dominant));
        Assert.Equal("V7", dominant);
        var harmonicMinor = ScaleHarmony.GetDiatonicSevenths(Scale.Create(Pitch("A"), StandardScales.HarmonicMinor));
        Assert.Equal("G#°7", harmonicMinor[6].Chord.Symbol.ToString());
        Assert.Throws<ArgumentException>(() =>
            ScaleHarmony.GetDiatonicSevenths(Scale.Create(Pitch("C"), StandardScales.MajorPentatonic)));
    }

    [Fact]
    public void Modal_comparison_reports_alterations_removed_degrees_and_spelled_common_tones()
    {
        var major = Scale.Create(Pitch("C"), StandardScales.Major);
        var minor = Scale.Create(Pitch("C"), StandardScales.Aeolian);
        var comparison = ModalInterchange.Compare(major, minor);
        Assert.Equal(new[] { 3, 6, 7 }, comparison.ChangedDegrees.Select(change => change.Degree));
        Assert.Equal(new[] { "Eb", "Ab", "Bb" },
            comparison.ChangedDegrees.Select(change => Assert.Single(change.ParallelPitches).ToString()));
        Assert.Equal(new[] { "C", "D", "F", "G" }, comparison.CommonNotes.Select(pitch => pitch.ToString()));

        var pentatonic = ModalInterchange.Compare(major, Scale.Create(Pitch("C"), StandardScales.MajorPentatonic));
        Assert.Equal(new[] { 4, 7 }, pentatonic.ChangedDegrees.Select(change => change.Degree));
        Assert.All(pentatonic.ChangedDegrees, change => Assert.Empty(change.ParallelPitches));
        Assert.Throws<ArgumentException>(() => ModalInterchange.Compare(major, Scale.Create(Pitch("D"), StandardScales.Dorian)));
    }

    [Fact]
    public void Borrowed_chords_retain_multiple_possible_sources_and_explain_chromatic_motion()
    {
        var major = Scale.Create(Pitch("C"), StandardScales.Major);
        var minor = Scale.Create(Pitch("C"), StandardScales.Aeolian);
        var suggestions = ModalInterchange.Suggest(major, [minor], previous: ChordOf("F"), next: ChordOf("C"), melody: Pitch("Ab"));
        var borrowed = suggestions[0];
        Assert.Equal("Fm", borrowed.Chord.Symbol.ToString());
        Assert.Equal(new FormulaDegree(4), borrowed.Degree);
        Assert.Equal(Pitch("Ab"), Assert.Single(borrowed.ForeignNotes));
        Assert.Contains(new BorrowedNoteMotion(Pitch("A"), Pitch("Ab"), Pitch("G")), borrowed.ChromaticLines);
        Assert.Contains(suggestions, candidate => candidate.Degree == new FormulaDegree(6, -1));

        var sources = ModalInterchange.Analyze(major, ChordOf("Fm"));
        Assert.True(sources.Count > 1);
        Assert.Contains(sources, chord => chord.SourceMode.Definition == StandardScales.Aeolian);
        Assert.Empty(ModalInterchange.Analyze(major, ChordOf("Dm")));
        var seventh = Assert.Single(ModalInterchange.Analyze(major, ChordOf("Fm7"), [minor]));
        Assert.Equal(Pitch("Eb"), seventh.ForeignNotes[^1]);
    }

    [Fact]
    public void Secondary_dominants_separate_target_prediction_resolution_and_home_return()
    {
        var predicted = Assert.Single(SecondaryDominants.Analyze(CMajor, ChordOf("D7")));
        Assert.Equal("G", predicted.Target.Symbol.ToString());
        Assert.Equal(5, predicted.TargetDegree.Value);
        Assert.Equal(Pitch("F#"), predicted.LeadingTone);
        Assert.False(predicted.ResolvesToTarget);

        var resolved = Assert.Single(SecondaryDominants.Analyze(CMajor, Progression("C", "D7", "G", "G7", "C")));
        Assert.Equal(1, resolved.Index);
        Assert.True(resolved.ResolvesToTarget);
        Assert.True(resolved.ReturnsToHome);
        Assert.False(Assert.Single(SecondaryDominants.Analyze(CMajor, ChordOf("D7"), ChordOf("Gm"))).ResolvesToTarget);
        Assert.Empty(SecondaryDominants.Analyze(CMajor, ChordOf("G7"), ChordOf("C")));
        Assert.True(Assert.Single(SecondaryDominants.Analyze(AMinor, ChordOf("G7"), ChordOf("C"))).ResolvesToTarget);
    }

    [Fact]
    public void Secondary_dominant_suggestion_supports_chord_or_degree_and_rejects_diminished_targets()
    {
        Assert.Equal("E7", SecondaryDominants.Suggest(CMajor, new ScaleDegreeNumber(6))?.Dominant.Symbol.ToString());
        Assert.Equal("D", SecondaryDominants.Suggest(CMajor, ChordOf("Gmaj7"), seventh: false)?.Dominant.Symbol.ToString());
        Assert.Null(SecondaryDominants.Suggest(CMajor, ChordOf("Bdim")));
        Assert.Null(SecondaryDominants.Suggest(CMajor, new ScaleDegreeNumber(1)));
    }

    [Fact]
    public void Modulation_suggestions_rank_a_predominant_pivot_and_name_both_degrees()
    {
        var paths = Modulations.Suggest(CMajor, GMajor, startingChord: ChordOf("C"));
        var path = paths[0];
        Assert.Equal(new[] { "C", "Am", "D7", "G" }, path.Progression.Select(chord => chord.Symbol.ToString()));
        Assert.Equal(new FormulaDegree(6), path.Pivot!.SourceDegree);
        Assert.Equal(new FormulaDegree(2), path.Pivot.TargetDegree);
        Assert.Equal(1, path.Pivot.Index);
        Assert.Equal(2, path.Arrival.StartIndex);
        Assert.Equal(3, path.Arrival.EndIndex);

        var direct = Assert.Single(Modulations.Suggest(CMajor, GMajor, ModulationStrategy.DirectDominant, maxChords: 2));
        Assert.Null(direct.Pivot);
        Assert.Equal(new[] { "D7", "G" }, direct.Progression.Select(chord => chord.Symbol.ToString()));
        Assert.Empty(Modulations.Suggest(CMajor, GMajor, ModulationStrategy.DirectDominant, heldPitch: Pitch("C")));
        Assert.Empty(Modulations.Suggest(CMajor, CMajor));
    }

    [Fact]
    public void Modulations_support_borrowed_pivots_exact_collections_and_unspecified_destination_mode()
    {
        var target = MusicalKey.Parse("Eb major");
        var borrowed = Modulations.Suggest(CMajor, target, ModulationStrategy.BorrowedPivot);
        Assert.Contains(borrowed, path => path.Pivot is { BorrowedFrom: not null } pivot &&
            pivot.Chord.Symbol.ToString() == "Fm" && pivot.TargetDegree == new FormulaDegree(2));

        var common = Modulations.FindPivots(Scale.Create(Pitch("C"), StandardScales.MajorPentatonic),
            Scale.Create(Pitch("G"), StandardScales.Major));
        Assert.Contains(common, pivot => pivot.Chord.Symbol.ToString() == "C");
        Assert.Contains(common, pivot => pivot.Chord.Symbol.ToString() == "Am");

        var both = Modulations.Suggest(CMajor, Pitch("G"), ModulationStrategy.DirectDominant);
        Assert.Contains(both, path => path.To.Mode == KeyMode.Major);
        Assert.Contains(both, path => path.To.Mode == KeyMode.Minor);
    }

    [Fact]
    public void Voice_leading_separates_expected_resolutions_from_observed_motions()
    {
        var abstractAnalysis = VoiceLeading.Analyze(ChordOf("G7"), ChordOf("C"), CMajor);
        Assert.Equal(Pitch("G"), Assert.Single(abstractAnalysis.CommonNotes));
        Assert.Empty(abstractAnalysis.Motions);
        Assert.Contains(new TendencyResolution(Pitch("B"), Pitch("C"), ResolutionKind.LeadingTone), abstractAnalysis.Resolutions);
        Assert.Contains(new TendencyResolution(Pitch("F"), Pitch("E"), ResolutionKind.DominantSeventh), abstractAnalysis.Resolutions);

        var source = Realize("G7", "G2", "D3", "B3", "F4");
        var target = Realize("C", "C2", "G3", "C4", "E4");
        var actual = VoiceLeading.Analyze(source, target, CMajor);
        Assert.Equal(new long[] { -7, 5, 1, -1 }, actual.Motions.Select(motion => motion.Semitones));
        Assert.Contains(VoiceLeading.Analyze(ChordOf("G7"), ChordOf("Am"), CMajor).Resolutions,
            resolution => resolution.Kind == ResolutionKind.LeadingTone);
        Assert.Equal(new[] { "C", "Am" }, VoiceLeading.SuggestResolutions(ChordOf("G7"), CMajor)
            .Select(suggestion => suggestion.Target.Symbol.ToString()));
        Assert.Equal("G", Assert.Single(VoiceLeading.SuggestResolutions(ChordOf("D7"), CMajor)).Target.Symbol.ToString());
    }

    [Fact]
    public void Voicing_search_honors_bass_soprano_and_per_voice_ranges()
    {
        var source = Realize("G7", "G2", "D3", "B3", "F4");
        var options = new VoiceLeadingOptions
        {
            Bass = Note.Parse("C2"),
            Soprano = Note.Parse("E4"),
            Ranges =
            [
                new(Note.Parse("C2"), Note.Parse("C3")), new(Note.Parse("F3"), Note.Parse("A3")),
                new(Note.Parse("B3"), Note.Parse("D4")), new(Note.Parse("E4"), Note.Parse("G4")),
            ],
            AvoidParallelPerfectIntervals = true,
        };
        var result = Assert.Single(VoiceLeading.Suggest(source, ChordOf("C"), CMajor, options));
        Assert.Equal(new[] { "C2", "G3", "C4", "E4" }, result.Realization.Notes.Select(note => note.ToString()));
        Assert.Equal(14, result.Cost);
        Assert.Empty(VoiceLeading.Suggest(source, ChordOf("C"), CMajor, options with { MaximumSemitoneMotion = 3 }));
        Assert.Empty(VoiceLeading.Suggest(source, ChordOf("Cmaj13"), CMajor));
    }

    [Fact]
    public void The_parallel_perfect_interval_rule_can_be_selected_per_voicing_search()
    {
        var openFifth = Realize("C", "C3", "G3");
        var options = new VoiceLeadingOptions
        {
            Bass = Note.Parse("F3"),
            Soprano = Note.Parse("C4"),
            RequireAllChordTones = false,
        };
        Assert.Single(VoiceLeading.Suggest(openFifth, ChordOf("F"), options: options));
        Assert.Empty(VoiceLeading.Suggest(openFifth, ChordOf("F"),
            options: options with { AvoidParallelPerfectIntervals = true }));
    }

    [Fact]
    public void Tonal_analysis_distinguishes_a_modulation_from_a_resolved_applied_dominant()
    {
        var analysis = TonalCenters.Analyze(
            Progression("C", "Dm7", "G7", "C", "Dm", "E7", "Am", "Dm", "E7", "Am"), [3, 9]);
        Assert.Equal(new[] { CMajor, AMinor }, analysis.Select(region => region.Candidates[0].Key));
        Assert.Equal(4, analysis[1].StartIndex);
        Assert.Equal(9, analysis[1].EndIndex);
        Assert.Equal(4, analysis[1].Pivot!.Index);
        Assert.Equal("Dm", analysis[1].Pivot!.Chord.Symbol.ToString());
        Assert.Contains(analysis[1].Candidates[0].Evidence,
            evidence => evidence.Kind == TonalEvidenceKind.AuthenticArrival && evidence.LeadingTone == Pitch("G#"));

        var tonicization = Assert.Single(TonalCenters.Analyze(Progression("C", "D7", "G", "G7", "C")));
        Assert.Equal(CMajor, tonicization.Candidates[0].Key);
        Assert.True(Assert.Single(tonicization.Tonicizations).ReturnsToHome);
    }

    [Fact]
    public void Tonal_analysis_retains_ambiguity_and_uses_the_melodic_end_when_known()
    {
        var ambiguous = Assert.Single(TonalCenters.Analyze(Progression("Dm"), maximumCandidates: 1));
        Assert.True(ambiguous.IsAmbiguous);
        var unconfirmed = Assert.Single(TonalCenters.Analyze(Progression("D7", "G"), startingKey: CMajor));
        Assert.True(unconfirmed.IsAmbiguous);
        Assert.Contains(unconfirmed.Candidates, candidate => candidate.Key == CMajor);
        var unordered = TonalCenters.FindCompatibleKeys(new[] { "C", "D", "E", "F", "G", "A", "B" }.Select(Pitch), 20);
        Assert.Equal(unordered.Single(candidate => candidate.Key == CMajor).Score,
            unordered.Single(candidate => candidate.Key == AMinor).Score);
        var melody = new[] { "C", "B", "G#", "A" }.Select(value => new MelodyNote(Pitch(value))).ToArray();
        var ranked = TonalCenters.AnalyzeMelody(melody);
        Assert.Equal(AMinor, ranked[0].Key);
        Assert.True(ranked[0].HasLeadingToneArrival);
    }

    [Fact]
    public void A_key_signature_supports_both_relative_keys_and_does_not_override_a_cadential_arrival()
    {
        var signature = KeySignature.FromFifths(1);
        var keys = TonalCenters.FindCompatibleKeys([Pitch("G"), Pitch("A"), Pitch("B")], signature: signature);
        Assert.Contains(keys, candidate => candidate.Key == GMajor && candidate.MatchesKeySignature);
        Assert.Contains(keys, candidate => candidate.Key == MusicalKey.Parse("Em") && candidate.MatchesKeySignature);

        var regions = TonalCenters.Analyze(Progression("G", "D7", "G", "E7", "Am", "E7", "Am"),
            [2, 6], signature: signature);
        Assert.True(regions[0].Candidates[0].MatchesKeySignature);
        Assert.Equal(AMinor, regions[1].Candidates[0].Key);
        Assert.False(regions[1].Candidates[0].MatchesKeySignature);
    }

    private static SpelledPitch Pitch(string pitch) => SpelledPitch.Parse(pitch);

    private static HarmonicChord[] Progression(params string[] symbols) => symbols.Select(HarmonicChord.Parse).ToArray();

    private static Chord ChordOf(string symbol) => HarmonicChord.Parse(symbol).Chord;

    private static ChordRealization Realize(string symbol, params string[] notes) =>
        ChordRealization.Create(ChordOf(symbol), notes.Select(Note.Parse));
}
