# MusicTheory 2.0.1 specification

[Version française](Specs-V201.md)

This specification covers the harmonic analyses and suggestions added in 2.0.1, their bilingual presentation, and the package upgrade requirements. The examples use invariant chord symbols such as `Dm7` and `F#`, including when the explanation is in French.

## Conventions for the new analyses

| Input | Available information |
| --- | --- |
| `HarmonicChord.Parse("G7")` | Identified chord. Bass and soprano are unknown. |
| `new HarmonicChord(chord, bass, soprano)` | Identified chord with separately supplied outer voices. Each voice is optional. |
| `HarmonicChord.FromRealization(realization)` | Identified chord with the lowest and highest notes of the realization as its outer voices. |
| `HarmonicChord.RecognizePitches(pitches)` | Readings of an unordered set of pitches without octaves. Each reading covers every chord tone and can match pitches enharmonically. The same set can yield `C6` and `Am7` for `{C, E, G, A}`. |
| `HarmonicChord.RecognizeNotes(notes, options)` | Ranked readings of notes with octaves. Each reading includes the observed bass and soprano. |
| `MelodyNote` | A written pitch or absolute note, a positive finite relative weight, and an optional accent. The default weight is `1`, and notes are accented by default. |

Chord, pivot, and phrase-end indices are zero-based. A phrase end is the index of its last chord. Musical degrees start at one. When a result describes a chord root as a `FormulaDegree`, its alteration is measured against the tonic's major scale. For example, `A♭` is degree `♭6` of `C`.

The analysis functions return structured results for the caller to inspect or display. An empty list means no result satisfies the call's criteria. Scores rank candidates within a call. A reading supported by bass, soprano, or phrase-end information can be more precise than a reading based on chord symbols alone.

The examples below share this setup.

```csharp
using System.Linq;
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Presentation;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

var cMajor = MusicalKey.Parse("C");
var gMajor = MusicalKey.Parse("G");
var c = SpelledPitch.Parse("C");
var cIonian = Scale.Create(c, StandardScales.Ionian);
var cAeolian = Scale.Create(c, StandardScales.Aeolian);

static Chord Ch(string symbol) => HarmonicChord.Parse(symbol).Chord;
static HarmonicChord[] Progression(params string[] symbols) =>
    symbols.Select(HarmonicChord.Parse).ToArray();
```

## 1. Cadences

`Cadences.Analyze` takes a major or minor key and a sequence of observed chords. With `phraseEnds`, it examines pairs ending at the specified indices. With `phraseEnds = null`, it examines all adjacent pairs and reports possible cadential patterns. An empty list of phrase ends selects zero pairs.

| `CadenceKind` value | Criterion |
| --- | --- |
| `Authentic` | Dominant to tonic with insufficient bass or soprano information for finer classification. |
| `PerfectAuthentic` | Dominant and tonic are both in root position. The final soprano is on the tonic. |
| `ImperfectAuthentic` | Dominant to tonic with an observed inversion or a final soprano on another degree. |
| `Half` | A chord other than the dominant leads to the dominant. |
| `Deceptive` | The dominant leads to a chord containing the key's sixth-degree triad. |
| `Plagal` | A major or minor subdominant leads to the tonic. |

`Cadences.Suggest` takes the key, the requested kind, and optionally a starting chord, final bass, and final soprano. Depending on the kind, the starting chord can serve as the first chord of the cadence or as its preparation. The suggestion identifies the two cadential chords, their degrees, and their indices. If it starts with a preparatory chord, that chord appears in `Preparation`. Final voices that conflict with the arrival chord or requested kind yield an empty list.

```csharp
var cadence = Cadences.Analyze(cMajor,
[
    HarmonicChord.Parse("Dm7"),
    new HarmonicChord(Ch("G7"), bass: Note.Parse("G2")),
    new HarmonicChord(Ch("C"), bass: Note.Parse("C3"), soprano: Note.Parse("C5"))
], phraseEnds: [2]).Single();

var proposedCadences = Cadences.Suggest(
    cMajor, CadenceKind.PerfectAuthentic, startingChord: Ch("Dm7"),
    finalSoprano: Note.Parse("C4"));
```

