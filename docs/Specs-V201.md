# Spécifications MusicTheory 2.0.1

[English version](Specs-V201.EN.md)

Cette spécification décrit les analyses et les propositions harmoniques ajoutées en 2.0.1, leur rendu bilingue et les conditions de mise à jour du paquet. Les exemples utilisent des symboles d’accords invariants comme `Dm7` et `F#`, même lorsque les explications sont en français.

## Conventions des nouvelles analyses

| Entrée | Information disponible |
| --- | --- |
| `HarmonicChord.Parse("G7")` | Accord identifié. La basse et le soprano restent inconnus. |
| `new HarmonicChord(chord, bass, soprano)` | Accord identifié et voix extrêmes fournies séparément. Chaque voix est facultative. |
| `HarmonicChord.FromRealization(realization)` | Accord identifié, avec les notes la plus grave et la plus aiguë de la réalisation comme voix extrêmes. |
| `HarmonicChord.RecognizePitches(pitches)` | Lectures d’un ensemble de hauteurs sans ordre ni octave. Chaque lecture couvre toutes les notes de l’accord, avec correspondances enharmoniques possibles. Un même ensemble peut donner `C6` et `Am7` pour `{C, E, G, A}`. |
| `HarmonicChord.RecognizeNotes(notes, options)` | Lectures classées de notes avec octaves. La basse et le soprano observés accompagnent chaque lecture. |
| `MelodyNote` | Hauteur écrite ou note absolue, poids relatif positif et fini, accent facultatif. Le poids vaut `1` et la note est accentuée par défaut. |

Les indices d’accords, de pivots et de fins de phrase commencent à zéro. Une fin de phrase désigne l’indice de son dernier accord. Les degrés musicaux commencent à un. Lorsqu’un résultat contient un `FormulaDegree` de fondamentale, son altération est mesurée par rapport à la gamme majeure de la tonique. Par exemple, `A♭` est le degré `♭6` de `C`.

Les fonctions d’analyse renvoient des résultats structurés que l’appelant peut examiner ou afficher. Une liste vide signifie qu’aucun résultat ne satisfait les critères de l’appel. Les scores servent à classer les candidats d’un même appel. Une lecture étayée par la basse, le soprano ou une fin de phrase peut être plus précise qu’une lecture obtenue à partir des seuls symboles.

Les exemples ci-dessous utilisent cette préparation commune.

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

`Cadences.Analyze` reçoit une tonalité majeure ou mineure et une suite d’accords observés. Avec `phraseEnds`, l’analyse examine les paires qui se terminent aux indices indiqués. Avec `phraseEnds = null`, elle examine toutes les paires adjacentes et signale des motifs cadentiels possibles. Une liste de fins vide sélectionne zéro paire.

| Valeur de `CadenceKind` | Critère |
| --- | --- |
| `Authentic` | Dominante vers tonique, avec des informations de basse ou de soprano insuffisantes pour une qualification plus précise. |
| `PerfectAuthentic` | Dominante et tonique à l’état fondamental. Le soprano final est sur la tonique. |
| `ImperfectAuthentic` | Dominante vers tonique, avec un renversement constaté ou un soprano final sur un autre degré. |
| `Half` | Un accord qui n’est pas la dominante conduit à la dominante. |
| `Deceptive` | La dominante conduit à un accord qui contient la triade du sixième degré de la tonalité. |
| `Plagal` | La sous-dominante majeure ou mineure conduit à la tonique. |

`Cadences.Suggest` reçoit la tonalité, le type souhaité et, facultativement, un accord initial, une basse finale et un soprano final. L’accord initial peut servir de premier accord de la cadence ou de préparation selon le type demandé. La proposition indique les deux accords cadentiels, leurs degrés et leurs indices. Si elle commence par un accord préparatoire, celui-ci figure dans `Preparation`. Des voix finales incompatibles avec l’accord d’arrivée ou le type demandé donnent une liste vide.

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

`cadence` est une cadence parfaite, `V⁷ → I`, aux indices `1–2`, avec `IsPhraseEnding = true`. La proposition donne `Dm7 → G7 → C`, où `Dm7` est la préparation. Avec les seuls symboles `G7` et `C` et sans fin déclarée, l’analyse identifie un motif `Authentic` avec `IsPhraseEnding = false`.

## 2. Modes parallèles, emprunts et accords de septième

`ModalInterchange.Compare(home, parallel)` compare deux gammes sur la même tonique écrite. Le résultat indique les notes communes et, pour chaque degré modifié, les hauteurs avant et après. Une liste vide d’un côté signale un degré absent de cette gamme. La comparaison accepte aussi des collections de tailles différentes.

