using Enaxos.MusicTheory.Formulas;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

namespace Enaxos.MusicTheory.Tests.Tonality;

public sealed class HarmonizationTests
{
    private static readonly MusicalKey CMajor = MusicalKey.Parse("C");

    [Fact]
    public void One_melody_note_admits_several_roles_under_the_same_context()
    {
        var results = Harmonization.Suggest(CMajor, Note.Parse("E4"), ChordOf("C"), ChordOf("G7"));
        var first = results[0];
        Assert.Equal("Fmaj7", first.Chord.Symbol.ToString());
        Assert.Equal(HarmonicRole.Predominant, first.Role);
        Assert.Equal(new FormulaDegree(7), Assert.Single(first.Melody).ChordDegree);
        var minor = Assert.Single(results, item => item.Chord.Symbol.ToString() == "Am");
        Assert.Equal(new FormulaDegree(5), Assert.Single(minor.Melody).ChordDegree);
        var tonic = Assert.Single(results, item => item.Chord.Symbol.ToString() == "C");
        Assert.Equal(new FormulaDegree(3), Assert.Single(tonic.Melody).ChordDegree);
    }

    [Theory]
    [InlineData("C", "D", "E", false, MelodyFitKind.PassingTone)]
    [InlineData("G", "D", "E", true, MelodyFitKind.Appoggiatura)]
    [InlineData("F", "F", "E", true, MelodyFitKind.Suspension)]
    public void Melodic_context_disambiguates_supported_non_chord_tones(
        string previous, string current, string next, bool accented, MelodyFitKind kind)
    {
        var melody = new[]
        {
            new MelodyNote(Pitch(previous)), new MelodyNote(Pitch(current), isAccented: accented),
            new MelodyNote(Pitch(next)),
        };
        if (kind == MelodyFitKind.Suspension)
        {
            var originals = new[]
            {
                HarmonicChord.Parse("F"),
                HarmonicChord.Parse("C"),
            };
            var suggestions = Harmonization.SuggestProgressions(CMajor, [[melody[0]], melody[1..]], originals, [0, 1]);
            Assert.Equal(kind, Assert.Single(suggestions).Chords[1].Melody[0].Kind);
            return;
        }

        var suggestionsForSlot = Harmonization.Suggest(CMajor, melody);
        var chord = Assert.Single(suggestionsForSlot, result => result.Chord.Symbol.ToString() == "C");
        Assert.Equal(kind, chord.Melody[1].Kind);
        Assert.DoesNotContain(Harmonization.Suggest(CMajor, melody,
            options: new HarmonizationOptions { AllowNonChordTones = false }), result => result.Chord.Symbol.ToString() == "C");
    }

    [Fact]
    public void Reharmonization_can_preserve_a_real_bass_and_the_cadence()
    {
        var original = new[]
        {
            new HarmonicChord(ChordOf("C"), Note.Parse("E3")),
            HarmonicChord.Parse("G7"),
            HarmonicChord.Parse("C"),
        };
        IReadOnlyList<IReadOnlyList<MelodyNote>> melody =
        [
            [new MelodyNote(Pitch("E"))], [new MelodyNote(Pitch("B"))], [new MelodyNote(Pitch("C"))],
        ];
        var variants = Harmonization.SuggestProgressions(CMajor, melody, original, phraseEnds: [2],
            options: new HarmonizationOptions { PreserveBass = true, PreserveCadences = true, PreserveFunction = true });
        Assert.Contains(variants, variant => variant.Chords[0].Chord.Symbol.ToString() == "Am");
        Assert.All(variants, variant =>
        {
            Assert.Equal(Note.Parse("E3"), variant.Chords[0].RequiredBass);
            Assert.Equal("G7", variant.Chords[1].Chord.Symbol.ToString());
            Assert.Equal("C", variant.Chords[2].Chord.Symbol.ToString());
            Assert.Equal(HarmonicRole.Tonic, variant.Chords[0].Role);
        });
    }

    [Fact]
    public void Borrowed_palette_is_opt_in_and_keeps_source_mode()
    {
        var note = Pitch("Ab");
        Assert.Empty(Harmonization.Suggest(CMajor, note));
        var suggestions = Harmonization.Suggest(CMajor, note, options: new HarmonizationOptions { IncludeBorrowedChords = true });
        Assert.Contains(suggestions, candidate => candidate.Chord.Symbol.ToString() == "Fm" && candidate.BorrowedFrom is not null);
    }

    [Fact]
    public void A_precise_modal_collection_can_supply_chords_without_asserting_a_tonal_function()
    {
        var dorian = Scale.Create(Pitch("D"), StandardScales.Dorian);
        var candidates = Harmonization.Suggest(dorian, Pitch("B"));
        Assert.Contains(candidates, candidate => candidate.Chord.Symbol.ToString() == "G");
        Assert.All(candidates, candidate =>
        {
            Assert.Equal(HarmonicRole.Other, candidate.Role);
            Assert.All(candidate.Chord.Pitches, pitch => Assert.Contains(pitch, dorian.Pitches));
        });
    }

    [Fact]
    public void Known_register_prevents_an_octave_leap_from_being_labeled_as_a_passing_tone()
    {
        var melody = new[]
        {
            new MelodyNote(Note.Parse("C4")), new MelodyNote(Note.Parse("D5"), isAccented: false), new MelodyNote(Note.Parse("E5")),
        };
        Assert.DoesNotContain(Harmonization.Suggest(CMajor, melody), result => result.Chord.Symbol.ToString() == "C");
    }

    [Fact]
    public void Harmonization_validates_slot_alignment_and_numerical_inputs()
    {
        Assert.Throws<ArgumentException>(() =>
            Harmonization.SuggestProgressions(CMajor, [[new MelodyNote(Pitch("C"))]], [HarmonicChord.Parse("C"), HarmonicChord.Parse("G")]));
        Assert.Throws<ArgumentException>(() => Harmonization.Suggest(CMajor, [new MelodyNote(Pitch("C"), double.NaN)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => Harmonization.SuggestProgressions(CMajor,
            original: [HarmonicChord.Parse("C")], fixedChords: [3]));
    }

    private static SpelledPitch Pitch(string pitch) => SpelledPitch.Parse(pitch);

    private static Chord ChordOf(string symbol) => HarmonicChord.Parse(symbol).Chord;
}