`cadence` is a perfect authentic cadence, `V⁷ → I`, at indices `1–2` with `IsPhraseEnding = true`. The suggestion gives `Dm7 → G7 → C`, with `Dm7` as the preparation. Given only `G7` and `C` as symbols and no declared phrase end, the analysis identifies an `Authentic` pattern with `IsPhraseEnding = false`.

## 2. Parallel modes, modal borrowing, and seventh chords

`ModalInterchange.Compare(home, parallel)` compares two scales on the same written tonic. The result identifies common pitches and the pitches before and after each changed degree. An empty list on one side indicates that the degree is absent from that collection. The comparison also accepts collections of different sizes.

`ModalInterchange.Suggest` takes the home scale and optionally the parallel scales to explore. By default, it searches the seven modes of the major scale. The source scales for borrowing must have seven degrees numbered from 1 through 7. The `sevenths` parameter selects seventh chords in place of triads. Neighboring chords affect ranking and the search for chromatic lines. When supplied, the melody pitch must be a written tone of the suggested chord.

A borrowed chord contains at least one pitch outside the home scale. The result includes its source mode, root degree, outside pitches, and possible chromatic motions. A complete line connects a pitch in the previous chord, a borrowed pitch, and a pitch in the next chord by semitones in the same direction. `ModalInterchange.Analyze` starts from a known chord and can retain several plausible source modes.

`ScaleHarmony.GetDiatonicSevenths(scale)` stacks four alternate scale tones on each of the seven degrees. It returns seven `ScaleChord` results with their degree, notes, and quality. The scale must have degrees 1 through 7. Roman-numeral formatting adds `7` for these chords.

```csharp
var parallel = ModalInterchange.Compare(cIonian, cAeolian);
var borrowed = ModalInterchange.Suggest(
    cIonian, from: [cAeolian], previous: Ch("F"), next: Ch("C"),
    melody: SpelledPitch.Parse("Ab"))[0];
var sevenths = ScaleHarmony.GetDiatonicSevenths(cIonian);
```

The comparison gives `3 → ♭3`, `6 → ♭6`, and `7 → ♭7`. The first suggestion is `Fm`, degree `iv`, with `A → A♭ → G` explaining its place between `F` and `C`. The scale's seventh chords are `Cmaj7, Dm7, Em7, Fmaj7, G7, Am7, Bø7`.

## 3. Secondary dominants

`SecondaryDominants.Analyze` takes a key and either a progression or a chord with an optional successor. The target must be a diatonic major or minor triad other than the tonic, or a chord that contains that triad on the same root. An entirely diatonic dominant qualifies only if it includes its minor seventh and immediately reaches the target.

The result distinguishes the expected target from observed resolution through `Target` and `ResolvesToTarget`. It includes the target degree, its leading tone, and the index of the analyzed chord. `ReturnsToHome` is true when the target is immediately followed by the home dominant and tonic. `SecondaryDominants.Suggest` takes a target chord or degree and proposes a dominant seventh by default. With `seventh: false`, it proposes a major triad. An ineligible target yields `null`.

```csharp
var applied = SecondaryDominants.Analyze(
    cMajor, Progression("D7", "G", "G7", "C")).Single();
```

`D7` is read as `V⁷/V`, with `F♯` as the leading tone of `G`. The resolution is observed, then `G7 → C` returns to the home key. Given `D7` alone, `G` remains the expected target and `ResolvesToTarget` is `false`.

## 4. Pivot chords and modulation paths

`Modulations.FindPivots(from, to, sevenths)` finds triads, or seventh chords if requested, common to two specific scales. A common reading requires the same root and the same written notes. The result gives the root degree in each scale.

`Modulations.Suggest` takes a source key and a destination key. Providing a destination tonic without a mode explores both major and minor. With two specific keys, the caller can select the arrival cadence and request seventh-chord pivots.

| Strategy | Principle |
| --- | --- |
| `DiatonicPivot` | A chord common to both scales serves as the pivot. This is the default strategy. |
| `BorrowedPivot` | The pivot comes from a mode parallel to the source key and belongs to the target scale. |
| `DirectDominant` | The destination dominant directly prepares its tonic. |

