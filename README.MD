# Enaxos MusicTheory

[Version française](README.FR.MD)

An independent .NET 10 library for representing and analyzing music theory
concepts while preserving note spelling.

## NuGet package

`Enaxos.MusicTheory` is available from [NuGet.org](https://www.nuget.org/packages/Enaxos.MusicTheory).

```powershell
dotnet add package Enaxos.MusicTheory --version 2.0.1
```

The package can also be installed through the [NuGet Package Manager](https://www.nuget.org/packages/Enaxos.MusicTheory) or referenced directly:

```xml
<PackageReference Include="Enaxos.MusicTheory" Version="2.0.1" />
```

## Documentation

- [MusicTheory 2.0.1 specification](docs/Specs-V201.EN.md) covers the contextual harmony features, worked examples, bilingual explanations, and .NET 10 requirements.
- The complete 2.0.1 public API is available in [Markdown](docs/API%20FULL%20DOC.md) and [HTML](docs/API%20FULL%20DOC.html). **[V2]** marks types and members added in 2.x.
- The [domain specification](docs/DOMAIN_SPECIFICATION.md) and the [1.2.5 API contract](docs/PUBLIC_API_PROPOSAL.md) document the original rules and API. [PROVENANCE.md](PROVENANCE.md) records the clean-room process and independent references.

## Features

- notes, pitches, accidentals, and enharmonic equivalence;
- intervals and transpositions that preserve diatonic spelling;
- scale, mode, and pentatonic construction;
- keys, key signatures, and harmonic functions;
- chord construction, inversions, and chord or scale recognition;
- the circle of fifths and presentation geometry;
- twelve-tone equal temperament and MIDI conversion;
- French or American music formatting.

## Requirements

The 2.0.1 NuGet package targets `net10.0`. The published 1.x packages
remain available for .NET 8 projects. The library and test suite build with the
.NET 10 SDK selected by `global.json`.

## Build and Test

```powershell
dotnet build Enaxos.MusicTheory.sln --configuration Release -m:1
dotnet test Enaxos.MusicTheory.sln --no-build --configuration Release -m:1
```

## Examples

### Construct a scale and a chord

```csharp
using Enaxos.MusicTheory.Harmony;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;

var cMajor = Scale.Create(SpelledPitch.Parse("C"), StandardScales.Major);
var dDorian = Scale.Create(SpelledPitch.Parse("D"), StandardScales.Dorian);
var cMajorSeventh = Chord.Create(SpelledPitch.Parse("C"), StandardChords.MajorSeventh);

Console.WriteLine(string.Join(", ", cMajor.Pitches));         // C, D, E, F, G, A, B
Console.WriteLine(string.Join(", ", dDorian.Pitches));         // D, E, F, G, A, B, C
Console.WriteLine(string.Join(", ", cMajorSeventh.Pitches));   // C, E, G, B
```

### Recognize a chord and its inversion

The recognizer returns ranked candidates, preserves the observed spellings when
possible, and uses the lowest note as inversion evidence.

```csharp
using Enaxos.MusicTheory.Analysis;
using Enaxos.MusicTheory.Primitives;

var notes = new[] { Note.Parse("E4"), Note.Parse("G4"), Note.Parse("C5") };

if (ChordRecognizer.TryRecognizeBest(notes, out var candidate))
{
    Console.WriteLine(candidate.Chord.Symbol);     // C
    Console.WriteLine(candidate.InversionNumber);  // 1 (first inversion)
    Console.WriteLine(candidate.Confidence);       // 103 / 105
}
```

`ChordRecognizer.Recognize` supports all standard chord definitions: major,
minor, diminished and augmented triads; `sus2` and `sus4`; major and minor
sixths; dominant, major, minor, half-diminished, and diminished sevenths; and
dominant, major, and minor ninths, elevenths, and thirteenths. Use
`ChordRecognitionOptions` to allow missing or added tones, limit the results,
or disable enharmonic matching.

### Recognize a scale

Scale candidates expose their matched, missing, and outside pitches, score, and
relative probability. By default, recognition searches the major modes and the
seven modes of harmonic and ascending melodic minor. Pentatonic and exotic
catalogs are opt-in.

```csharp
using Enaxos.MusicTheory.Analysis;
using Enaxos.MusicTheory.Primitives;

var notes = new[]
{
    Note.Parse("C4"), Note.Parse("D4"), Note.Parse("E4"),
    Note.Parse("G4"), Note.Parse("A4"),
};

var candidates = ScaleRecognizer.FindCandidates(
    notes,
    new ScaleRecognitionOptions
    {
        IncludePentatonicCandidates = true,
        MaximumResults = 3,
    });

var best = candidates[0];
Console.WriteLine($"{best.Scale.Tonic}: {best.Scale.Definition.Id}");
// C: scale.pentatonic.major
Console.WriteLine(best.RelativeProbability);
```

For the complete built-in search space, also set
`IncludeExoticCandidates = true`. A custom `Catalog` can restrict recognition
to exactly the scale definitions required by an application.

### MIDI and tuning

```csharp
using Enaxos.MusicTheory.Midi;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Tuning;

var concertA = Note.Parse("A4");
var frequency = new EqualTemperament12().GetFrequency(concertA); // 440 Hz
var midiNumber = MidiNote.ToNumber(concertA);                    // 69
```

## Contextual harmony in 2.0.1

The new analyses return musical values such as chord degrees, observed notes,
proposed resolutions, and the indices of chords within the progression. Format
the results in English or French independently of the choice of letter names or
fixed do.

```csharp
using Enaxos.MusicTheory.Presentation;
using Enaxos.MusicTheory.Tonality;

var home = MusicalKey.Parse("C");
var target = MusicalKey.Parse("G");
var start = HarmonicChord.Parse("C").Chord;
var paths = Modulations.Suggest(home, target, startingChord: start);

var explanation = HarmonyExplanationFormatter.Format(paths[0], new HarmonyExplanationOptions
{
    Language = ExplanationLanguage.French,
    NoteNaming = NoteNaming.LetterNames,
});
// Passage possible de C majeur à G majeur : C → Am → D7 → G.
// Am relie le degré vi de la tonalité de départ au degré ii de la tonalité d’arrivée.
```

| API | Inputs and results |
| --- | --- |
| `Cadences.Analyze`, `Cadences.Suggest` | Analyze ordered chords in a key or propose a cadence with optional preparation, bass, and soprano. Supply phrase-end indices to identify actual closure. |
| `ModalInterchange.Compare`, `Suggest`, `Analyze` | Compare scales on the same written tonic. Find borrowed triads or sevenths, source modes, and possible chromatic lines through neighboring chords. |
| `SecondaryDominants.Analyze`, `Suggest` | Identify or construct the dominant of a diatonic target. An observed successor helps establish whether it reaches the target. |
| `Modulations.FindPivots`, `Suggest` | Find common chords between scales or propose a route between keys using a diatonic pivot, a borrowed pivot, or the target dominant. |
| `VoiceLeading.Analyze`, `Suggest`, `SuggestResolutions` | Find common tones and voice tendencies. With a voiced starting chord, rank target realizations using bass, soprano, range, and movement constraints. |
| `TonalCenters.Analyze`, `AnalyzeMelody`, `FindCompatibleKeys` | Rank tonal interpretations of a progression, an ordered melody, or an unordered pitch collection. Phrase endings and authentic arrivals provide context for a possible change of key. |
| `Harmonization.Suggest`, `SuggestProgressions` | Harmonize one pitch, an ordered group of notes, or a melody supplied in harmonic slots. Reharmonize an existing progression with optional preservation of bass, function, or cadences. |

`HarmonicChord.Parse` accepts invariant chord symbols. An identified
`Chord` can be paired with observed outer voices. `RecognizePitches` returns the
possible exact readings of an unordered set, and `RecognizeNotes` includes the
observed bass and soprano. Progression and phrase indices are zero-based.

Scores and candidate rankings are heuristic. Identical notes can support more
than one key or chord, and a dominant-to-tonic arrival can be temporary. The
results keep the musical evidence available for the application to inspect.

The 2.0.1 package retains the 1.x public API for .NET 10 applications. The legacy
`MusicFormatter` uses the published 1.x French default. The new
`HarmonyExplanationFormatter` defaults to English prose and letter names per
call. The release workflow compares the .NET 10 assembly with the published
1.2.0 and 1.2.5 assemblies and runs a .NET 10 client compiled against 1.2.5
with the new assembly.

## Built-in scale catalog

Every definition below can be constructed with `Scale.Create(tonic, definition)`.
The default recognition catalog contains the 21 modal definitions marked
**default**. Add `IncludePentatonicCandidates` and/or
`IncludeExoticCandidates` to extend it; together, they make all 48 definitions
below searchable.

| Family | Scale definitions | Recognition |
| --- | --- | --- |
| Major modes | Ionian (major), Dorian, Phrygian, Lydian, Mixolydian, Aeolian (natural minor), Locrian | **default** |
| Harmonic minor | Harmonic minor, and its modes 2 through 7 (`mode.harmonic-minor.1` to `.7`) | **default** |
| Ascending melodic minor | Ascending melodic minor, and its modes 2 through 7 (`mode.melodic-minor.1` to `.7`) | **default** |
| Pentatonic | Major pentatonic, minor pentatonic | `IncludePentatonicCandidates` |
| Symmetric and jazz | Whole tone, octatonic whole-half, octatonic half-whole, augmented | `IncludeExoticCandidates` |
| Blues and bebop | Minor blues, major blues, dominant bebop, major bebop, Dorian bebop | `IncludeExoticCandidates` |
| Rare major/minor families | Harmonic major, double harmonic major, Hungarian minor, Ukrainian Dorian, Neapolitan major, Neapolitan minor | `IncludeExoticCandidates` |
| Westernized oriental | Persian, Arabian, Spanish Phrygian, Oriental, Egyptian | `IncludeExoticCandidates` |
| Japanese pentatonic | Hirajoshi, Insen, Iwato, Yo, Kumoi | `IncludeExoticCandidates` |

`StandardScales` also exposes the equivalent named definitions `Major`,
`NaturalMinor`, `HarmonicMinor`, and `MelodicMinorAscending`; the recognition
catalog uses the modal identifiers shown above so that a candidate's modal
interpretation remains explicit. `ExoticScales.All` and `ModeCatalog.Standard`
provide the corresponding programmatic catalogs.

## Repository Structure

- `src/Enaxos.MusicTheory`: library with no third-party runtime dependencies;
- `tests/Enaxos.MusicTheory.Tests`: behavior tests;
- `docs/`: normative project documents.

## License

This repository is public, but its code is not open source. Private use is
permitted without restriction. Commercial use and any modification require the
author's prior written permission. Redistribution also requires permission.

See [LICENSE.MD](LICENSE.MD) for the complete terms.