`ModalInterchange.Suggest` reçoit la gamme de référence et, facultativement, les gammes parallèles à explorer. Par défaut, il parcourt les sept modes issus de la gamme majeure. Les gammes sources de l’emprunt doivent posséder sept degrés numérotés de 1 à 7. Le paramètre `sevenths` sélectionne des accords de septième à la place des triades. Les accords voisins servent au classement et à la recherche de lignes chromatiques. La note de mélodie, si elle est renseignée, doit être une note écrite de l’accord proposé.

Un accord emprunté contient au moins une note étrangère à la gamme de référence. Le résultat comprend son mode source, le degré de sa fondamentale, ses notes étrangères et les mouvements chromatiques possibles. Une ligne complète relie une note de l’accord précédent, une note empruntée et une note de l’accord suivant, par demi-tons dans la même direction. `ModalInterchange.Analyze` part d’un accord connu et peut conserver plusieurs modes sources plausibles.

`ScaleHarmony.GetDiatonicSevenths(scale)` empile quatre notes par tierces de gamme sur chacun des sept degrés. Il renvoie sept `ScaleChord` avec leur degré, leurs notes et leur qualité. La gamme doit avoir les degrés 1 à 7. Le formatage des chiffres romains de ces accords ajoute l’indication `7`.

```csharp
var parallel = ModalInterchange.Compare(cIonian, cAeolian);
var borrowed = ModalInterchange.Suggest(
    cIonian, from: [cAeolian], previous: Ch("F"), next: Ch("C"),
    melody: SpelledPitch.Parse("Ab"))[0];
var sevenths = ScaleHarmony.GetDiatonicSevenths(cIonian);
```

La comparaison donne `3 → ♭3`, `6 → ♭6` et `7 → ♭7`. Le premier emprunt est `Fm`, degré `iv`, et la ligne `A → A♭ → G` explique son insertion entre `F` et `C`. Les septièmes de la gamme sont `Cmaj7, Dm7, Em7, Fmaj7, G7, Am7, Bø7`.

## 3. Dominantes secondaires

`SecondaryDominants.Analyze` reçoit une tonalité et soit une progression, soit un accord avec son successeur facultatif. La cible doit être une triade diatonique majeure ou mineure autre que la tonique, ou un accord qui contient cette triade sur la même fondamentale. Une dominante entièrement diatonique n’est retenue que si elle contient sa septième mineure et atteint immédiatement sa cible.

Le résultat distingue la cible attendue de la résolution observée avec `Target` et `ResolvesToTarget`. Il indique le degré de la cible, sa sensible et l’indice de l’accord analysé. `ReturnsToHome` est vrai lorsque la cible est aussitôt suivie de la dominante puis de la tonique de départ. `SecondaryDominants.Suggest` reçoit la cible sous forme d’accord ou de degré et propose une septième de dominante par défaut. En demandant `seventh: false`, l’appelant obtient une triade majeure. Une cible non admissible donne `null`.

```csharp
var applied = SecondaryDominants.Analyze(
    cMajor, Progression("D7", "G", "G7", "C")).Single();
```

`D7` est lu comme `V⁷/V`, avec `F♯` comme sensible de `G`. La résolution est observée, puis `G7 → C` ramène à la tonalité de départ. Pour `D7` seul, `G` reste la cible attendue et `ResolvesToTarget` vaut `false`.

## 4. Accords pivots et chemins de modulation

`Modulations.FindPivots(from, to, sevenths)` recherche des triades, ou des accords de septième si demandé, communs à deux gammes précises. Une lecture commune requiert la même fondamentale et les mêmes notes écrites. Le résultat indique le degré de la fondamentale dans chaque gamme.

`Modulations.Suggest` reçoit une tonalité de départ et une tonalité cible. Le choix d’une tonique cible sans mode explore le majeur et le mineur. Avec deux tonalités précises, l’appelant peut choisir le type de cadence d’arrivée et demander des pivots en accords de septième.

| Stratégie | Principe |
| --- | --- |
| `DiatonicPivot` | Un accord commun aux deux gammes sert de pivot. C’est la stratégie par défaut. |
| `BorrowedPivot` | Le pivot provient d’un mode parallèle à la tonalité de départ et appartient à la gamme cible. |
| `DirectDominant` | La dominante de la tonalité cible prépare directement sa tonique. |