An optional starting chord counts toward the maximum number of chords, which defaults to four. When `heldPitch` is supplied, that written pitch must appear in every chord of the path. An arrival cadence must end on the destination tonic. A half or deceptive cadence is therefore an invalid value for `arrival`. The direct strategy yields an empty list when the requested arrival is plagal.

```csharp
var path = Modulations.Suggest(
    cMajor, gMajor, startingChord: Ch("C"), maxChords: 4)[0];
```

The proposed progression is `C → Am → D7 → G`. `Am` is the pivot at index `1`. It is `vi` in C major and `ii` in G major. The arrival `D7 → G` spans indices `2–3`. The proposal describes how to prepare the new center. Analysis of an observed progression uses subsequent harmony and phrase boundaries to assess whether that center is established.

## 5. Voice leading and resolutions

`VoiceLeading.Analyze` takes either two identified chords or two realizations with the same number of voices. Identified chords provide enough information to find common pitches and possible resolutions. With two realizations, the result also gives the signed semitone movement of each voice. Supported resolutions are a leading tone rising to its tonic and a dominant seventh descending to the next written degree, when the target chord contains the destination pitch. `VoiceLeading.SuggestResolutions` can start from a dominant chord and key to propose destinations.

`VoiceLeading.Suggest` takes a source realization and a target chord. The key and voicing constraints are optional. The search preserves the number and order of voices from bass to soprano.

| Option | Default and effect |
| --- | --- |
| `Bass`, `Soprano`, `Ranges` | Optional. Ranges are inclusive and follow voice order. |
| `MaximumSemitoneMotion` | `12`, within the range `0–24`. |
| `RequireAllChordTones` | `true`. A chord requiring more distinct tones than voices yields an empty list. |
| `AvoidParallelPerfectIntervals` | `false`. When enabled, excludes parallel fifths, octaves, and unisons between moving voices. |
| `MaximumResults` | `5`, within the range `1–100`. The search accepts one to eight voices. |

Suggestions are ranked by increasing cost. Cost sums the semitone displacements and adds penalties for expected resolutions that are left unresolved. The result includes the realization, its inversion, the voices' movements, and the harmonic tendencies relevant to its evaluation.

```csharp
var source = ChordRealization.Create(
    Ch("G7"), new[] { "G2", "D3", "B3", "F4" }.Select(Note.Parse));
var voicings = VoiceLeading.Suggest(source, Ch("C"), cMajor, new VoiceLeadingOptions
{
    Bass = Note.Parse("C2"),
    Soprano = Note.Parse("E4"),
    AvoidParallelPerfectIntervals = true,
});
```

Among the suggested voicings, `[C2, G3, C4, E4]` realizes `B3 → C4` and `F4 → E4`. This voicing costs `14`, or `7 + 5 + 1 + 1` semitones with no penalty.

## 6. Tonal centers

`TonalCenters.Analyze` takes an ordered progression. Phrase ends, a starting key, and a key signature are optional. Declared phrase ends delimit regions. When they are absent, dominant-seventh arrivals on a tonic can suggest boundaries. The key signature and starting key inform the ranking. Chords, applied dominants, and phrase-ending arrivals can support a different key.

Each `TonalRegion` contains inclusive start and end indices, ranked candidate keys, harmonic evidence associated with chord positions, and any pivot or resolved tonicizations. `IsAmbiguous` signals close scores or a brief arrival without a confirmed phrase ending. The default maximum is three candidates per region.

`TonalCenters.AnalyzeMelody` ranks keys using ordered notes with optional weight and accent. If both final notes have a known register, a leading-tone arrival requires an actual rise of one semitone. `TonalCenters.FindCompatibleKeys` accepts unordered pitches and compares their compatibility with several keys. Both melodic calls report compatible and outside pitches for each candidate and return up to six candidates by default.

```csharp
var regions = TonalCenters.Analyze(
    Progression("C", "Dm7", "G7", "C", "Dm", "E7", "Am", "Dm", "E7", "Am"),
    phraseEnds: [3, 9]);
```

