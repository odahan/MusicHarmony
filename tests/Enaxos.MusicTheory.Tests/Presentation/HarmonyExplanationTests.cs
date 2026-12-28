using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Presentation;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

namespace Enaxos.MusicTheory.Tests.Presentation;

public sealed class HarmonyExplanationTests
{
    private static readonly MusicalKey CMajor = MusicalKey.Parse("C");

    [Theory]
    [InlineData(ExplanationLanguage.English, NoteNaming.LetterNames, "D7 (V⁷/V) resolves to G. F♯ is the leading tone of G.")]
    [InlineData(ExplanationLanguage.French, NoteNaming.LetterNames, "D7 (V⁷/V) se résout sur G. F♯ est la sensible de G.")]
    [InlineData(ExplanationLanguage.English, NoteNaming.FixedDo, "Ré7 (V⁷/V) resolves to Sol. Fa♯ is the leading tone of Sol.")]
    [InlineData(ExplanationLanguage.French, NoteNaming.FixedDo, "Ré7 (V⁷/V) se résout sur Sol. Fa♯ est la sensible de Sol.")]
    public void Language_and_note_notation_are_independent(ExplanationLanguage language, NoteNaming notation, string expected)
    {
        var match = Assert.Single(SecondaryDominants.Analyze(CMajor, ChordOf("D7"), ChordOf("G")));
        var options = new HarmonyExplanationOptions { Language = language, NoteNaming = notation };

        Assert.Equal(expected, HarmonyExplanationFormatter.Format(match, options));
        Assert.Equal("D7", match.Dominant.Symbol.ToString());
        Assert.Equal(SpelledPitch.Parse("F#"), match.LeadingTone);
    }

    [Fact]
    public async Task Explanations_use_per_call_settings_concurrently_and_support_ascii_accidentals()
    {
        var result = Assert.Single(SecondaryDominants.Analyze(CMajor, ChordOf("D7"), ChordOf("G")));
        var formats = Enumerable.Range(0, 40).Select(index => Task.Run(() =>
            index % 2 == 0 ? HarmonyExplanationFormatter.Format(result) : HarmonyExplanationFormatter.Format(result,
                new HarmonyExplanationOptions
                {
                    Language = ExplanationLanguage.French,
                    NoteNaming = NoteNaming.FixedDo,
                    Accidentals = AccidentalGlyphStyle.Ascii,
                })));

        var rendered = await Task.WhenAll(formats);
        for (var index = 0; index < rendered.Length; index++)
        {
            Assert.Equal(index % 2 == 0
                ? "D7 (V⁷/V) resolves to G. F♯ is the leading tone of G."
                : "Ré7 (V⁷/V) se résout sur Sol. Fa# est la sensible de Sol.", rendered[index]);
        }
    }

    [Fact]
    public void Each_family_explains_its_musical_evidence_in_both_languages()
    {
        var french = new HarmonyExplanationOptions { Language = ExplanationLanguage.French };
        var progression = new[] { "Dm", "G7", "C" }.Select(HarmonicChord.Parse).ToArray();
        var cadence = Assert.Single(Cadences.Analyze(CMajor, progression, [2]));
        var tonic = SpelledPitch.Parse("C");
        var major = Scale.Create(tonic, StandardScales.Major);
        var minor = Scale.Create(tonic, StandardScales.Aeolian);
        var comparison = ModalInterchange.Compare(major, minor);
        var borrowed = Assert.Single(ModalInterchange.Analyze(major, ChordOf("Fm"), [minor], ChordOf("F"), ChordOf("C")));
        var route = Modulations.Suggest(CMajor, MusicalKey.Parse("G"), startingChord: ChordOf("C"))[0];
        var voicing = VoiceLeading.Analyze(ChordOf("G7"), ChordOf("C"), CMajor);
        var center = Assert.Single(TonalCenters.Analyze(progression, [2]));
        var harmony = Harmonization.Suggest(CMajor, SpelledPitch.Parse("E"), ChordOf("C"), ChordOf("G7"))[0];

        Assert.Contains("authentic cadence", HarmonyExplanationFormatter.Format(cadence));
        Assert.Contains("cadence authentique", HarmonyExplanationFormatter.Format(cadence, french));
        Assert.Contains("Changed degrees", HarmonyExplanationFormatter.Format(comparison));
        Assert.Contains("Degrés modifiés", HarmonyExplanationFormatter.Format(comparison, french));
        Assert.Contains("borrowed from", HarmonyExplanationFormatter.Format(borrowed));
        Assert.Contains("A → A♭ → G", HarmonyExplanationFormatter.Format(borrowed, french));
        Assert.Contains("Am links vi", HarmonyExplanationFormatter.Format(route));
        Assert.Contains("Am relie le degré vi", HarmonyExplanationFormatter.Format(route, french));
        Assert.Contains("B tends to resolve to C", HarmonyExplanationFormatter.Format(voicing));
        Assert.Contains("B tend à se résoudre sur C", HarmonyExplanationFormatter.Format(voicing, french));
        Assert.Contains("Likely center", HarmonyExplanationFormatter.Format(center));
        Assert.Contains("Centre tonal probable", HarmonyExplanationFormatter.Format(center, french));
        Assert.Contains("major seventh", HarmonyExplanationFormatter.Format(harmony));
        Assert.Contains("septième majeure", HarmonyExplanationFormatter.Format(harmony, french));
    }

    private static Chord ChordOf(string symbol) => HarmonicChord.Parse(symbol).Chord;
}
