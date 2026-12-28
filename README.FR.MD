# Enaxos MusicTheory

[English version](README.MD)

Bibliothèque .NET 10 indépendante pour représenter et analyser des notions de
théorie musicale tout en conservant l’orthographe des notes.

## Paquet NuGet

`Enaxos.MusicTheory` est disponible sur [NuGet.org](https://www.nuget.org/packages/Enaxos.MusicTheory).

```powershell
dotnet add package Enaxos.MusicTheory --version 2.0.1
```

Le paquet peut aussi être installé depuis le [gestionnaire de paquets NuGet](https://www.nuget.org/packages/Enaxos.MusicTheory) ou référencé directement :

```xml
<PackageReference Include="Enaxos.MusicTheory" Version="2.0.1" />
```

## Documentation

- Les [spécifications de MusicTheory 2.0.1](docs/Specs-V201.md) décrivent les fonctions d’harmonie contextuelle, leurs exemples, les explications bilingues et les prérequis .NET 10.
- La référence complète de l’API publique 2.0.1 est disponible en anglais, au format [Markdown](docs/API%20FULL%20DOC.md) ou [HTML](docs/API%20FULL%20DOC.html). Le marqueur **[V2]** identifie les types et les membres ajoutés en 2.x.
- Les [spécifications du domaine](docs/DOMAIN_SPECIFICATION.FR.md) et le [contrat d’API 1.2.5](docs/PUBLIC_API_PROPOSAL.FR.md) documentent les règles et l’API d’origine. La démarche de réécriture *clean-room* et les références indépendantes sont consignées dans [PROVENANCE.md](PROVENANCE.md).

## Fonctionnalités

- notes, hauteurs, altérations et équivalences enharmoniques ;
- intervalles et transpositions respectant l’orthographe diatonique ;
- construction de gammes, de modes et de pentatoniques ;
- tonalités, armures et fonctions harmoniques ;
- construction d’accords, renversements et reconnaissance d’accords ou de gammes ;
- cercle des quintes et géométrie de présentation ;
- tempérament égal à douze sons et conversion MIDI ;
- formatage musical français ou américain.

## Prérequis

Le paquet NuGet 2.0.1 cible `net10.0`. Les paquets 1.x publiés restent
disponibles pour les projets .NET 8. La bibliothèque et les tests se compilent
avec le SDK .NET 10 sélectionné par `global.json`.

## Compiler et tester

```powershell
dotnet build Enaxos.MusicTheory.sln --configuration Release -m:1
dotnet test Enaxos.MusicTheory.sln --no-build --configuration Release -m:1
```

## Exemples

### Construire une gamme et un accord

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

### Reconnaître un accord et son renversement

Le reconnaisseur renvoie des candidats classés, préserve les orthographes
observées quand cela est possible et utilise la note la plus grave comme indice
de renversement.

```csharp
using Enaxos.MusicTheory.Analysis;
using Enaxos.MusicTheory.Primitives;

var notes = new[] { Note.Parse("E4"), Note.Parse("G4"), Note.Parse("C5") };

if (ChordRecognizer.TryRecognizeBest(notes, out var candidate))
{
    Console.WriteLine(candidate.Chord.Symbol);     // C
    Console.WriteLine(candidate.InversionNumber);  // 1 (premier renversement)
    Console.WriteLine(candidate.Confidence);       // 103 / 105
}
```

`ChordRecognizer.Recognize` reconnaît toutes les définitions d’accords
standards : triades majeure, mineure, diminuée et augmentée ; `sus2` et `sus4` ;
sixtes majeure et mineure ; septièmes de dominante, majeure, mineure,
semi-diminuée et diminuée ; ainsi que neuvièmes, onzièmes et treizièmes de
dominante, majeures et mineures. Utilisez `ChordRecognitionOptions` pour
autoriser des notes absentes ou ajoutées, limiter les résultats ou désactiver
la correspondance enharmonique.

### Reconnaître une gamme

Les candidats de gamme exposent les hauteurs correspondantes, absentes et hors
gamme, ainsi que leur score et leur probabilité relative. Par défaut, la
reconnaissance parcourt les modes majeurs et les sept modes des gammes mineures
harmonique et mélodique ascendante. Les catalogues pentatoniques et exotiques
sont optionnels.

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

Pour parcourir tout l’espace de recherche intégré, définissez également
`IncludeExoticCandidates = true`. Un `Catalog` personnalisé permet de
restreindre la reconnaissance aux définitions de gammes requises par une
application.

### MIDI et tempérament

```csharp
using Enaxos.MusicTheory.Midi;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Tuning;

var concertA = Note.Parse("A4");
var frequency = new EqualTemperament12().GetFrequency(concertA); // 440 Hz
var midiNumber = MidiNote.ToNumber(concertA);                    // 69
```

## Analyse harmonique contextuelle en 2.0.1

Les nouvelles analyses renvoient des données musicales structurées, comme les
degrés, les notes observées, les résolutions proposées et la position des accords
dans la progression. La langue des explications et la notation des notes se
choisissent indépendamment.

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

| API | Entrées et résultats |
| --- | --- |
| `Cadences.Analyze`, `Cadences.Suggest` | Analyse d’une suite d’accords ou proposition d’une cadence avec préparation, basse et soprano facultatifs. Les positions des fins de phrase permettent de situer les cadences observées. |
| `ModalInterchange.Compare`, `Suggest`, `Analyze` | Comparaison de gammes sur la même tonique écrite. Recherche de triades ou de septièmes empruntées, de leurs modes d’origine et des mouvements chromatiques possibles. |
| `SecondaryDominants.Analyze`, `Suggest` | Identification ou construction de la dominante d’un degré diatonique. L’accord suivant, lorsqu’il est connu, permet de vérifier que la cible est atteinte. |
| `Modulations.FindPivots`, `Suggest` | Recherche d’accords communs entre deux gammes ou proposition d’une modulation par accord pivot diatonique, pivot emprunté ou dominante de la tonalité cible. |
| `VoiceLeading.Analyze`, `Suggest`, `SuggestResolutions` | Notes communes, résolutions attendues et, avec un accord de départ réalisé, positions cibles classées par mouvements. La basse, le soprano et les tessitures peuvent être imposés. |
| `TonalCenters.Analyze`, `AnalyzeMelody`, `FindCompatibleKeys` | Classement des tonalités possibles d’une progression, d’une mélodie ordonnée ou d’un ensemble de notes. Les fins de phrase et les arrivées sur la tonique renseignent sur les changements de centre. |
| `Harmonization.Suggest`, `SuggestProgressions` | Harmonisation d’une note isolée, d’un groupe de notes ou d’une mélodie découpée aux changements d’accord. Réharmonisation possible en conservant la basse, la fonction ou certaines cadences. |

`HarmonicChord.Parse` accepte les symboles d’accord invariants. Un `Chord`
identifié peut être associé aux voix extrêmes observées. `RecognizePitches`
renvoie les lectures exactes d’un ensemble de notes et `RecognizeNotes` conserve
la basse et le soprano observés. Les indices d’accords et de fins de phrase
commencent à zéro.

Les classements sont heuristiques. Les mêmes notes peuvent correspondre à
plusieurs tonalités ou accords, et une arrivée dominante–tonique peut être
temporaire. Les résultats exposent les indices musicaux pour que l’application
puisse les présenter ou les examiner.

Le paquet 2.0.1 conserve l’API publique 1.x pour les applications .NET 10. L’ancien
`MusicFormatter` utilise le défaut français de la version publiée 1.x. Le
nouveau `HarmonyExplanationFormatter` utilise par défaut des explications en
anglais et des noms en lettres, avec des réglages par appel. Le workflow de
publication compare l’assembly .NET 10 aux assemblies publiés en 1.2.0 et 1.2.5,
puis exécute avec le nouvel assembly un client .NET 10 compilé contre la 1.2.5.

## Catalogue de gammes intégré

Chaque définition ci-dessous peut être construite avec
`Scale.Create(tonic, definition)`. Le catalogue de reconnaissance par défaut
contient les 21 définitions modales marquées **par défaut**. Ajoutez
`IncludePentatonicCandidates` et/ou `IncludeExoticCandidates` pour l’étendre ;
ensemble, ces options rendent les 48 définitions ci-dessous recherchables.

| Famille | Définitions de gammes | Reconnaissance |
| --- | --- | --- |
| Modes majeurs | Ionien (majeur), dorien, phrygien, lydien, mixolydien, éolien (mineur naturel), locrien | **par défaut** |
| Mineure harmonique | Mineure harmonique et ses modes 2 à 7 (`mode.harmonic-minor.1` à `.7`) | **par défaut** |
| Mineure mélodique ascendante | Mineure mélodique ascendante et ses modes 2 à 7 (`mode.melodic-minor.1` à `.7`) | **par défaut** |
| Pentatoniques | Pentatonique majeure, pentatonique mineure | `IncludePentatonicCandidates` |
| Symétriques et jazz | Par tons entiers, octatonique ton-demi-ton, octatonique demi-ton-ton, augmentée | `IncludeExoticCandidates` |
| Blues et bebop | Blues mineure, blues majeure, bebop dominante, bebop majeure, bebop dorienne | `IncludeExoticCandidates` |
| Familles majeure/mineure rares | Majeure harmonique, majeure double harmonique, mineure hongroise, dorienne ukrainienne, majeure napolitaine, mineure napolitaine | `IncludeExoticCandidates` |
| Orientales occidentalisées | Persane, arabe, phrygienne espagnole, orientale, égyptienne | `IncludeExoticCandidates` |
| Pentatoniques japonaises | Hirajoshi, Insen, Iwato, Yo, Kumoi | `IncludeExoticCandidates` |

`StandardScales` expose aussi les définitions nommées équivalentes `Major`,
`NaturalMinor`, `HarmonicMinor` et `MelodicMinorAscending` ; le catalogue de
reconnaissance utilise les identifiants modaux indiqués ci-dessus afin de rendre
explicite l’interprétation modale d’un candidat. `ExoticScales.All` et
`ModeCatalog.Standard` fournissent les catalogues programmatiques correspondants.

## Structure du dépôt

- `src/Enaxos.MusicTheory` : bibliothèque sans dépendance d’exécution tierce ;
- `tests/Enaxos.MusicTheory.Tests` : tests de comportement ;
- `docs/` : documents normatifs du projet.

## Licence

Ce dépôt est public mais son code n’est pas open source. L’utilisation privée
est autorisée sans restriction. Toute utilisation commerciale et toute
modification nécessitent l’autorisation préalable et écrite de l’auteur. La
redistribution est également soumise à autorisation.

Consultez les conditions complètes dans [LICENSE.FR.MD](LICENSE.FR.MD).