Region `0–3` ranks C major first. Region `4–9` ranks A minor first, with `Dm` as a possible pivot at index `4`. The `E7 → Am` arrivals and the leading tone `G♯` support the second reading.

## 7. Harmonization and reharmonization

`Harmonization.Suggest` harmonizes a single pitch, a note with octave, or ordered notes that share one chord. With a specific key, preceding and following chords can inform the ranking. With a specific scale, the call uses its harmonic collection and can leave the tonal role as `Other`, for example in Dorian mode.

`Harmonization.SuggestProgressions` takes a melody already grouped at chord changes, an existing chord sequence, or both. When both inputs are present, each chord in the sequence corresponds to one group of notes. `fixedChords` keeps selected original chords by index. `phraseEnds` indicates desired arrivals and the phrase endings to examine when preserving cadences.

| Option | Default and effect |
| --- | --- |
| `IncludeSevenths` | `true`. Adds seventh chords to the triad palette. |
| `IncludeBorrowedChords` | `false`. Adds modal borrowing to the palette. |
| `AllowNonChordTones` | `true`. Can treat notes as passing tones, appoggiaturas, or suspensions when supported by melodic motion. |
| `PreserveBass` | `false`. Preserves a known bass as an absolute note required by the result. |
| `PreserveFunction` | `false`. Retains the broad harmonic role of each replaced chord. |
| `PreserveCadences` | `false`. Keeps both chords of a cadence recognized at a declared phrase end in the original sequence. |
| `MaximumResults` | `8`, within the range `1–50`. |

For each chord, a result gives its degree, tonal role, interpretation of each melody note, the chord degree of a chord tone, and the relative score. A required bass and the source of a borrowed chord appear when known. A harmonization path contains these results in the order of the melodic groups.

```csharp
var harmony = Harmonization.Suggest(
    cMajor, Note.Parse("E4"), previous: Ch("C"), next: Ch("G7"));
```

`Fmaj7` ranks first. It prepares the dominant, with `E4` as its major seventh. `Am` and `C` are also candidates. The note is their fifth and third, respectively.

## 8. Bilingual explanations

`HarmonyExplanationFormatter.Format` takes a structured analysis result or suggestion. Its overloads cover cadences, scale comparisons, borrowed chords, secondary dominants, modulation paths, voice-leading analyses, tonal regions, melodic key candidates, and harmonization candidates. To explain a harmonization path in detail, the caller formats each chord in `HarmonizationPath.Chords`.

| Per-call option | Choices | Default |
| --- | --- | --- |
| `Language` | `English` or `French` | `English` |
| `NoteNaming` | `LetterNames` or `FixedDo` | `LetterNames` |
| `Accidentals` | `Unicode` or `Ascii` | `Unicode` |

The language sets the prose and harmonic vocabulary. The notation sets how notes, chord roots, and key tonics appear. Callers can render the same result with different options, including in concurrent calls.

```csharp
var explanation = HarmonyExplanationFormatter.Format(applied, new HarmonyExplanationOptions
{
    Language = ExplanationLanguage.French,
    NoteNaming = NoteNaming.LetterNames,
});
```

The text starts with “D7 (V⁷/V) se résout sur G. F♯ est la sensible de G.” With `FixedDo`, it starts with “Ré7 (V⁷/V) se résout sur Sol. Fa♯ est la sensible de Sol.”

## 9. Package and verification criteria

- The `Enaxos.MusicTheory` package has version `2.0.1` and ships only the `net10.0` target. .NET 8 applications can continue to use the published 1.x packages.
- The public members of versions 1.2.0 and 1.2.5 remain available in the 2.0.1 assembly. The release workflow compares assemblies with ApiCompat and runs a .NET 10 client compiled against 1.2.5 with the new assembly.
- Domain tests cover ambiguous readings, phrase endings, chromatic degrees, secondary-dominant targets, pivots, voice leading, tonal rankings, and the preservation of harmonization constraints.
- Presentation tests cover all four language and notation combinations, ASCII accidentals, and concurrent formatting.