L’accord de départ facultatif compte dans le nombre maximal d’accords, qui vaut quatre par défaut. Si `heldPitch` est fourni, la note écrite doit être présente dans chaque accord du chemin. Une cadence d’arrivée doit finir sur la tonique cible. Une demi-cadence ou une cadence rompue est donc une valeur invalide pour `arrival`. La stratégie directe donne une liste vide si l’arrivée demandée est plagale.

```csharp
var path = Modulations.Suggest(
    cMajor, gMajor, startingChord: Ch("C"), maxChords: 4)[0];
```

La progression proposée est `C → Am → D7 → G`. `Am` sert de pivot à l’indice `1`. Il vaut `vi` en do majeur et `ii` en sol majeur. L’arrivée `D7 → G` occupe les indices `2–3`. La proposition décrit comment préparer le nouveau centre. L’analyse d’une progression observée utilise la suite et les limites de phrase pour déterminer si ce centre s’établit.

## 5. Conduite des voix et résolutions

`VoiceLeading.Analyze` accepte deux accords identifiés ou deux réalisations ayant le même nombre de voix. Les accords identifiés suffisent pour trouver les notes communes et les résolutions possibles. Avec deux réalisations, le résultat inclut le mouvement signé de chaque voix en demi-tons. Les résolutions couvertes sont la sensible vers sa tonique et la septième de dominante vers le degré écrit immédiatement inférieur, si l’accord cible le contient. `VoiceLeading.SuggestResolutions` peut partir d’un accord dominant et de la tonalité pour proposer ses destinations.

`VoiceLeading.Suggest` reçoit une réalisation de départ et un accord cible. La tonalité et les contraintes de réalisation sont facultatives. La recherche conserve le nombre et l’ordre des voix, de la basse au soprano.

| Option | Défaut et effet |
| --- | --- |
| `Bass`, `Soprano`, `Ranges` | Facultatifs. Les tessitures sont inclusives et suivent l’ordre des voix. |
| `MaximumSemitoneMotion` | `12`, dans l’intervalle `0–24`. |
| `RequireAllChordTones` | `true`. Un accord qui demande plus de notes distinctes que de voix donne une liste vide. |
| `AvoidParallelPerfectIntervals` | `false`. L’option exclut les quintes, octaves et unissons parallèles entre voix en mouvement. |
| `MaximumResults` | `5`, dans l’intervalle `1–100`. La recherche accepte une à huit voix. |

Les suggestions sont classées par coût croissant. Le coût additionne les déplacements en demi-tons et pénalise les résolutions attendues qui ne sont pas exécutées. Le résultat donne la réalisation, son renversement, ses mouvements et les tendances harmoniques qui permettent de l’évaluer.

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

Parmi les positions proposées, `[C2, G3, C4, E4]` réalise `B3 → C4` et `F4 → E4`. Le coût de cette position est `14`, soit `7 + 5 + 1 + 1` demi-tons sans pénalité.

## 6. Centres tonals

`TonalCenters.Analyze` reçoit une progression ordonnée. Les fins de phrase, la tonalité de départ et l’armure sont facultatives. Les fins déclarées délimitent les régions. En leur absence, des arrivées de septième de dominante sur une tonique peuvent proposer des limites. L’armure et la tonalité de départ orientent le classement. Les accords, les dominantes appliquées et les arrivées en fin de phrase peuvent faire ressortir une autre tonalité.

Chaque `TonalRegion` contient les indices de début et de fin inclusifs, les tonalités candidates classées, les indices musicaux attachés aux accords et, le cas échéant, un pivot et les tonicisations résolues. `IsAmbiguous` signale des scores proches ou une arrivée brève sans confirmation de fin de phrase. Le nombre maximal de candidats par région vaut trois par défaut.

`TonalCenters.AnalyzeMelody` classe les tonalités à partir de notes ordonnées, avec poids et accent facultatifs. Si les deux dernières notes ont un registre connu, une arrivée de la sensible exige une montée réelle d’un demi-ton. `TonalCenters.FindCompatibleKeys` accepte des hauteurs sans ordre et compare leur compatibilité avec plusieurs tonalités. Les deux appels mélodiques renvoient les notes compatibles et les notes hors collection pour chaque candidat, avec un maximum de six par défaut.

```csharp
var regions = TonalCenters.Analyze(
    Progression("C", "Dm7", "G7", "C", "Dm", "E7", "Am", "Dm", "E7", "Am"),
    phraseEnds: [3, 9]);
```

La région `0–3` est classée en do majeur. La région `4–9` est classée en la mineur, avec `Dm` comme pivot possible à l’indice `4`. Les arrivées `E7 → Am` et la sensible `G♯` appuient la seconde lecture.

## 7. Harmonisation et réharmonisation

`Harmonization.Suggest` harmonise une hauteur isolée, une note avec octave ou des notes ordonnées qui doivent partager un accord. Avec une tonalité précise, les accords précédent et suivant peuvent orienter le classement. Avec une gamme précise, l’appel utilise sa collection harmonique et peut laisser le rôle tonal à `Other`, par exemple en mode dorien.

`Harmonization.SuggestProgressions` reçoit une mélodie déjà découpée aux changements d’accord, une grille existante ou les deux. Si les deux entrées sont présentes, chaque accord de la grille correspond à un seul groupe de notes. `fixedChords` fixe certains accords de la grille par indice. `phraseEnds` indique les arrivées souhaitées et les fins de phrase à examiner pour une éventuelle préservation des cadences.

| Option | Défaut et effet |
| --- | --- |
| `IncludeSevenths` | `true`. Ajoute les accords de septième à la palette de triades. |
| `IncludeBorrowedChords` | `false`. Ouvre la palette aux emprunts modaux. |
| `AllowNonChordTones` | `true`. Peut traiter certaines notes comme notes de passage, appoggiatures ou retards si le mouvement mélodique le permet. |
| `PreserveBass` | `false`. Conserve une basse connue sous forme de note absolue requise pour le résultat. |
| `PreserveFunction` | `false`. Conserve la catégorie harmonique de chaque accord remplacé. |
| `PreserveCadences` | `false`. Conserve les deux accords d’une cadence reconnue dans la grille aux fins de phrase déclarées. |
| `MaximumResults` | `8`, dans l’intervalle `1–50`. |

Un résultat donne, pour chaque accord, son degré, son rôle tonal, la lecture de chaque note mélodique, le degré d’une note d’accord et le score relatif. La basse exigée et le mode d’emprunt figurent dans le résultat quand ils sont connus. Un chemin d’harmonisation contient ces résultats dans l’ordre des groupes mélodiques.

```csharp
var harmony = Harmonization.Suggest(
    cMajor, Note.Parse("E4"), previous: Ch("C"), next: Ch("G7"));
```

`Fmaj7` arrive en tête et prépare la dominante, avec `E4` comme septième majeure. `Am` et `C` sont aussi des candidats. La note y joue respectivement le rôle de quinte et de tierce.

## 8. Explications bilingues

`HarmonyExplanationFormatter.Format` reçoit un résultat structuré d’analyse ou de proposition. Les surcharges couvrent les cadences, les comparaisons de gammes, les emprunts, les dominantes secondaires, les chemins de modulation, les analyses de conduite des voix, les régions tonales, les candidats mélodiques et les accords d’harmonisation. Pour détailler un chemin d’harmonisation, l’appelant formate chaque accord de `HarmonizationPath.Chords`.

| Option par appel | Choix | Défaut |
| --- | --- | --- |
| `Language` | `English` ou `French` | `English` |
| `NoteNaming` | `LetterNames` ou `FixedDo` | `LetterNames` |
| `Accidentals` | `Unicode` ou `Ascii` | `Unicode` |

Le choix de langue règle la prose et le vocabulaire harmonique. Le choix de notation règle les notes, les fondamentales et les toniques affichées. Le même résultat peut être rendu plusieurs fois avec des options différentes, y compris dans des appels concurrents.

```csharp
var explanation = HarmonyExplanationFormatter.Format(applied, new HarmonyExplanationOptions
{
    Language = ExplanationLanguage.French,
    NoteNaming = NoteNaming.LetterNames,
});
```

Le texte commence par « D7 (V⁷/V) se résout sur G. F♯ est la sensible de G. » Avec `FixedDo`, il commence par « Ré7 (V⁷/V) se résout sur Sol. Fa♯ est la sensible de Sol. »

## 9. Paquet et critères de vérification

- Le paquet `Enaxos.MusicTheory` porte la version `2.0.1` et contient exclusivement la cible `net10.0`. Les applications .NET 8 peuvent continuer à utiliser les paquets 1.x publiés.
- Les membres publics des versions 1.2.0 et 1.2.5 restent disponibles dans l’assembly 2.0.1. Le workflow de publication compare les assemblies avec ApiCompat et exécute sur .NET 10 un client compilé contre la 1.2.5 avec le nouvel assembly.
- Les tests de domaine vérifient les lectures ambiguës, les fins de phrase, les degrés chromatiques, les cibles de dominantes secondaires, les pivots, la conduite des voix, les rangs tonals et la préservation des contraintes d’harmonisation.
- Les tests de présentation vérifient les quatre combinaisons de langue et de notation, les altérations ASCII et le rendu concurrent.
