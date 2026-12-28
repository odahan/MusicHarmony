# Enaxos.MusicTheory 2.0.1 — Full Public API

This document describes the complete public API exposed by `Enaxos.MusicTheory` version **2.0.1** (`net10.0`).

## Conventions

- Musical spelling is significant unless a member explicitly states that comparison is enharmonic.
- Collection properties are immutable views unless stated otherwise.
- Degree and interval numbers are one-based; collection indexes and inversion numbers are zero-based.
- All invariant parsers use English letter names. Localized output is handled by the presentation API.
- Optional parameter defaults are shown in signatures.
- **[V2]** marks types and members added in the 2.x API. Unmarked entries are available in 1.2.5.

## Namespaces

- [`Enaxos.MusicTheory.Analysis`](#enaxosmusictheoryanalysis)
- [`Enaxos.MusicTheory.Circle`](#enaxosmusictheorycircle)
- [`Enaxos.MusicTheory.Formulas`](#enaxosmusictheoryformulas)
- [`Enaxos.MusicTheory.Geometry`](#enaxosmusictheorygeometry)
- [`Enaxos.MusicTheory.Harmony`](#enaxosmusictheoryharmony)
- [`Enaxos.MusicTheory.Intervals`](#enaxosmusictheoryintervals)
- [`Enaxos.MusicTheory.Midi`](#enaxosmusictheorymidi)
- [`Enaxos.MusicTheory.Presentation`](#enaxosmusictheorypresentation)
- [`Enaxos.MusicTheory.Primitives`](#enaxosmusictheoryprimitives)
- [`Enaxos.MusicTheory.Scales`](#enaxosmusictheoryscales)
- [`Enaxos.MusicTheory.Tonality`](#enaxosmusictheorytonality)
- [`Enaxos.MusicTheory.Tuning`](#enaxosmusictheorytuning)

## `Enaxos.MusicTheory.Analysis`

### `ChordRecognitionCandidate`

Describes one recognized chord candidate and the evidence used to rank it.

**Declaration**

```csharp
public sealed class ChordRecognitionCandidate
```

#### Properties

- `public IReadOnlyList<SpelledPitch> AddedPitches { get; }`
  Gets input pitches not explained by the candidate chord.

- `public Chord Chord { get; }`
  Gets the candidate chord.

- `public double Confidence { get; }`
  Gets the score normalized to the inclusive range 0 through 1.

- `public int? InversionNumber { get; }`
  Gets the zero-based bass chord-tone index, or null when the bass is not a chord tone.

- `public IReadOnlyList<SpelledPitch> MissingPitches { get; }`
  Gets candidate chord tones absent from the input.

- `public double Score { get; }`
  Gets the deterministic heuristic ranking score; larger values are better.

- `public SpelledPitch? BassPitch { get; }`
  Gets the recognized bass spelling, or null when the bass is not a chord tone.

- `public IReadOnlyList<SpelledPitch> RecognizedPitches { get; }`
  Gets recognized chord tones using observed spellings when possible, in formula order.

### `ChordRecognitionOptions`

Configures chord matching, tolerated discrepancies, and result truncation.

**Declaration**

```csharp
public sealed class ChordRecognitionOptions
```

#### Constructors

- `public ChordRecognitionOptions()`
  Creates a new ChordRecognitionOptions instance.

#### Properties

- `public bool AllowAddedTones { get; init; }`
  Gets whether observed pitches outside a candidate chord are tolerated.

- `public bool AllowEnharmonicEquivalence { get; init; }`
  Gets whether pitches with different spellings may match by pitch class.

- `public bool AllowMissingTones { get; init; }`
  Gets whether candidates may omit expected chord tones.

- `public int MaximumResults { get; init; }`
  Gets the maximum number of ranked candidates returned.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(ChordRecognitionOptions? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ChordRecognitionOptions? left, ChordRecognitionOptions? right)`
  Determines whether two values are equal.

- `public static bool operator !=(ChordRecognitionOptions? left, ChordRecognitionOptions? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `ChordRecognizer`

Ranks standard chord definitions against observed absolute notes.

**Declaration**

```csharp
public static class ChordRecognizer
```

#### Methods

- `public static IReadOnlyList<ChordRecognitionCandidate> Recognize(IEnumerable<Note> notes, ChordRecognitionOptions? options = null)`
  Recognizes chord candidates from notes, using the lowest note as inversion evidence.

- `public static bool TryRecognizeBest(IEnumerable<Note> notes, out ChordRecognitionCandidate? candidate, ChordRecognitionOptions? options = null)`
  Attempts to return the highest-ranked chord candidate recognized from notes.

- `public static IReadOnlyList<ChordRecognitionCandidate> Recognize(Chord chord, ChordRecognitionOptions? options = null)`
  Recognizes candidates from a chord's canonical close root-position realization.

### `ScaleRecognitionCandidate`

Describes one scale candidate, its pitch comparison, and its transparent score breakdown.

**Declaration**

```csharp
public sealed class ScaleRecognitionCandidate
```

#### Properties

- `public IReadOnlyList<SpelledPitch> MatchedPitches { get; }`
  Gets observed pitches matched enharmonically by the scale.

- `public IReadOnlyList<SpelledPitch> MissingPitches { get; }`
  Gets scale pitches absent from the observation.

- `public IReadOnlyList<SpelledPitch> OutsidePitches { get; }`
  Gets observed pitches that do not belong to the scale.

- `public double RelativeProbability { get; }`
  Gets this candidate's softmax probability relative to the returned result set.

- `public Scale Scale { get; }`
  Gets the realized candidate scale.

- `public double Score { get; }`
  Gets the sum of the named weighted score factors.

- `public IReadOnlyDictionary<string, double> ScoreFactors { get; }`
  Gets the immutable named contributions whose sum is `Score`.

### `ScaleRecognitionOptions`

Configures the scale catalog, score model, filtering, and probability conversion.

**Declaration**

```csharp
public sealed class ScaleRecognitionOptions
```

#### Constructors

- `public ScaleRecognitionOptions()`
  Creates a new ScaleRecognitionOptions instance.

#### Properties

- `public IReadOnlyList<ScaleDefinition>? Catalog { get; init; }`
  Gets a custom catalog, or null to use the standard catalog plus any enabled optional catalogs.

- `public bool IncludeExoticCandidates { get; init; }`
  Gets whether the default catalog also searches curated exotic scale definitions.

- `public bool IncludePentatonicCandidates { get; init; }`
  Gets whether the default catalog also searches the standard major and minor pentatonic scales.

- `public int MaximumResults { get; init; }`
  Gets the maximum number of candidates retained before probabilities are normalized.

- `public double ProbabilityTemperature { get; init; }`
  Gets the positive softmax temperature; lower values concentrate probability on top scores.

- `public bool StrictMembership { get; init; }`
  Gets whether candidates containing any outside observed pitch are rejected.

- `public ScaleRecognitionWeights Weights { get; init; }`
  Gets the non-negative coefficients used to calculate candidate scores.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(ScaleRecognitionOptions? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ScaleRecognitionOptions? left, ScaleRecognitionOptions? right)`
  Determines whether two values are equal.

- `public static bool operator !=(ScaleRecognitionOptions? left, ScaleRecognitionOptions? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `ScaleRecognitionWeights`

Defines non-negative coefficients for each independently reported scale-recognition factor.

**Declaration**

```csharp
public sealed class ScaleRecognitionWeights
```

#### Constructors

- `public ScaleRecognitionWeights()`
  Creates a new ScaleRecognitionWeights instance.

#### Properties

- `public double ChordRootEvidence { get; init; }`
  Gets the bonus awarded when a supplied chord root equals the candidate tonic.

- `public double Coverage { get; init; }`
  Gets the weight of the fraction of scale pitches present in the observation.

- `public double Membership { get; init; }`
  Gets the weight of the fraction of observed pitches explained by the scale.

- `public double OutsideNotePenalty { get; init; }`
  Gets the penalty applied per observed pitch outside the scale.

- `public double SpellingConsistency { get; init; }`
  Gets the weight of exact spelling matches among observed pitches.

- `public double TonicEvidence { get; init; }`
  Gets the bonus awarded when the candidate tonic is observed.

- `public double BassTonicEvidence { get; init; }`
  Gets the bonus awarded when the candidate tonic equals the lowest observed note.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(ScaleRecognitionWeights? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ScaleRecognitionWeights? left, ScaleRecognitionWeights? right)`
  Determines whether two values are equal.

- `public static bool operator !=(ScaleRecognitionWeights? left, ScaleRecognitionWeights? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `ScaleRecognizer`

Ranks realized scales against observed pitches using a configurable transparent score model.

**Declaration**

```csharp
public static class ScaleRecognizer
```

#### Methods

- `public static IReadOnlyList<ScaleRecognitionCandidate> FindCandidates(IEnumerable<Note> notes, ScaleRecognitionOptions? options = null)`
  Finds scale candidates for absolute notes without assuming a chord root.

- `public static IReadOnlyList<ScaleRecognitionCandidate> FindCandidates(Chord chord, ScaleRecognitionOptions? options = null)`
  Finds scale candidates for chord tones and uses the chord root as additional tonic evidence.

## `Enaxos.MusicTheory.Circle`

### `CircleDirection`

Specifies movement around the logical circle of fifths.

**Declaration**

```csharp
public enum CircleDirection
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Clockwise` | 0 | Moves toward the dominant, adding one sharp or removing one flat. |
| `CounterClockwise` | 1 | Moves toward the subdominant, adding one flat or removing one sharp. |

- `Clockwise`
  Moves toward the dominant, adding one sharp or removing one flat.

- `CounterClockwise`
  Moves toward the subdominant, adding one flat or removing one sharp.

#### Constructors

- `public CircleDirection()`
  Creates a `CircleDirection` instance.

### `CircleDistance`

Contains directional step counts between two circle segments.

**Declaration**

```csharp
public struct CircleDistance
```

#### Constructors

- `public CircleDistance(int ClockwiseSteps, int CounterClockwiseSteps)`
  Contains directional step counts between two circle segments.
  - `ClockwiseSteps`: The normalized clockwise distance from 0 through 11.
  - `CounterClockwiseSteps`: The normalized counterclockwise distance from 0 through 11.

- `public CircleDistance()`
  Creates a `CircleDistance` instance.

#### Properties

- `public int ClockwiseSteps { get; init; }`
  The normalized clockwise distance from 0 through 11.

- `public int CounterClockwiseSteps { get; init; }`
  The normalized counterclockwise distance from 0 through 11.

- `public bool HasTwoShortestPaths { get; }`
  Gets whether clockwise and counterclockwise paths are equally short.

- `public int MinimumSteps { get; }`
  Gets the length of a shortest path in either direction.

#### Methods

- `public void Deconstruct(out int ClockwiseSteps, out int CounterClockwiseSteps)`
  Deconstructs the value into its positional components.

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(CircleDistance other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(CircleDistance left, CircleDistance right)`
  Determines whether two values are equal.

- `public static bool operator !=(CircleDistance left, CircleDistance right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `CircleKeyPair`

Groups a major key, its relative minor, and their shared key signature.

**Declaration**

```csharp
public sealed class CircleKeyPair
```

#### Constructors

- `public CircleKeyPair(MusicalKey major, MusicalKey relativeMinor, KeySignature signature)`
  Creates a validated relative-key pair.

#### Properties

- `public MusicalKey Major { get; }`
  Gets the major key represented by this spelling.

- `public MusicalKey RelativeMinor { get; }`
  Gets the relative minor sharing the signature.

- `public KeySignature Signature { get; }`
  Gets the key signature shared by both keys.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(CircleKeyPair? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(CircleKeyPair? left, CircleKeyPair? right)`
  Determines whether two values are equal.

- `public static bool operator !=(CircleKeyPair? left, CircleKeyPair? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `CircleNeighbors`

Groups a circle segment with its immediate subdominant and dominant neighbors.

**Declaration**

```csharp
public struct CircleNeighbors
```

#### Constructors

- `public CircleNeighbors(CircleSegment Subdominant, CircleSegment Current, CircleSegment Dominant)`
  Groups a circle segment with its immediate subdominant and dominant neighbors.
  - `Subdominant`: The previous counterclockwise segment.
  - `Current`: The requested segment.
  - `Dominant`: The next clockwise segment.

- `public CircleNeighbors()`
  Creates a `CircleNeighbors` instance.

#### Properties

- `public CircleSegment Current { get; init; }`
  The requested segment.

- `public CircleSegment Dominant { get; init; }`
  The next clockwise segment.

- `public CircleSegment Subdominant { get; init; }`
  The previous counterclockwise segment.

#### Methods

- `public void Deconstruct(out CircleSegment Subdominant, out CircleSegment Current, out CircleSegment Dominant)`
  Deconstructs the value into its positional components.

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(CircleNeighbors other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(CircleNeighbors left, CircleNeighbors right)`
  Determines whether two values are equal.

- `public static bool operator !=(CircleNeighbors left, CircleNeighbors right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `CircleOfFifths`

Provides a twelve-segment logical circle of fifths with conventional enharmonic spellings.

**Declaration**

```csharp
public sealed class CircleOfFifths
```

#### Properties

- `public CircleSegment this[int index] { get; }`
  Gets a segment by a wrapping index; negative and out-of-range values are normalized.

- `public IReadOnlyList<CircleSegment> Segments { get; }`
  Gets the immutable clockwise sequence of twelve segments.

- `public static CircleOfFifths Standard { get; }`
  Gets the shared circle using the fewest-accidentals primary-spelling policy.

#### Methods

- `public static CircleOfFifths Create(EnharmonicPreference preference = FewestAccidentals)`
  Creates a circle and selects primary spellings according to an enharmonic preference.

- `public CircleSegment Find(MusicalKey key)`
  Finds the segment containing a major or relative-minor key spelling.

- `public CircleDistance GetDistance(CircleSegment from, CircleSegment to)`
  Measures both normalized directional distances between two segments.

- `public CircleNeighbors GetNeighbors(CircleSegment segment)`
  Gets the immediate subdominant and dominant neighbors of a segment.

- `public CircleSegment Move(CircleSegment from, CircleDirection direction, int steps = 1)`
  Moves a non-negative number of wrapping steps from a segment.

- `public bool TryFind(MusicalKey key, out CircleSegment? segment)`
  Attempts to find the segment containing a major or relative-minor key spelling.

### `CircleSegment`

Represents one of twelve pitch-class positions on the circle of fifths.

**Declaration**

```csharp
public sealed class CircleSegment
```

#### Properties

- `public int Index { get; }`
  Gets the zero-based clockwise index, with C major at zero.

- `public CircleKeyPair Primary { get; }`
  Gets the spelling selected by the circle's enharmonic preference.

- `public IReadOnlyList<CircleKeyPair> Spellings { get; }`
  Gets every conventional key spelling represented at this pitch-class position.

#### Methods

- `public bool Equals(CircleSegment? other)`
  Determines whether this value equals another value.

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

## `Enaxos.MusicTheory.Formulas`

### `FormulaDegree`

Describes one tonic-relative degree of a scale or chord formula.

**Declaration**

```csharp
public struct FormulaDegree
```

#### Constructors

- `public FormulaDegree(int number, int alteration = 0)`
  Creates a formula degree.
  - `number`: The one-based diatonic degree number; compound degrees are allowed.
  - `alteration`: The signed semitone alteration from the major/perfect reference degree.

- `public FormulaDegree()`
  Creates a `FormulaDegree` instance.

#### Properties

- `public int Alteration { get; }`
  Gets the signed chromatic alteration from the reference degree.

- `public int Number { get; }`
  Gets the one-based diatonic degree number.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(FormulaDegree other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(FormulaDegree left, FormulaDegree right)`
  Determines whether two values are equal.

- `public static bool operator !=(FormulaDegree left, FormulaDegree right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

## `Enaxos.MusicTheory.Geometry`

### `CircleGeometry`

Builds immutable, renderer-independent geometry for a twelve-segment circle of fifths.

**Declaration**

```csharp
public sealed class CircleGeometry
```

#### Properties

- `public IReadOnlyList<CircleGeometrySegment> Segments { get; }`
  Gets the immutable twelve-segment geometry.

#### Methods

- `public static CircleGeometry Create(CircleOfFifths circle, CircleGeometryOptions? options = null)`
  Creates sector angles and normalized label anchors for a logical circle.

### `CircleGeometryOptions`

Configures angular orientation and normalized label radii for circle geometry.

**Declaration**

```csharp
public sealed class CircleGeometryOptions
```

#### Constructors

- `public CircleGeometryOptions()`
  Creates a new CircleGeometryOptions instance.

#### Properties

- `public RotationDirection Direction { get; init; }`
  Gets the direction in which subsequent segment centers progress.

- `public double MajorLabelRadius { get; init; }`
  Gets the normalized radius of major-key label anchors.

- `public double MinorLabelRadius { get; init; }`
  Gets the normalized radius of relative-minor label anchors.

- `public double StartAngleDegrees { get; init; }`
  Gets the center angle of segment zero in degrees; -90 places C at the top.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(CircleGeometryOptions? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(CircleGeometryOptions? left, CircleGeometryOptions? right)`
  Determines whether two values are equal.

- `public static bool operator !=(CircleGeometryOptions? left, CircleGeometryOptions? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `CircleGeometrySegment`

Contains renderer-independent angular and label-anchor geometry for one circle segment.

**Declaration**

```csharp
public sealed class CircleGeometrySegment
```

#### Properties

- `public double CenterAngleDegrees { get; }`
  Gets the sector center angle in degrees.

- `public UnitPoint MajorLabelAnchor { get; }`
  Gets the normalized major-key label anchor.

- `public UnitPoint MinorLabelAnchor { get; }`
  Gets the normalized relative-minor label anchor.

- `public CircleSegment Segment { get; }`
  Gets the logical circle segment described by this geometry.

- `public double StartAngleDegrees { get; }`
  Gets the leading sector boundary angle in degrees.

- `public double SweepAngleDegrees { get; }`
  Gets the signed angular sweep; its sign encodes rotation direction.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(CircleGeometrySegment? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(CircleGeometrySegment? left, CircleGeometrySegment? right)`
  Determines whether two values are equal.

- `public static bool operator !=(CircleGeometrySegment? left, CircleGeometrySegment? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `RotationDirection`

Specifies the visual angular progression of circle sectors.

**Declaration**

```csharp
public enum RotationDirection
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Clockwise` | 0 | Angles increase clockwise in the configured screen-oriented coordinate convention. |
| `CounterClockwise` | 1 | Angles decrease counterclockwise. |

- `Clockwise`
  Angles increase clockwise in the configured screen-oriented coordinate convention.

- `CounterClockwise`
  Angles decrease counterclockwise.

#### Constructors

- `public RotationDirection()`
  Creates a `RotationDirection` instance.

### `UnitPoint`

Represents a Cartesian point relative to a unit-radius circle centered at the origin.

**Declaration**

```csharp
public struct UnitPoint
```

#### Constructors

- `public UnitPoint(double X, double Y)`
  Represents a Cartesian point relative to a unit-radius circle centered at the origin.
  - `X`: The horizontal coordinate, normally in the range -1 through 1.
  - `Y`: The vertical coordinate, normally in the range -1 through 1.

- `public UnitPoint()`
  Creates a `UnitPoint` instance.

#### Properties

- `public double X { get; init; }`
  The horizontal coordinate, normally in the range -1 through 1.

- `public double Y { get; init; }`
  The vertical coordinate, normally in the range -1 through 1.

#### Methods

- `public void Deconstruct(out double X, out double Y)`
  Deconstructs the value into its positional components.

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(UnitPoint other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(UnitPoint left, UnitPoint right)`
  Determines whether two values are equal.

- `public static bool operator !=(UnitPoint left, UnitPoint right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

## `Enaxos.MusicTheory.Harmony`

### `Chord`

Represents an immutable root-position pitch spelling of a chord definition.

**Declaration**

```csharp
public sealed class Chord
```

#### Properties

- `public ChordDefinition Definition { get; }`
  Gets the formula used to realize the chord.

- `public IReadOnlyList<SpelledPitch> Pitches { get; }`
  Gets immutable chord-tone spellings in formula order.

- `public SpelledPitch Root { get; }`
  Gets the spelled chord root.

- `public ChordSymbol Symbol { get; }`
  Gets the normalized lead-sheet symbol.

#### Methods

- `public static Chord Create(SpelledPitch root, ChordDefinition definition)`
  Realizes a chord formula on a spelled root.

- `public bool Equals(Chord? other)`
  Compares the written root and definition; realized pitches follow deterministically.

- `public override bool Equals(object? obj)`
  Compares the written root and definition; realized pitches follow deterministically.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public DerivedChord Transpose(int semitones, EnharmonicPreference preference = FewestAccidentals)`
  Chromatically transposes the chord and records its derivation from this chord.
  - `semitones`: The signed chromatic displacement.
  - `preference`: The spelling policy for the new root.

### `ChordDefinition`

Defines an immutable root-relative chord formula and stable identifier.

**Declaration**

```csharp
public sealed class ChordDefinition
```

#### Constructors

- `public ChordDefinition(string id, IEnumerable<FormulaDegree> degrees)`
  Creates a chord definition.
  - `id`: A stable culture-independent identifier.
  - `degrees`: Strictly increasing degrees beginning with an unaltered root.

#### Properties

- `public IReadOnlyList<FormulaDegree> Degrees { get; }`
  Gets the immutable ordered chord formula.

- `public string Id { get; }`
  Gets the stable definition identifier.

#### Methods

- `public bool Equals(ChordDefinition? other)`
  Compares the identifier and complete degree formula.

- `public override bool Equals(object? obj)`
  Compares the identifier and complete degree formula.

- `public override int GetHashCode()`
  Returns a hash code for this value.

### `ChordRealization`

Places a derived chord into ordered absolute notes and records its inversion.

**Declaration**

```csharp
public sealed class ChordRealization
```

#### Properties

- `public Note Bass { get; }`
  Gets the lowest note of the realization.

- `public Chord CurrentChord { get; }`
  Gets the chord represented by the current notes.

- `public DerivedChord Derivation { get; }`
  Gets the chord transformation provenance.

- `public int InversionNumber { get; }`
  Gets the zero-based chord-tone index placed in the bass.

- `public IReadOnlyList<Note> Notes { get; }`
  Gets immutable notes ordered from bass to treble.

- `public Chord OriginalChord { get; }`
  Gets the chord at the start of the transformation chain.

- `public int SemitoneDeltaFromOriginal { get; }`
  Gets the cumulative chromatic displacement from the original chord.

#### Methods

- `public static ChordRealization Create(Chord chord, IEnumerable<Note> notes, bool validate = true)`
  Creates a realization from explicitly voiced notes ordered bass to treble.
  - `chord`: The chord whose tones the realization represents.
  - `notes`: The absolute notes in non-decreasing bass-to-treble order.
  - `validate`: When true, rejects non-chord tones and a bass outside the chord.

- `public static ChordRealization CreateRootPosition(Chord chord, int bassOctave)`
  Creates a close root-position realization while retaining derivation provenance.

- `public static ChordRealization CreateRootPosition(DerivedChord chord, int bassOctave)`
  Creates a close root-position realization while retaining derivation provenance.

- `public bool Equals(ChordRealization? other)`
  Compares derivation, inversion, and the complete ordered voicing.

- `public override bool Equals(object? obj)`
  Compares derivation, inversion, and the complete ordered voicing.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public ChordRealization Invert(int inversionNumber)`
  Moves voices by octaves to produce the requested inversion without changing pitch classes.

- `public ChordRealization Transpose(int semitones, EnharmonicPreference preference = FewestAccidentals)`
  Transposes every voice by an exact chromatic displacement and respells it from the derived chord.

### `ChordSymbol`

Represents a lead-sheet chord symbol as a spelled root and a stable definition identifier.

**Declaration**

```csharp
public struct ChordSymbol
```

#### Constructors

- `public ChordSymbol(SpelledPitch root, string definitionId)`
  Creates a chord symbol from normalized components.

- `public ChordSymbol()`
  Creates a `ChordSymbol` instance.

#### Properties

- `public string DefinitionId { get; }`
  Gets the stable chord-definition identifier encoded by the suffix.

- `public SpelledPitch Root { get; }`
  Gets the written chord root.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(ChordSymbol other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ChordSymbol left, ChordSymbol right)`
  Determines whether two values are equal.

- `public static bool operator !=(ChordSymbol left, ChordSymbol right)`
  Determines whether two values are different.

- `public static ChordSymbol Parse(string text)`
  Parses one of the supported lead-sheet chord symbols.

- `public override string ToString()`
  Returns the root followed by the canonical suffix for its definition.

- `public static bool TryParse(ReadOnlySpan<char> text, out ChordSymbol result)`
  Attempts to parse a complete supported lead-sheet chord symbol.

### `DerivedChord`

Tracks a current chord together with its original chord and cumulative chromatic displacement.

**Declaration**

```csharp
public sealed class DerivedChord
```

#### Properties

- `public Chord CurrentChord { get; }`
  Gets the chord at the current point in the transformation chain.

- `public Chord OriginalChord { get; }`
  Gets the immutable origin of the transformation chain.

- `public int SemitoneDeltaFromOriginal { get; }`
  Gets the cumulative signed semitone displacement from the original chord.

#### Methods

- `public bool Equals(DerivedChord? other)`
  Determines whether this value equals another value.

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public static DerivedChord From(Chord chord)`
  Starts a derivation chain with zero displacement.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public DerivedChord Transpose(int semitones, EnharmonicPreference preference = FewestAccidentals)`
  Returns the next derived chord while preserving the original provenance.

### `StandardChords`

Provides canonical definitions for the standard triads and seventh chords.

**Declaration**

```csharp
public static class StandardChords
```

#### Properties

- `public static ChordDefinition Augmented { get; }`
  Gets the augmented triad.

- `public static ChordDefinition Diminished { get; }`
  Gets the diminished triad.

- `public static ChordDefinition DiminishedSeventh { get; }`
  Gets the fully diminished seventh chord.

- `public static ChordDefinition DominantSeventh { get; }`
  Gets the dominant seventh chord.

- `public static ChordDefinition HalfDiminishedSeventh { get; }`
  Gets the half-diminished seventh chord.

- `public static ChordDefinition Major { get; }`
  Gets the major triad.

- `public static ChordDefinition MajorSeventh { get; }`
  Gets the major seventh chord.

- `public static ChordDefinition Minor { get; }`
  Gets the minor triad.

- `public static ChordDefinition MinorSeventh { get; }`
  Gets the minor seventh chord.

- `public static ChordDefinition SuspendedSecond { get; }`
  Gets the suspended second chord.

- `public static ChordDefinition SuspendedFourth { get; }`
  Gets the suspended fourth chord.

- `public static ChordDefinition MajorSixth { get; }`
  Gets the major sixth chord.

- `public static ChordDefinition MinorSixth { get; }`
  Gets the minor sixth chord.

- `public static ChordDefinition DominantNinth { get; }`
  Gets the dominant ninth chord.

- `public static ChordDefinition MajorNinth { get; }`
  Gets the major ninth chord.

- `public static ChordDefinition MinorNinth { get; }`
  Gets the minor ninth chord.

- `public static ChordDefinition DominantEleventh { get; }`
  Gets the dominant eleventh chord.

- `public static ChordDefinition MajorEleventh { get; }`
  Gets the major eleventh chord.

- `public static ChordDefinition MinorEleventh { get; }`
  Gets the minor eleventh chord.

- `public static ChordDefinition DominantThirteenth { get; }`
  Gets the dominant thirteenth chord.

- `public static ChordDefinition MajorThirteenth { get; }`
  Gets the major thirteenth chord.

- `public static ChordDefinition MinorThirteenth { get; }`
  Gets the minor thirteenth chord.

- `public static IReadOnlyList<ChordDefinition> All { get; }`
  Gets the deterministic standard catalog searched by chord recognition and scale-containment queries.

## `Enaxos.MusicTheory.Intervals`

### `CommonIntervals`

Provides reusable canonical instances of the most common simple intervals.

**Declaration**

```csharp
public static class CommonIntervals
```

#### Properties

- `public static Interval AugmentedFourth { get; }`
  Gets an augmented fourth (6 semitones).

- `public static Interval DiminishedFifth { get; }`
  Gets a diminished fifth (6 semitones).

- `public static Interval MajorSecond { get; }`
  Gets a major second (2 semitones).

- `public static Interval MajorSeventh { get; }`
  Gets a major seventh (11 semitones).

- `public static Interval MajorSixth { get; }`
  Gets a major sixth (9 semitones).

- `public static Interval MajorThird { get; }`
  Gets a major third (4 semitones).

- `public static Interval MinorSecond { get; }`
  Gets a minor second (1 semitone).

- `public static Interval MinorSeventh { get; }`
  Gets a minor seventh (10 semitones).

- `public static Interval MinorSixth { get; }`
  Gets a minor sixth (8 semitones).

- `public static Interval MinorThird { get; }`
  Gets a minor third (3 semitones).

- `public static Interval PerfectFifth { get; }`
  Gets a perfect fifth (7 semitones).

- `public static Interval PerfectFourth { get; }`
  Gets a perfect fourth (5 semitones).

- `public static Interval PerfectOctave { get; }`
  Gets a perfect octave (12 semitones).

- `public static Interval PerfectUnison { get; }`
  Gets a perfect unison (0 semitones).

### `Interval`

Represents a directed-independent musical interval by diatonic number and chromatic distance.

> The diatonic number is inclusive: a unison is one and an octave is eight. Semitones are stored exactly and may be negative for valid spellings such as a diminished unison.

**Declaration**

```csharp
public struct Interval
```

#### Properties

- `public bool IsCompound { get; }`
  Gets whether the interval is larger than an octave by diatonic number.

- `public int Number { get; }`
  Gets the inclusive one-based diatonic interval number.

- `public IntervalQuality Quality { get; }`
  Gets the quality derived from the number and chromatic distance.

- `public int Semitones { get; }`
  Gets the exact chromatic distance in semitones.

#### Methods

- `public static Interval Between(Note from, Note to, IntervalDirection direction = Ascending)`
  Measures the interval between two spelled notes in a requested direction.

- `public static Interval Create(int number, IntervalQuality quality)`
  Creates an interval from a diatonic number and a compatible quality.
  - `number`: The inclusive one-based diatonic number.
  - `quality`: A quality valid for the number's perfect or major class.
  - Returns: The corresponding interval.

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(Interval other)`
  Determines whether this value equals another value.

- `public static Interval FromDistances(int diatonicNumber, int semitones)`
  Creates an interval from exact diatonic and chromatic distances.
  - `diatonicNumber`: The inclusive one-based diatonic number.
  - `semitones`: The exact chromatic distance, including negative values.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public Interval InvertSimple()`
  Inverts a simple interval so the diatonic numbers sum to nine and semitones sum to twelve.
  - Returns: The complementary simple interval.
  - Throws `InvalidOperationException`: The interval is compound or the result cannot be represented.

- `public static bool operator ==(Interval left, Interval right)`
  Determines whether two values are equal.

- `public static bool operator !=(Interval left, Interval right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

#### Constructors

- `public Interval()`
  Creates a `Interval` instance.

### `IntervalDirection`

Specifies the direction in which an interval is measured or applied.

**Declaration**

```csharp
public enum IntervalDirection
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Ascending` | 0 | Moves upward in both diatonic and chromatic space. |
| `Descending` | 1 | Moves downward in both diatonic and chromatic space. |

- `Ascending`
  Moves upward in both diatonic and chromatic space.

- `Descending`
  Moves downward in both diatonic and chromatic space.

#### Constructors

- `public IntervalDirection()`
  Creates a `IntervalDirection` instance.

### `IntervalQuality`

Represents an interval quality, including multiply augmented or diminished degrees.

**Declaration**

```csharp
public struct IntervalQuality
```

#### Constructors

- `public IntervalQuality(IntervalQualityKind kind, int degree = 0)`
  Creates and validates an interval quality.
  - `kind`: The base quality family.
  - `degree`: The augmentation or diminution degree; zero for major, minor, or perfect.

- `public IntervalQuality()`
  Creates a `IntervalQuality` instance.

#### Properties

- `public int Degree { get; }`
  Gets the positive degree for augmented or diminished qualities, otherwise zero.

- `public IntervalQualityKind Kind { get; }`
  Gets the base quality family.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(IntervalQuality other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(IntervalQuality left, IntervalQuality right)`
  Determines whether two values are equal.

- `public static bool operator !=(IntervalQuality left, IntervalQuality right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `IntervalQualityKind`

Identifies the base quality family of a musical interval.

**Declaration**

```csharp
public enum IntervalQualityKind
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Diminished` | 0 | A quality below the minor or perfect reference. |
| `Minor` | 1 | The minor quality used by seconds, thirds, sixths, and sevenths. |
| `Perfect` | 2 | The perfect quality used by unisons, fourths, fifths, and octaves. |
| `Major` | 3 | The major quality used by seconds, thirds, sixths, and sevenths. |
| `Augmented` | 4 | A quality above the major or perfect reference. |

- `Diminished`
  A quality below the minor or perfect reference.

- `Minor`
  The minor quality used by seconds, thirds, sixths, and sevenths.

- `Perfect`
  The perfect quality used by unisons, fourths, fifths, and octaves.

- `Major`
  The major quality used by seconds, thirds, sixths, and sevenths.

- `Augmented`
  A quality above the major or perfect reference.

#### Constructors

- `public IntervalQualityKind()`
  Creates a `IntervalQualityKind` instance.

### `Transposition`

Applies exact intervals while preserving the required diatonic target letter.

**Declaration**

```csharp
public static class Transposition
```

#### Methods

- `public static SpelledPitch Transpose(SpelledPitch source, Interval interval, IntervalDirection direction = Ascending)`
  Transposes an octave-independent spelling by an interval.

- `public static Note Transpose(Note source, Interval interval, IntervalDirection direction = Ascending)`
  Transposes an octave-independent spelling by an interval.

## `Enaxos.MusicTheory.Midi`

### `MidiNote`

Converts between domain notes and MIDI 1.0 note numbers using the explicit C4 = 60 convention.

**Declaration**

```csharp
public static class MidiNote
```

#### Methods

- `public static Note FromNumber(int number, EnharmonicPreference preference = PreferSharps)`
  Converts a MIDI number to a conventionally spelled domain note.
  - `number`: A MIDI note number from 0 through 127.
  - `preference`: The spelling policy for chromatic pitch classes.

- `public static int ToNumber(Note note)`
  Converts a representable note to a MIDI number from 0 through 127.
  - Throws `ArgumentOutOfRangeException`: The note lies outside the MIDI range.

- `public static bool TryToNumber(Note note, out int number)`
  Attempts to convert a note to a MIDI number without throwing for range failure.

## `Enaxos.MusicTheory.Presentation`

### `AccidentalGlyphStyle`

Specifies which glyph family is used to display accidentals.

**Declaration**

```csharp
public enum AccidentalGlyphStyle
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Unicode` | 0 | Uses dedicated musical Unicode symbols where available. |
| `Ascii` | 1 | Uses portable ASCII sequences such as #, b, and ##. |

- `Unicode`
  Uses dedicated musical Unicode symbols where available.

- `Ascii`
  Uses portable ASCII sequences such as `#`, `b`, and `##`.

#### Constructors

- `public AccidentalGlyphStyle()`
  Creates a `AccidentalGlyphStyle` instance.

### `ChordNameStyle`

Specifies whether a chord is displayed with a lead-sheet suffix or a full quality name.

**Declaration**

```csharp
public enum ChordNameStyle
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `StandardAbbreviation` | 0 | Uses canonical abbreviations such as m7 and maj7. |
| `Full` | 1 | Uses a localized full chord-quality name. |

- `StandardAbbreviation`
  Uses canonical abbreviations such as `m7` and `maj7`.

- `Full`
  Uses a localized full chord-quality name.

#### Constructors

- `public ChordNameStyle()`
  Creates a `ChordNameStyle` instance.

### `DegreeDisplayStyle`

Specifies the numeral system used to display scale degrees.

**Declaration**

```csharp
public enum DegreeDisplayStyle
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Arabic` | 0 | Uses Arabic digits from 1 through 12. |
| `Roman` | 1 | Uses uppercase Roman numerals from I through XII. |

- `Arabic`
  Uses Arabic digits from 1 through 12.

- `Roman`
  Uses uppercase Roman numerals from I through XII.

#### Constructors

- `public DegreeDisplayStyle()`
  Creates a `DegreeDisplayStyle` instance.

### `ExplanationLanguage`

**[V2]** Specifies the language of a harmonic explanation.

**Declaration**

```csharp
public enum ExplanationLanguage
```

#### Constructors

- `public ExplanationLanguage()`
  **[V2]** Creates a `ExplanationLanguage` instance.

#### Values

- `English`
  **[V2]** Uses English sentences and harmonic vocabulary.

- `French`
  **[V2]** Uses French sentences and harmonic vocabulary.

### `HarmonyExplanationFormatter`

**[V2]** Renders structured harmonic results without changing their musical interpretation.

**Declaration**

```csharp
public static class HarmonyExplanationFormatter
```

#### Methods

- `public static string Format(CadenceMatch cadence, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains the cadence and the distinction between an observed phrase ending and a harmonic pattern.

- `public static string Format(ParallelScaleComparison comparison, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains the shared tonic and changed notes of two parallel scales.

- `public static string Format(BorrowedChord borrowed, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains a borrowed chord, its source mode, and its possible chromatic lines.

- `public static string Format(SecondaryDominantMatch match, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains an applied dominant and the leading tone that indicates its target.

- `public static string Format(ModulationPath path, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains the pivot or direct approach and the cadence proposed for the destination.

- `public static string Format(VoiceLeadingAnalysis analysis, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains common pitches, voice motions, and harmonic tendencies.

- `public static string Format(TonalRegion region, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains the most likely key of a region and the clues supporting it.

- `public static string Format(MelodicKeyCandidate candidate, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains why an ordered melody or pitch collection is compatible with a candidate key.

- `public static string Format(HarmonizationCandidate candidate, HarmonyExplanationOptions? options = null)`
  **[V2]** Explains a proposed harmonization using harmonic function and melody-to-chord relationships.

### `HarmonyExplanationOptions`

**[V2]** Controls the independent choices for the prose and the note notation of one explanation.

**Declaration**

```csharp
public sealed record HarmonyExplanationOptions
```

#### Constructors

- `public HarmonyExplanationOptions()`
  **[V2]** Creates a `HarmonyExplanationOptions` instance.

#### Properties

- `public ExplanationLanguage Language { get; init; }`
  **[V2]** Gets the explanation language, English by default.

- `public NoteNaming NoteNaming { get; init; }`
  **[V2]** Gets the note naming convention, letter names by default.

- `public AccidentalGlyphStyle Accidentals { get; init; }`
  **[V2]** Gets the accidental glyph convention.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(HarmonyExplanationOptions? left, HarmonyExplanationOptions? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(HarmonyExplanationOptions? left, HarmonyExplanationOptions? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(HarmonyExplanationOptions? other)`
  **[V2]** Determines whether this value equals another value.

### `MusicDisplayDefaults`

Stores thread-safe process-wide defaults used when a formatter call has no override.

**Declaration**

```csharp
public static class MusicDisplayDefaults
```

#### Properties

- `public static MusicTerminology Terminology { get; set; }`
  Gets or atomically sets the process-wide default terminology.

### `MusicFormatOptions`

Overrides presentation settings for one formatting operation.

**Declaration**

```csharp
public sealed class MusicFormatOptions
```

#### Constructors

- `public MusicFormatOptions()`
  Creates a new MusicFormatOptions instance.

#### Properties

- `public AccidentalGlyphStyle Accidentals { get; init; }`
  Gets the accidental glyph style used by the call.

- `public IFormatProvider? Culture { get; init; }`
  Gets the numeric culture, or null for invariant formatting.

- `public MusicTerminology? TerminologyOverride { get; init; }`
  Gets a per-call terminology override, or null to capture the global default.

#### Methods

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(MusicFormatOptions? other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(MusicFormatOptions? left, MusicFormatOptions? right)`
  Determines whether two values are equal.

- `public static bool operator !=(MusicFormatOptions? left, MusicFormatOptions? right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `MusicFormatter`

Formats domain values without changing their invariant identity or stored spelling.

**Declaration**

```csharp
public static class MusicFormatter
```

#### Methods

- `public static string Format(SpelledPitch pitch, MusicFormatOptions? options = null)`
  Formats a spelled pitch using localized note names and configured accidentals.

- `public static string Format(Note note, MusicFormatOptions? options = null)`
  Formats a note as a localized pitch followed by its scientific octave.

- `public static string Format(MusicalKey key, MusicFormatOptions? options = null)`
  Formats a key tonic and localized major/minor mode name.

- `public static string Format(ScaleDefinition definition, MusicFormatOptions? options = null)`
  Formats a known scale definition as a localized display name.

- `public static string Format(HarmonicFunction function, MusicFormatOptions? options = null)`
  Formats a harmonic function as a quality-sensitive Roman numeral.

- `public static string Format(Chord chord, ChordNameStyle style = StandardAbbreviation, MusicFormatOptions? options = null)`
  Formats a chord using either a canonical suffix or a localized full quality name.

- `public static string Format(ScaleDegreeNumber degree, DegreeDisplayStyle style = Arabic, MusicFormatOptions? options = null)`
  Formats a scale degree using Arabic or Roman numerals.

- `public static string FormatChordPitches(Chord chord, MusicFormatOptions? options = null)`
  Formats chord tones as a space-separated sequence in formula order.

- `public static bool TryFormatChordName(Chord chord, out string name, ChordNameStyle style = StandardAbbreviation, MusicFormatOptions? options = null, ChordRecognitionOptions? recognitionOptions = null)`
  Attempts to format a useful chord name, using recognition when the chord definition is not directly named.

- `public static bool TryFormatRomanNumeral(ScaleChord chord, out string romanNumeral, MusicFormatOptions? options = null)`
  Attempts to format a scale chord Roman numeral when its source scale supports that analysis.

- `public static string FormatPitches(IEnumerable<SpelledPitch> pitches, MusicFormatOptions? options = null)`
  Formats pitch spellings as a space-separated sequence.

### `MusicTerminology`

Specifies the language-specific system used for note and music-theory names.

**Declaration**

```csharp
public enum MusicTerminology
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `French` | 0 | Uses fixed-do note names and French quality terminology. |
| `American` | 1 | Uses letter note names and English-language American terminology. |

- `French`
  Uses fixed-do note names and French quality terminology.

- `American`
  Uses letter note names and English-language American terminology.

#### Constructors

- `public MusicTerminology()`
  Creates a `MusicTerminology` instance.

### `NoteNaming`

**[V2]** Specifies how notes, chord roots, and key tonics are written.

**Declaration**

```csharp
public enum NoteNaming
```

#### Constructors

- `public NoteNaming()`
  **[V2]** Creates a `NoteNaming` instance.

#### Values

- `LetterNames`
  **[V2]** Uses the note letters C, D, E, F, G, A, and B.

- `FixedDo`
  **[V2]** Uses the fixed-do names Do, Ré, Mi, Fa, Sol, La, and Si.

## `Enaxos.MusicTheory.Primitives`

### `Accidental`

Represents a written pitch alteration as an unrestricted signed semitone offset.

> Equality is based on the semitone count. Values outside the conventional double-flat through double-sharp range are supported because the domain model permits mathematical spellings such as (+3).

**Declaration**

```csharp
public struct Accidental
```

#### Properties

- `public static Accidental DoubleFlat { get; }`
  Gets the conventional double-flat accidental (-2 semitones).

- `public static Accidental DoubleSharp { get; }`
  Gets the conventional double-sharp accidental (+2 semitones).

- `public static Accidental Flat { get; }`
  Gets the conventional flat accidental (-1 semitone).

- `public static Accidental Natural { get; }`
  Gets the natural accidental (no chromatic alteration).

- `public int Semitones { get; }`
  Gets the signed chromatic alteration in semitones.

- `public static Accidental Sharp { get; }`
  Gets the conventional sharp accidental (+1 semitone).

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(Accidental other)`
  Determines whether this value equals another value.

- `public static Accidental FromSemitones(int semitones)`
  Creates an accidental from any signed semitone alteration.
  - `semitones`: The number of semitones by which the natural letter is altered.
  - Returns: An accidental carrying the exact supplied alteration.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(Accidental left, Accidental right)`
  Determines whether two values are equal.

- `public static bool operator !=(Accidental left, Accidental right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the invariant ASCII representation of the accidental.
  - Returns: An empty string for natural, conventional symbols up to double accidentals, or a parenthesized signed number for larger alterations.

#### Constructors

- `public Accidental()`
  Creates a `Accidental` instance.

### `EnharmonicPreference`

Specifies how a pitch class should be converted to a written pitch when no spelling is supplied.

**Declaration**

```csharp
public enum EnharmonicPreference
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `FewestAccidentals` | 0 | Uses the canonical spelling with the smallest accidental. |
| `PreferSharps` | 1 | Uses sharps for black-key pitch classes. |
| `PreferFlats` | 2 | Uses flats for black-key pitch classes. |

- `FewestAccidentals`
  Uses the canonical spelling with the smallest accidental.

- `PreferSharps`
  Uses sharps for black-key pitch classes.

- `PreferFlats`
  Uses flats for black-key pitch classes.

#### Constructors

- `public EnharmonicPreference()`
  Creates a `EnharmonicPreference` instance.

### `Note`

Represents a spelled pitch placed in a scientific-pitch-notation octave.

> The octave belongs to the written note. Enharmonic spellings can therefore have different octave numbers at a B/C boundary while still sharing the same absolute semitone.

**Declaration**

```csharp
public struct Note
```

#### Constructors

- `public Note(SpelledPitch pitch, int octave)`
  Creates a note from its written pitch and octave.
  - `pitch`: The pitch spelling, including its accidental.
  - `octave`: The scientific-pitch-notation octave.
  - Throws `ArgumentOutOfRangeException`: The computed absolute semitone cannot be represented.

- `public Note()`
  Creates a `Note` instance.

#### Properties

- `public int AbsoluteSemitone { get; }`
  Gets the signed absolute semitone using the project convention where C0 is zero.

- `public int Octave { get; }`
  Gets the scientific-pitch-notation octave attached to the written pitch.

- `public SpelledPitch Pitch { get; }`
  Gets the written pitch component.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(Note other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public bool IsEnharmonicWith(Note other)`
  Determines whether another note denotes the same absolute sounding pitch.
  - `other`: The note to compare without considering spelling.
  - Returns: when both notes have the same absolute semitone.

- `public static bool operator ==(Note left, Note right)`
  Determines whether two values are equal.

- `public static bool operator !=(Note left, Note right)`
  Determines whether two values are different.

- `public static Note Parse(string text)`
  Parses an invariant note spelling such as C#4, Db-1, or F♯3.
  - `text`: The complete note text.
  - Returns: The parsed note.
  - Throws `ArgumentNullException`: `text` is `null`.
  - Throws `FormatException`: `text` is not a valid note.

- `public override string ToString()`
  Returns the invariant ASCII spelling followed by its octave.

- `public static bool TryParse(ReadOnlySpan<char> text, out Note result)`
  Attempts to parse a complete invariant note spelling without throwing for invalid syntax.
  - `text`: The text to parse.
  - `result`: Receives the parsed note on success.
  - Returns: when parsing succeeds.

### `NoteLetter`

Identifies one of the seven diatonic note letters.

**Declaration**

```csharp
public enum NoteLetter
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `C` | 0 | The letter C. |
| `D` | 1 | The letter D. |
| `E` | 2 | The letter E. |
| `F` | 3 | The letter F. |
| `G` | 4 | The letter G. |
| `A` | 5 | The letter A. |
| `B` | 6 | The letter B. |

- `C`
  The letter C.

- `D`
  The letter D.

- `E`
  The letter E.

- `F`
  The letter F.

- `G`
  The letter G.

- `A`
  The letter A.

- `B`
  The letter B.

#### Constructors

- `public NoteLetter()`
  Creates a `NoteLetter` instance.

### `PitchClass`

Represents an octave-independent chromatic position normalized to the range 0 through 11.

**Declaration**

```csharp
public struct PitchClass
```

#### Fields

- `public const int Count = 12`
  The number of pitch classes in twelve-tone chromatic arithmetic.

#### Properties

- `public int Value { get; }`
  Gets the normalized chromatic index, where C is 0 and B is 11.

#### Methods

- `public int DistanceUpTo(PitchClass target)`
  Gets the ascending modular distance to another pitch class.
  - `target`: The destination pitch class.
  - Returns: A distance from 0 through 11 semitones.

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(PitchClass other)`
  Determines whether this value equals another value.

- `public static PitchClass FromChromaticIndex(int value)`
  Normalizes any signed chromatic index to a pitch class.
  - `value`: A possibly negative or octave-displaced chromatic index.
  - Returns: The corresponding normalized pitch class.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(PitchClass left, PitchClass right)`
  Determines whether two values are equal.

- `public static bool operator !=(PitchClass left, PitchClass right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the invariant decimal chromatic index.

#### Constructors

- `public PitchClass()`
  Creates a `PitchClass` instance.

### `PitchClassSpellings`

Exposes conventional spellings for normalized pitch classes.

**Declaration**

```csharp
public static class PitchClassSpellings
```

#### Properties

- `public static IReadOnlyList<SpelledPitch> NaturalPitches { get; }`
  Gets natural spellings in diatonic order from C through B.

#### Methods

- `public static IReadOnlyList<SpelledPitch> Chromatic(EnharmonicPreference preference = FewestAccidentals)`
  Returns one spelling for every chromatic pitch class from C through B.
  - `preference`: The enharmonic spelling policy used for non-natural pitch classes.
  - Returns: A read-only chromatic spelling table.

- `public static SpelledPitch For(PitchClass pitchClass, EnharmonicPreference preference = FewestAccidentals)`
  Returns the conventional spelling selected by the requested accidental preference.
  - `pitchClass`: The normalized pitch class to spell.
  - `preference`: The enharmonic spelling policy.
  - Returns: The selected conventional spelling.

### `SpelledPitch`

Represents a pitch spelling as a diatonic letter plus an accidental, without an octave.

> Equality preserves spelling; use to compare sounding pitch classes.

**Declaration**

```csharp
public struct SpelledPitch
```

#### Constructors

- `public SpelledPitch(NoteLetter letter, Accidental accidental)`
  Creates a spelled pitch.
  - `letter`: The diatonic letter.
  - `accidental`: The chromatic alteration applied to that letter.

- `public SpelledPitch()`
  Creates a `SpelledPitch` instance.

#### Properties

- `public Accidental Accidental { get; }`
  Gets the written accidental.

- `public NoteLetter Letter { get; }`
  Gets the written diatonic letter.

- `public PitchClass PitchClass { get; }`
  Gets the octave-independent sounding pitch class produced by the spelling.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(SpelledPitch other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public bool IsEnharmonicWith(SpelledPitch other)`
  Determines whether another spelling denotes the same pitch class.

- `public static bool operator ==(SpelledPitch left, SpelledPitch right)`
  Determines whether two values are equal.

- `public static bool operator !=(SpelledPitch left, SpelledPitch right)`
  Determines whether two values are different.

- `public static SpelledPitch Parse(string text)`
  Parses a complete invariant spelling such as C#, Eb, or F𝄪.
  - Throws `ArgumentNullException`: `text` is `null`.
  - Throws `FormatException`: `text` is invalid.

- `public override string ToString()`
  Returns the invariant ASCII spelling.

- `public static bool TryParse(ReadOnlySpan<char> text, out SpelledPitch result)`
  Attempts to parse a complete invariant pitch spelling.
  - Returns: when the entire input is valid.

## `Enaxos.MusicTheory.Scales`

### `ExoticScales`

Provides curated non-core scale definitions that are useful in jazz, blues, and modal color work.

**Declaration**

```csharp
public static class ExoticScales
```

#### Properties

- `public static ScaleDefinition DiminishedHalfWhole { get; }`
  Gets the historical diminished half-whole compatibility alias for `OctatonicHalfWhole`.

- `public static ScaleDefinition DiminishedWholeHalf { get; }`
  Gets the historical diminished whole-half compatibility alias for `OctatonicWholeHalf`.

- `public static ScaleDefinition OctatonicHalfWhole { get; }`
  Gets the half-step/whole-step octatonic scale definition.

- `public static ScaleDefinition OctatonicWholeHalf { get; }`
  Gets the whole-step/half-step octatonic scale definition.

- `public static IReadOnlyList<ScaleDefinition> All { get; }`
  Gets every curated exotic scale definition.

- `public static IReadOnlyList<ScaleDefinition> BluesAndBebop { get; }`
  Gets common blues and bebop scales.

- `public static IReadOnlyList<ScaleDefinition> Japanese { get; }`
  Gets curated Japanese pentatonic color scales.

- `public static IReadOnlyList<ScaleDefinition> RareMajorMinor { get; }`
  Gets less common major and minor family scales.

- `public static IReadOnlyList<ScaleDefinition> SymmetricAndJazz { get; }`
  Gets symmetric and jazz color scales.

- `public static IReadOnlyList<ScaleDefinition> WesternizedOriental { get; }`
  Gets westernized oriental color scales.

### `ModeCatalog`

Provides immutable catalogs of rotations for the supported scale parent collections.

**Declaration**

```csharp
public sealed class ModeCatalog
```

#### Properties

- `public IReadOnlyList<ScaleDefinition> All { get; }`
  Gets each distinct catalog definition used by recognition.

- `public IReadOnlyList<ScaleDefinition> AllWithExoticScales { get; }`
  Gets each distinct catalog definition used by recognition, including exotic scales.

- `public IReadOnlyList<ScaleDefinition> AllWithPentatonicAndExoticScales { get; }`
  Gets each distinct catalog definition used by recognition, including pentatonic and exotic scales.

- `public IReadOnlyList<ScaleDefinition> AllWithPentatonicScales { get; }`
  Gets each distinct catalog definition used by recognition, including pentatonic scales.

- `public IReadOnlyList<ScaleDefinition> ExoticScales { get; }`
  Gets curated exotic scale definitions.

- `public IReadOnlyList<ScaleDefinition> HarmonicMinorModes { get; }`
  Gets the seven generated rotations of harmonic minor.

- `public IReadOnlyList<ScaleDefinition> MajorModes { get; }`
  Gets the seven rotations of the major collection in modal order.

- `public IReadOnlyList<ScaleDefinition> MelodicMinorModes { get; }`
  Gets the seven generated rotations of ascending melodic minor.

- `public IReadOnlyList<ScaleDefinition> NaturalMinorModes { get; }`
  Gets the natural-minor rotations starting from Aeolian.

- `public IReadOnlyList<ScaleDefinition> PentatonicScales { get; }`
  Gets the standard major and minor pentatonic scales.

- `public static ModeCatalog Standard { get; }`
  Gets the shared catalog of standard modes.

#### Catalog semantics

The library exposes 52 distinct public scale definitions: 21 principal modes, 2 standard pentatonics, 25 exotic definitions, and four direct parent-collection definitions (`Major`, `NaturalMinor`, `HarmonicMinor`, and `MelodicMinorAscending`). The direct parents remain constructible through `StandardScales`, but are parallel to their corresponding first modes.

`ModeCatalog.Standard.AllWithPentatonicAndExoticScales` is the maximal recognition catalog and contains exactly 48 distinct candidates: 21 principal modes, 2 pentatonics, and 25 exotics. It deliberately excludes the four direct parent definitions to avoid duplicate collections during recognition. `ExoticScales.All` centralizes the 25 exotic definitions. `DiminishedWholeHalf` and `DiminishedHalfWhole` are compatibility aliases only; they do not add scale definitions or candidates.

### `PentatonicDerivation`

Records both the result and the provenance of a pentatonic derivation.

**Declaration**

```csharp
public sealed class PentatonicDerivation
```

#### Properties

- `public Scale Result { get; }`
  Gets the derived five-note scale.

- `public IReadOnlyList<int> SelectedDegrees { get; }`
  Gets the one-based positions retained from the source scale.

- `public Scale Source { get; }`
  Gets the original scale from which pitches were selected.

- `public PentatonicDerivationStrategy Strategy { get; }`
  Gets the strategy that produced the result.

### `PentatonicDerivationStrategy`

Specifies how a five-note scale is derived from a source scale.

**Declaration**

```csharp
public enum PentatonicDerivationStrategy
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `StandardMajorOrMinor` | 0 | Selects the unique standard major or minor pentatonic subset found in the source. |
| `SelectSourceDegrees` | 1 | Uses five explicitly supplied one-based positions from the source scale. |

- `StandardMajorOrMinor`
  Selects the unique standard major or minor pentatonic subset found in the source.

- `SelectSourceDegrees`
  Uses five explicitly supplied one-based positions from the source scale.

#### Constructors

- `public PentatonicDerivationStrategy()`
  Creates a `PentatonicDerivationStrategy` instance.

### `PentatonicScales`

Derives traceable five-note subsets from realized source scales.

**Declaration**

```csharp
public static class PentatonicScales
```

#### Methods

- `public static PentatonicDerivation FromScale(Scale source, PentatonicDerivationStrategy strategy = StandardMajorOrMinor, IReadOnlyList<int>? sourceDegrees = null)`
  Derives a pentatonic scale or throws when the requested strategy cannot produce one.

- `public static bool TryFromScale(Scale source, out PentatonicDerivation? result, PentatonicDerivationStrategy strategy = StandardMajorOrMinor, IReadOnlyList<int>? sourceDegrees = null)`
  Attempts to derive a pentatonic scale without throwing for an incompatible source or selection.

### `PitchMatchMode`

Controls whether pitch collection comparisons preserve spelling or use enharmonic equivalence.

**Declaration**

```csharp
public enum PitchMatchMode
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `PitchClass` | 0 | Compares normalized pitch classes, so enharmonic spellings such as C# and Db match. |
| `ExactSpelling` | 1 | Compares the exact written pitch spelling, including letter and accidental. |

- `PitchClass`
  Compares normalized pitch classes, so enharmonic spellings such as C# and Db match.

- `ExactSpelling`
  Compares the exact written pitch spelling, including letter and accidental.

#### Constructors

- `public PitchMatchMode()`
  Creates a `PitchMatchMode` instance.

### `Scale`

Represents an immutable realization of a scale definition on a spelled tonic.

**Declaration**

```csharp
public sealed class Scale
```

#### Properties

- `public ScaleDefinition Definition { get; }`
  Gets the formula from which the scale was realized.

- `public IReadOnlyList<SpelledPitch> Pitches { get; }`
  Gets the immutable realized pitch spellings in formula order.

- `public SpelledPitch Tonic { get; }`
  Gets the tonic spelling used to realize the scale.

#### Methods

- `public static Scale Create(SpelledPitch tonic, ScaleDefinition definition)`
  Realizes every degree of a definition above a tonic while preserving diatonic spelling.

- `public SpelledPitch Degree(int number)`
  Gets a realized pitch by its formula degree number.

- `public bool Equals(Scale? other)`
  Compares tonic, definition, and realized spellings using value semantics.

- `public override bool Equals(object? obj)`
  Compares tonic, definition, and realized spellings using value semantics.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(Scale? left, Scale? right)`
  Determines whether two scales have equal value content.

- `public static bool operator !=(Scale? left, Scale? right)`
  Determines whether two scales differ.

- `public IReadOnlyList<SpelledPitch> Degrees(int number)`
  Gets all realized pitches whose formula degree has the requested number.
  - Remarks: The returned collection is immutable and follows formula order.

### `ScaleDefinition`

Defines an immutable tonic-relative scale formula and its stable identifier.

**Declaration**

```csharp
public sealed class ScaleDefinition
```

#### Constructors

- `public ScaleDefinition(string id, IEnumerable<FormulaDegree> degrees)`
  Creates and validates a scale definition.
  - `id`: A stable ordinal identifier, not a localized display name.
  - `degrees`: Tonic-relative degrees in strictly ascending chromatic order.

#### Properties

- `public IReadOnlyList<FormulaDegree> Degrees { get; }`
  Gets the immutable ordered tonic-relative formula.

- `public string Id { get; }`
  Gets the stable, culture-independent definition identifier.

#### Methods

- `public bool Equals(ScaleDefinition? other)`
  Compares identifiers and every formula degree using value semantics.

- `public override bool Equals(object? obj)`
  Compares identifiers and every formula degree using value semantics.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ScaleDefinition? left, ScaleDefinition? right)`
  Determines whether two definitions have identical value content.

- `public static bool operator !=(ScaleDefinition? left, ScaleDefinition? right)`
  Determines whether two definitions differ in identifier or formula.

### `ScaleFamily`

Classifies a scale definition by its originating collection.

**Declaration**

```csharp
public enum ScaleFamily
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Major` | 0 | The major diatonic collection and its modes. |
| `HarmonicMinor` | 1 | The harmonic-minor collection and its modes. |
| `MelodicMinor` | 2 | The ascending melodic-minor collection and its modes. |
| `Pentatonic` | 3 | A five-note pentatonic collection. |
| `Custom` | 4 | A caller-defined collection outside the standard catalogs. |

- `Major`
  The major diatonic collection and its modes.

- `HarmonicMinor`
  The harmonic-minor collection and its modes.

- `MelodicMinor`
  The ascending melodic-minor collection and its modes.

- `Pentatonic`
  A five-note pentatonic collection.

- `Custom`
  A caller-defined collection outside the standard catalogs.

#### Constructors

- `public ScaleFamily()`
  Creates a `ScaleFamily` instance.

### `ScaleRelations`

Provides set-style relationships between realized scales or pitch collections.

**Declaration**

```csharp
public static class ScaleRelations
```

#### Methods

- `public static IReadOnlyList<SpelledPitch> GetCommonNotes(Scale first, Scale second, params Scale[] others)`
  Returns pitches from the first scale that are present in every supplied scale by pitch class.

- `public static IReadOnlyList<SpelledPitch> GetCommonNotes(PitchMatchMode matchMode, Scale first, Scale second, params Scale[] others)`
  Returns pitches from the first scale that are present in every supplied scale using the requested match mode.

- `public static IReadOnlyList<SpelledPitch> GetCommonNotes(IEnumerable<SpelledPitch> first, IEnumerable<SpelledPitch> second, params IEnumerable<SpelledPitch>[] others)`
  Returns pitches from the first collection that are present in every supplied collection by pitch class.

- `public static IReadOnlyList<SpelledPitch> GetCommonNotes(PitchMatchMode matchMode, IEnumerable<SpelledPitch> first, IEnumerable<SpelledPitch> second, params IEnumerable<SpelledPitch>[] others)`
  Returns pitches from the first collection that are present in every supplied collection using the requested match mode.

### `ScaleStructure`

Represents the cyclic semitone pattern of a scale across one octave.

**Declaration**

```csharp
public sealed class ScaleStructure
```

#### Properties

- `public string CompactPattern { get; }`
  Gets the concatenated step-symbol pattern, such as WWHWWWH for a major scale.

- `public IReadOnlyList<int> SemitoneSteps { get; }`
  Gets the ascending semitone distance from each scale tone to the next, including octave closure.

- `public IReadOnlyList<string> StepSymbols { get; }`
  Gets compact symbols for each step, using W for two semitones and H for one semitone.

#### Methods

- `public override string ToString()`
  Returns the compact pattern for diagnostic display.

### `ScaleStructures`

Calculates octave-normalized step structures for standard definitions and realized scales.

**Declaration**

```csharp
public static class ScaleStructures
```

#### Methods

- `public static ScaleStructure GetScaleStruct(string standardScaleId)`
  Returns the step structure for a standard scale or mode identified by its stable id.

- `public static ScaleStructure GetScaleStruct(ScaleDefinition definition)`
  Returns the step structure encoded by a scale definition.

- `public static ScaleStructure GetScaleStruct(Scale scale)`
  Returns the step structure of a realized scale in formula order.

- `public static ScaleStructure GetScaleStruct(IEnumerable<SpelledPitch> pitches)`
  Returns the step structure of an ordered pitch collection across one octave.

- `public static ScaleStructure GetScaleStruct(IEnumerable<Note> notes)`
  Returns the step structure of an ordered note collection, ignoring octaves after preserving pitch order.

### `StandardScales`

Provides canonical immutable definitions for the standard scales and major modes.

**Declaration**

```csharp
public static class StandardScales
```

#### Properties

- `public static ScaleDefinition Aeolian { get; }`
  Gets Aeolian, the sixth mode of the major collection and the natural minor mode.

- `public static ScaleDefinition Dorian { get; }`
  Gets Dorian, the second mode of the major collection.

- `public static ScaleDefinition HarmonicMinor { get; }`
  Gets the harmonic minor scale.

- `public static ScaleDefinition Ionian { get; }`
  Gets Ionian, the first mode of the major collection.

- `public static ScaleDefinition Locrian { get; }`
  Gets Locrian, the seventh mode of the major collection.

- `public static ScaleDefinition Lydian { get; }`
  Gets Lydian, the fourth mode of the major collection.

- `public static ScaleDefinition Major { get; }`
  Gets the seven-degree major scale.

- `public static ScaleDefinition MajorPentatonic { get; }`
  Gets the standard major pentatonic scale (degrees 1, 2, 3, 5, and 6).

- `public static ScaleDefinition MelodicMinorAscending { get; }`
  Gets the ascending melodic minor scale.

- `public static ScaleDefinition MinorPentatonic { get; }`
  Gets the standard minor pentatonic scale (degrees 1, flat 3, 4, 5, and flat 7).

- `public static ScaleDefinition Mixolydian { get; }`
  Gets Mixolydian, the fifth mode of the major collection.

- `public static ScaleDefinition NaturalMinor { get; }`
  Gets the natural minor scale.

- `public static ScaleDefinition Phrygian { get; }`
  Gets Phrygian, the third mode of the major collection.

## `Enaxos.MusicTheory.Tonality`

### `BorrowedChord`

**[V2]** Explains a chord borrowed from a particular parallel mode.

**Declaration**

```csharp
public sealed record BorrowedChord
```

#### Constructors

- `public BorrowedChord(Chord Chord, Scale SourceMode, FormulaDegree Degree, IReadOnlyList<SpelledPitch> ForeignNotes, IReadOnlyList<BorrowedNoteMotion> ChromaticLines)`
  **[V2]** Explains a chord borrowed from a particular parallel mode.
  - `Chord`: The borrowed chord.
  - `SourceMode`: The parallel mode supplying the chord.
  - `Degree`: The root degree relative to the tonic's major scale.
  - `ForeignNotes`: The chord tones absent from the home scale.
  - `ChromaticLines`: The semitone motions made possible by neighboring chords.

#### Properties

- `public Chord Chord { get; init; }`
  **[V2]** The borrowed chord.

- `public Scale SourceMode { get; init; }`
  **[V2]** The parallel mode supplying the chord.

- `public FormulaDegree Degree { get; init; }`
  **[V2]** The root degree relative to the tonic's major scale.

- `public IReadOnlyList<SpelledPitch> ForeignNotes { get; init; }`
  **[V2]** The chord tones absent from the home scale.

- `public IReadOnlyList<BorrowedNoteMotion> ChromaticLines { get; init; }`
  **[V2]** The semitone motions made possible by neighboring chords.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(BorrowedChord? left, BorrowedChord? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(BorrowedChord? left, BorrowedChord? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(BorrowedChord? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Chord Chord, out Scale SourceMode, out FormulaDegree Degree, out IReadOnlyList<SpelledPitch> ForeignNotes, out IReadOnlyList<BorrowedNoteMotion> ChromaticLines)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `BorrowedNoteMotion`

**[V2]** Describes a possible chromatic line through a borrowed chord tone.

**Declaration**

```csharp
public sealed record BorrowedNoteMotion
```

#### Constructors

- `public BorrowedNoteMotion(SpelledPitch Previous, SpelledPitch Borrowed, SpelledPitch? Next)`
  **[V2]** Describes a possible chromatic line through a borrowed chord tone.
  - `Previous`: The pitch in the previous chord.
  - `Borrowed`: The borrowed chord tone a semitone away.
  - `Next`: The continuation in the same direction, when available.

#### Properties

- `public SpelledPitch Previous { get; init; }`
  **[V2]** The pitch in the previous chord.

- `public SpelledPitch Borrowed { get; init; }`
  **[V2]** The borrowed chord tone a semitone away.

- `public SpelledPitch? Next { get; init; }`
  **[V2]** The continuation in the same direction, when available.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(BorrowedNoteMotion? left, BorrowedNoteMotion? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(BorrowedNoteMotion? left, BorrowedNoteMotion? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(BorrowedNoteMotion? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out SpelledPitch Previous, out SpelledPitch Borrowed, out SpelledPitch? Next)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `CadenceKind`

**[V2]** Identifies the harmonic pattern at a phrase ending.

**Declaration**

```csharp
public enum CadenceKind
```

#### Constructors

- `public CadenceKind()`
  **[V2]** Creates a `CadenceKind` instance.

#### Values

- `Authentic`
  **[V2]** Dominant to tonic with insufficient voice information for a finer classification.

- `PerfectAuthentic`
  **[V2]** Root-position dominant and tonic with the tonic as the final soprano pitch.

- `ImperfectAuthentic`
  **[V2]** Dominant to tonic with a known inversion or a non-tonic final soprano pitch.

- `Half`
  **[V2]** A phrase ending on the dominant.

- `Deceptive`
  **[V2]** Dominant to the chord on scale degree six.

- `Plagal`
  **[V2]** Subdominant to tonic.

### `CadenceMatch`

**[V2]** Describes a cadence pattern, its context, and its location.

**Declaration**

```csharp
public sealed record CadenceMatch
```

#### Constructors

- `public CadenceMatch(CadenceKind Kind, MusicalKey Key, int StartIndex, int EndIndex, bool IsPhraseEnding, HarmonicChord From, HarmonicChord To)`
  **[V2]** Describes a cadence pattern, its context, and its location.
  - `Kind`: The identified pattern.
  - `Key`: The key used for the interpretation.
  - `StartIndex`: The zero-based index of the first chord.
  - `EndIndex`: The zero-based index of the final chord.
  - `IsPhraseEnding`: Whether a phrase end was explicitly supplied.
  - `From`: The first chord, with any observed outer voices.
  - `To`: The final chord, with any observed outer voices.

#### Properties

- `public CadenceKind Kind { get; init; }`
  **[V2]** The identified pattern.

- `public MusicalKey Key { get; init; }`
  **[V2]** The key used for the interpretation.

- `public int StartIndex { get; init; }`
  **[V2]** The zero-based index of the first chord.

- `public int EndIndex { get; init; }`
  **[V2]** The zero-based index of the final chord.

- `public bool IsPhraseEnding { get; init; }`
  **[V2]** Whether a phrase end was explicitly supplied.

- `public HarmonicChord From { get; init; }`
  **[V2]** The first chord, with any observed outer voices.

- `public HarmonicChord To { get; init; }`
  **[V2]** The final chord, with any observed outer voices.

- `public Chord? Preparation { get; init; }`
  **[V2]** Gets an optional preparatory chord supplied for a suggested cadence.

- `public FormulaDegree FromDegree { get; }`
  **[V2]** Gets the root degree of the first chord relative to the key tonic's major scale.

- `public FormulaDegree ToDegree { get; }`
  **[V2]** Gets the root degree of the final chord relative to the key tonic's major scale.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(CadenceMatch? left, CadenceMatch? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(CadenceMatch? left, CadenceMatch? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(CadenceMatch? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out CadenceKind Kind, out MusicalKey Key, out int StartIndex, out int EndIndex, out bool IsPhraseEnding, out HarmonicChord From, out HarmonicChord To)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `Cadences`

**[V2]** Recognizes and constructs common major and minor tonal cadences.

**Declaration**

```csharp
public static class Cadences
```

#### Methods

- `public static IReadOnlyList<CadenceMatch> Analyze(MusicalKey key, IReadOnlyList<HarmonicChord> progression, IEnumerable<int>? phraseEnds = null)`
  **[V2]** Finds cadence patterns in adjacent chords, or only at supplied zero-based phrase ends.

- `public static IReadOnlyList<CadenceMatch> Suggest(MusicalKey key, CadenceKind kind, Chord? startingChord = null, Note? finalSoprano = null, Note? finalBass = null)`
  **[V2]** Constructs cadence realizations with an optional preparatory chord and final outer voices.

### `HarmonicChord`

**[V2]** Pairs a chord interpretation with any observed outer voices.

**Declaration**

```csharp
public sealed class HarmonicChord
```

#### Constructors

- `public HarmonicChord(Chord chord, Note? bass = null, Note? soprano = null)`
  **[V2]** Creates a harmonic observation from an identified chord and optional outer voices.

#### Properties

- `public Chord Chord { get; }`
  **[V2]** Gets the identified chord.

- `public Note? Bass { get; }`
  **[V2]** Gets the observed bass, when available.

- `public Note? Soprano { get; }`
  **[V2]** Gets the observed soprano, when available.

#### Methods

- `public static HarmonicChord Parse(string text)`
  **[V2]** Parses an invariant chord symbol, without assuming its voicing.

- `public static HarmonicChord FromRealization(ChordRealization realization)`
  **[V2]** Uses the lowest and highest notes of an explicit realization.

- `public static IReadOnlyList<HarmonicChord> RecognizePitches(IEnumerable<SpelledPitch> pitches)`
  **[V2]** Returns exact chord interpretations of an unordered pitch collection.

- `public static IReadOnlyList<HarmonicChord> RecognizeNotes(IEnumerable<Note> notes, ChordRecognitionOptions? options = null)`
  **[V2]** Returns ranked chord interpretations of absolute notes, retaining their outer voices.

### `HarmonicChordQuality`

Classifies the chord quality attached to a harmonic scale-degree interpretation.

**Declaration**

```csharp
public enum HarmonicChordQuality
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Major` | 0 | A major triadic quality, including supported major and dominant sevenths. |
| `Minor` | 1 | A minor triadic quality, including the supported minor seventh. |
| `Diminished` | 2 | A diminished triadic quality, including the fully diminished seventh. |
| `HalfDiminished` | 3 | A half-diminished seventh quality. |
| `Augmented` | 4 | An augmented triadic quality. |
| `Other` | 5 | A chord definition not mapped to a standard harmonic quality. |

- `Major`
  A major triadic quality, including supported major and dominant sevenths.

- `Minor`
  A minor triadic quality, including the supported minor seventh.

- `Diminished`
  A diminished triadic quality, including the fully diminished seventh.

- `HalfDiminished`
  A half-diminished seventh quality.

- `Augmented`
  An augmented triadic quality.

- `Other`
  A chord definition not mapped to a standard harmonic quality.

#### Constructors

- `public HarmonicChordQuality()`
  Creates a `HarmonicChordQuality` instance.

### `HarmonicFunction`

Describes a chord's scale-degree, quality, and inversion interpretation within a key.

**Declaration**

```csharp
public struct HarmonicFunction
```

#### Constructors

- `public HarmonicFunction(ScaleDegreeNumber degree, HarmonicChordQuality quality, int inversionNumber)`
  Creates a harmonic-function value.

- `public HarmonicFunction()`
  Creates a `HarmonicFunction` instance.

#### Properties

- `public ScaleDegreeNumber Degree { get; }`
  Gets the diatonic scale degree of the chord root.

- `public int InversionNumber { get; }`
  Gets the zero-based inversion number, where zero is root position.

- `public HarmonicChordQuality Quality { get; }`
  Gets the normalized harmonic chord quality.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(HarmonicFunction other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(HarmonicFunction left, HarmonicFunction right)`
  Determines whether two values are equal.

- `public static bool operator !=(HarmonicFunction left, HarmonicFunction right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `HarmonicFunctions`

Interprets chord roots and standard qualities in the context of a major or natural-minor key.

**Declaration**

```csharp
public static class HarmonicFunctions
```

#### Methods

- `public static HarmonicFunction Analyze(Chord chord, MusicalKey key)`
  Analyzes a chord or throws when its root is outside the supplied key.

- `public static bool TryAnalyze(Chord chord, MusicalKey key, out HarmonicFunction result)`
  Attempts to assign a diatonic harmonic function to a chord.

### `HarmonicRole`

**[V2]** Identifies a chord's broad tonal role in a major or minor key.

**Declaration**

```csharp
public enum HarmonicRole
```

#### Constructors

- `public HarmonicRole()`
  **[V2]** Creates a `HarmonicRole` instance.

#### Values

- `Tonic`
  **[V2]** Tonic or a chord from the tonic family.

- `Predominant`
  **[V2]** A chord typically used to prepare the dominant.

- `Dominant`
  **[V2]** Dominant or leading-tone harmony.

- `Other`
  **[V2]** A role that depends on a broader context.

### `Harmonization`

**[V2]** Suggests tonal harmonies for notes or progressions using a spelled major or minor collection.

**Declaration**

```csharp
public static class Harmonization
```

#### Methods

- `public static IReadOnlyList<HarmonizationCandidate> Suggest(MusicalKey key, SpelledPitch melody, Chord? previous = null, Chord? next = null, HarmonizationOptions? options = null)`
  **[V2]** Suggests chords for one melodic pitch and optional neighboring chords.

- `public static IReadOnlyList<HarmonizationCandidate> Suggest(MusicalKey key, Note melody, Chord? previous = null, Chord? next = null, HarmonizationOptions? options = null)`
  **[V2]** Suggests chords for one absolutely placed melody note.

- `public static IReadOnlyList<HarmonizationCandidate> Suggest(MusicalKey key, IReadOnlyList<MelodyNote> melody, Chord? previous = null, Chord? next = null, HarmonizationOptions? options = null)`
  **[V2]** Suggests chords for the ordered notes of one harmonic slot.

- `public static IReadOnlyList<HarmonizationCandidate> Suggest(Scale scale, SpelledPitch melody, HarmonizationOptions? options = null)`
  **[V2]** Suggests chords for one pitch using a precise scale or mode as the harmonic collection.

- `public static IReadOnlyList<HarmonizationCandidate> Suggest(Scale scale, IReadOnlyList<MelodyNote> melody, HarmonizationOptions? options = null)`
  **[V2]** Suggests harmonies from a precise scale for the ordered notes of one harmonic slot.

- `public static IReadOnlyList<HarmonizationPath> SuggestProgressions(MusicalKey key, IReadOnlyList<IReadOnlyList<MelodyNote>>? melody = null, IReadOnlyList<HarmonicChord>? original = null, IEnumerable<int>? fixedChords = null, IEnumerable<int>? phraseEnds = null, HarmonizationOptions? options = null)`
  **[V2]** Ranks sequences for one set of melodic notes per harmonic slot, an existing chord sequence, or both. Supplied chord and phrase indices are zero-based.

### `HarmonizationCandidate`

**[V2]** Describes a possible chord for a particular melodic slot.

**Declaration**

```csharp
public sealed record HarmonizationCandidate
```

#### Constructors

- `public HarmonizationCandidate(Chord Chord, FormulaDegree Degree, HarmonicRole Role, IReadOnlyList<MelodyFit> Melody, double Score, Note? RequiredBass, Scale? BorrowedFrom)`
  **[V2]** Describes a possible chord for a particular melodic slot.
  - `Chord`: The suggested chord.
  - `Degree`: The chord root relative to the tonic's major scale.
  - `Role`: The chord's plausible tonal role.
  - `Melody`: The interpretation of each melody note.
  - `Score`: The relative ranking score.
  - `RequiredBass`: The original bass note when the bass is preserved and known.
  - `BorrowedFrom`: The mode supplying an optional borrowed chord.

#### Properties

- `public Chord Chord { get; init; }`
  **[V2]** The suggested chord.

- `public FormulaDegree Degree { get; init; }`
  **[V2]** The chord root relative to the tonic's major scale.

- `public HarmonicRole Role { get; init; }`
  **[V2]** The chord's plausible tonal role.

- `public IReadOnlyList<MelodyFit> Melody { get; init; }`
  **[V2]** The interpretation of each melody note.

- `public double Score { get; init; }`
  **[V2]** The relative ranking score.

- `public Note? RequiredBass { get; init; }`
  **[V2]** The original bass note when the bass is preserved and known.

- `public Scale? BorrowedFrom { get; init; }`
  **[V2]** The mode supplying an optional borrowed chord.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(HarmonizationCandidate? left, HarmonizationCandidate? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(HarmonizationCandidate? left, HarmonizationCandidate? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(HarmonizationCandidate? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Chord Chord, out FormulaDegree Degree, out HarmonicRole Role, out IReadOnlyList<MelodyFit> Melody, out double Score, out Note? RequiredBass, out Scale? BorrowedFrom)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `HarmonizationOptions`

**[V2]** Controls the palette and preservation rules of a tonal harmonization.

**Declaration**

```csharp
public sealed record HarmonizationOptions
```

#### Constructors

- `public HarmonizationOptions()`
  **[V2]** Creates a `HarmonizationOptions` instance.

#### Properties

- `public bool IncludeSevenths { get; init; }`
  **[V2]** Gets whether to include diatonic seventh chords in the palette.

- `public bool IncludeBorrowedChords { get; init; }`
  **[V2]** Gets whether to include chords borrowed from the parallel major or natural minor.

- `public bool AllowNonChordTones { get; init; }`
  **[V2]** Gets whether to consider stepwise non-chord tones supported by the melody.

- `public bool PreserveBass { get; init; }`
  **[V2]** Gets whether known original bass notes must remain available as bass notes.

- `public bool PreserveFunction { get; init; }`
  **[V2]** Gets whether replacements must retain the broad harmonic role of the original chord.

- `public bool PreserveCadences { get; init; }`
  **[V2]** Gets whether to keep the chord pairs of recognized cadences at explicit phrase ends.

- `public int MaximumResults { get; init; }`
  **[V2]** Gets the maximum number of candidates or progressions, from 1 to 50.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(HarmonizationOptions? left, HarmonizationOptions? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(HarmonizationOptions? left, HarmonizationOptions? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(HarmonizationOptions? other)`
  **[V2]** Determines whether this value equals another value.

### `HarmonizationPath`

**[V2]** Describes a ranked chord sequence for a melody or reharmonization.

**Declaration**

```csharp
public sealed record HarmonizationPath
```

#### Constructors

- `public HarmonizationPath(IReadOnlyList<HarmonizationCandidate> Chords, double Score)`
  **[V2]** Describes a ranked chord sequence for a melody or reharmonization.
  - `Chords`: The chosen chord and melodic interpretation at each slot.
  - `Score`: The relative fit of the complete sequence.

#### Properties

- `public IReadOnlyList<HarmonizationCandidate> Chords { get; init; }`
  **[V2]** The chosen chord and melodic interpretation at each slot.

- `public double Score { get; init; }`
  **[V2]** The relative fit of the complete sequence.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(HarmonizationPath? left, HarmonizationPath? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(HarmonizationPath? left, HarmonizationPath? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(HarmonizationPath? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out IReadOnlyList<HarmonizationCandidate> Chords, out double Score)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `KeyMode`

Identifies the major or minor mode of a tonal key.

**Declaration**

```csharp
public enum KeyMode
```

#### Values

| Name | Value | Description |
|---|---:|---|
| `Major` | 0 | A major key. |
| `Minor` | 1 | A minor key. |

- `Major`
  A major key.

- `Minor`
  A minor key.

#### Constructors

- `public KeyMode()`
  Creates a `KeyMode` instance.

### `KeyRelationships`

Computes standard relative and parallel relationships between major and minor keys.

**Declaration**

```csharp
public static class KeyRelationships
```

#### Methods

- `public static MusicalKey ParallelOf(MusicalKey key)`
  Gets the opposite mode on the same written tonic.

- `public static MusicalKey RelativeOf(MusicalKey key)`
  Gets the key sharing the same signature in the opposite mode.

### `KeySignature`

Represents a conventional key signature from seven flats through seven sharps.

**Declaration**

```csharp
public sealed class KeySignature
```

#### Properties

- `public Accidental Accidental { get; }`
  Gets the common accidental applied by the signature, or natural for an empty signature.

- `public int AccidentalCount { get; }`
  Gets the number of altered letters in the signature.

- `public IReadOnlyList<NoteLetter> AlteredLetters { get; }`
  Gets altered letters in conventional accumulation order.

- `public int Fifths { get; }`
  Gets the signed circle-of-fifths coordinate: negative for flats and positive for sharps.

#### Methods

- `public bool Equals(KeySignature? other)`
  Compares signatures by their signed fifths coordinate.

- `public override bool Equals(object? obj)`
  Compares signatures by their signed fifths coordinate.

- `public static KeySignature For(MusicalKey key)`
  Gets the conventional signature for a major or minor key spelling.
  - Throws `ArgumentException`: The spelling has no conventional signature in the supported range.

- `public static KeySignature FromFifths(int fifths)`
  Creates a signature from a signed fifths coordinate in the range -7 through +7.

- `public override int GetHashCode()`
  Returns a hash code for this value.

### `MelodicKeyCandidate`

**[V2]** Reports how well a key explains pitches or an ordered melody.

**Declaration**

```csharp
public sealed record MelodicKeyCandidate
```

#### Constructors

- `public MelodicKeyCandidate(MusicalKey Key, double Score, IReadOnlyList<SpelledPitch> CompatiblePitches, IReadOnlyList<SpelledPitch> OutsidePitches, bool HasLeadingToneArrival)`
  **[V2]** Reports how well a key explains pitches or an ordered melody.
  - `Key`: The candidate key.
  - `Score`: The relative evidence score, not a probability.
  - `CompatiblePitches`: The observed pitches explained by the key.
  - `OutsidePitches`: The observed pitches outside the interpreted collection.
  - `HasLeadingToneArrival`: Whether an ordered melody ends with a raised or diatonic leading tone resolving to the tonic.

#### Properties

- `public MusicalKey Key { get; init; }`
  **[V2]** The candidate key.

- `public double Score { get; init; }`
  **[V2]** The relative evidence score, not a probability.

- `public IReadOnlyList<SpelledPitch> CompatiblePitches { get; init; }`
  **[V2]** The observed pitches explained by the key.

- `public IReadOnlyList<SpelledPitch> OutsidePitches { get; init; }`
  **[V2]** The observed pitches outside the interpreted collection.

- `public bool HasLeadingToneArrival { get; init; }`
  **[V2]** Whether an ordered melody ends with a raised or diatonic leading tone resolving to the tonic.

- `public bool MatchesKeySignature { get; init; }`
  **[V2]** Gets whether the candidate matches the supplied key signature.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(MelodicKeyCandidate? left, MelodicKeyCandidate? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(MelodicKeyCandidate? left, MelodicKeyCandidate? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(MelodicKeyCandidate? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out MusicalKey Key, out double Score, out IReadOnlyList<SpelledPitch> CompatiblePitches, out IReadOnlyList<SpelledPitch> OutsidePitches, out bool HasLeadingToneArrival)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `MelodyFit`

**[V2]** Explains the role of one melodic pitch over a candidate chord.

**Declaration**

```csharp
public sealed record MelodyFit
```

#### Constructors

- `public MelodyFit(MelodyNote Note, MelodyFitKind Kind, FormulaDegree? ChordDegree)`
  **[V2]** Explains the role of one melodic pitch over a candidate chord.
  - `Note`: The written melody note and its emphasis.
  - `Kind`: Its interpretation over the candidate chord.
  - `ChordDegree`: The chord formula degree for chord tones, including extensions.

#### Properties

- `public MelodyNote Note { get; init; }`
  **[V2]** The written melody note and its emphasis.

- `public MelodyFitKind Kind { get; init; }`
  **[V2]** Its interpretation over the candidate chord.

- `public FormulaDegree? ChordDegree { get; init; }`
  **[V2]** The chord formula degree for chord tones, including extensions.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(MelodyFit? left, MelodyFit? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(MelodyFit? left, MelodyFit? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(MelodyFit? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out MelodyNote Note, out MelodyFitKind Kind, out FormulaDegree? ChordDegree)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `MelodyFitKind`

**[V2]** Classifies a melody note in a proposed harmonization.

**Declaration**

```csharp
public enum MelodyFitKind
```

#### Constructors

- `public MelodyFitKind()`
  **[V2]** Creates a `MelodyFitKind` instance.

#### Values

- `ChordTone`
  **[V2]** The melody pitch is part of the chord.

- `PassingTone`
  **[V2]** An unaccented note between two chord tones in stepwise motion.

- `Appoggiatura`
  **[V2]** An accented note approached by leap and resolved by step in the opposite direction.

- `Suspension`
  **[V2]** A repeated or held pitch resolving down by step to a chord tone.

### `MelodyNote`

**[V2]** Represents a melodic pitch with optional relative duration or emphasis.

**Declaration**

```csharp
public readonly record struct MelodyNote
```

#### Constructors

- `public MelodyNote()`
  **[V2]** Creates a `MelodyNote` instance.

- `public MelodyNote(SpelledPitch pitch, double weight = 1, bool isAccented = true)`
  **[V2]** Creates a note with a written pitch, relative weight, and accent.

- `public MelodyNote(Note note, double weight = 1, bool isAccented = true)`
  **[V2]** Uses the written pitch of a note whose octave is known.

#### Properties

- `public SpelledPitch Pitch { get; }`
  **[V2]** Gets the written melodic pitch.

- `public double Weight { get; }`
  **[V2]** Gets the positive relative duration or analytical weight.

- `public bool IsAccented { get; }`
  **[V2]** Gets whether the pitch is metrically accented.

- `public Note? AbsoluteNote { get; }`
  **[V2]** Gets the original note when an octave was supplied.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(MelodyNote left, MelodyNote right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(MelodyNote left, MelodyNote right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(MelodyNote other)`
  **[V2]** Determines whether this value equals another value.

### `ModalInterchange`

**[V2]** Compares parallel scales and finds chords supplied by their alternate modal collections.

**Declaration**

```csharp
public static class ModalInterchange
```

#### Methods

- `public static ParallelScaleComparison Compare(Scale home, Scale parallel)`
  **[V2]** Compares written scale degrees on the same tonic, including added or missing degrees.

- `public static IReadOnlyList<BorrowedChord> Suggest(Scale home, IEnumerable<Scale>? from = null, bool sevenths = false, Chord? previous = null, Chord? next = null, SpelledPitch? melody = null)`
  **[V2]** Proposes borrowed chords using the seven parallel modes of the major collection by default.

- `public static IReadOnlyList<BorrowedChord> Analyze(Scale home, Chord chord, IEnumerable<Scale>? from = null, Chord? previous = null, Chord? next = null)`
  **[V2]** Finds the parallel modes whose stacked triads or sevenths explain an observed chord.

### `ModulationPath`

**[V2]** Describes a possible modulation and the cadence proposed for its arrival.

**Declaration**

```csharp
public sealed record ModulationPath
```

#### Constructors

- `public ModulationPath(MusicalKey From, MusicalKey To, ModulationStrategy Strategy, IReadOnlyList<Chord> Progression, ModulationPivot? Pivot, CadenceMatch Arrival)`
  **[V2]** Describes a possible modulation and the cadence proposed for its arrival.
  - `From`: The starting key.
  - `To`: The proposed destination.
  - `Strategy`: The transition mechanism.
  - `Progression`: The suggested chord sequence.
  - `Pivot`: The shared chord, when applicable.
  - `Arrival`: The proposed arrival cadence in the destination.

#### Properties

- `public MusicalKey From { get; init; }`
  **[V2]** The starting key.

- `public MusicalKey To { get; init; }`
  **[V2]** The proposed destination.

- `public ModulationStrategy Strategy { get; init; }`
  **[V2]** The transition mechanism.

- `public IReadOnlyList<Chord> Progression { get; init; }`
  **[V2]** The suggested chord sequence.

- `public ModulationPivot? Pivot { get; init; }`
  **[V2]** The shared chord, when applicable.

- `public CadenceMatch Arrival { get; init; }`
  **[V2]** The proposed arrival cadence in the destination.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(ModulationPath? left, ModulationPath? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(ModulationPath? left, ModulationPath? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(ModulationPath? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out MusicalKey From, out MusicalKey To, out ModulationStrategy Strategy, out IReadOnlyList<Chord> Progression, out ModulationPivot? Pivot, out CadenceMatch Arrival)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `ModulationPivot`

**[V2]** Describes a chord's two readings around a change of tonal center.

**Declaration**

```csharp
public sealed record ModulationPivot
```

#### Constructors

- `public ModulationPivot(Chord Chord, FormulaDegree SourceDegree, FormulaDegree TargetDegree, Scale? BorrowedFrom = null, int? Index = null)`
  **[V2]** Describes a chord's two readings around a change of tonal center.
  - `Chord`: The shared chord.
  - `SourceDegree`: Its root degree relative to the source tonic's major scale.
  - `TargetDegree`: Its root degree relative to the target tonic's major scale.
  - `BorrowedFrom`: The source's parallel mode when the chord is borrowed.
  - `Index`: The zero-based position of the pivot, when it belongs to a progression.

#### Properties

- `public Chord Chord { get; init; }`
  **[V2]** The shared chord.

- `public FormulaDegree SourceDegree { get; init; }`
  **[V2]** Its root degree relative to the source tonic's major scale.

- `public FormulaDegree TargetDegree { get; init; }`
  **[V2]** Its root degree relative to the target tonic's major scale.

- `public Scale? BorrowedFrom { get; init; }`
  **[V2]** The source's parallel mode when the chord is borrowed.

- `public int? Index { get; init; }`
  **[V2]** The zero-based position of the pivot, when it belongs to a progression.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(ModulationPivot? left, ModulationPivot? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(ModulationPivot? left, ModulationPivot? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(ModulationPivot? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Chord Chord, out FormulaDegree SourceDegree, out FormulaDegree TargetDegree, out Scale? BorrowedFrom, out int? Index)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `Modulations`

**[V2]** Finds common chords and proposes routes between tonal centers.

**Declaration**

```csharp
public static class Modulations
```

#### Methods

- `public static IReadOnlyList<ModulationPivot> FindPivots(Scale from, Scale to, bool sevenths = false)`
  **[V2]** Lists triads or seventh chords shared by two spelled scales.

- `public static IReadOnlyList<ModulationPath> Suggest(MusicalKey from, MusicalKey to, ModulationStrategy strategy = DiatonicPivot, Chord? startingChord = null, int maxChords = 4, SpelledPitch? heldPitch = null, CadenceKind arrival = Authentic, bool sevenths = false)`
  **[V2]** Suggests routes with a requested arrival cadence. The chord budget includes the supplied starting chord.

- `public static IReadOnlyList<ModulationPath> Suggest(MusicalKey from, SpelledPitch targetTonic, ModulationStrategy strategy = DiatonicPivot, Chord? startingChord = null, int maxChords = 4, SpelledPitch? heldPitch = null)`
  **[V2]** Explores both major and minor destinations on a specified tonic.

### `ModulationStrategy`

**[V2]** Specifies the harmonic mechanism used to approach the destination.

**Declaration**

```csharp
public enum ModulationStrategy
```

#### Constructors

- `public ModulationStrategy()`
  **[V2]** Creates a `ModulationStrategy` instance.

#### Values

- `DiatonicPivot`
  **[V2]** A chord belonging to both original scales.

- `BorrowedPivot`
  **[V2]** A chord borrowed from a mode parallel to the source key, shared with the destination.

- `DirectDominant`
  **[V2]** A direct approach through the destination's dominant.

### `MusicalKey`

Identifies a tonal key by its tonic spelling and major/minor mode.

**Declaration**

```csharp
public struct MusicalKey
```

#### Constructors

- `public MusicalKey(SpelledPitch tonic, KeyMode mode)`
  Creates a musical key.
  - `tonic`: The written tonic spelling.
  - `mode`: The major or minor key mode.

- `public MusicalKey()`
  Creates a `MusicalKey` instance.

#### Properties

- `public KeyMode Mode { get; }`
  Gets the major or minor mode.

- `public SpelledPitch Tonic { get; }`
  Gets the tonic spelling.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(MusicalKey other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static MusicalKey Major(SpelledPitch tonic)`
  Creates a major key on the supplied tonic.

- `public static MusicalKey Minor(SpelledPitch tonic)`
  Creates a minor key on the supplied tonic.

- `public static bool operator ==(MusicalKey left, MusicalKey right)`
  Determines whether two values are equal.

- `public static bool operator !=(MusicalKey left, MusicalKey right)`
  Determines whether two values are different.

- `public static MusicalKey Parse(string text)`
  Parses a key using a major/minor suffix, a compact m suffix, or no suffix for major.

- `public override string ToString()`
  Returns the invariant tonic followed by major or minor.

### `ParallelDegreeChange`

**[V2]** Describes the notes associated with a degree that differs between parallel scales.

**Declaration**

```csharp
public sealed record ParallelDegreeChange
```

#### Constructors

- `public ParallelDegreeChange(int Degree, IReadOnlyList<SpelledPitch> HomePitches, IReadOnlyList<SpelledPitch> ParallelPitches)`
  **[V2]** Describes the notes associated with a degree that differs between parallel scales.
  - `Degree`: The one-based written degree.
  - `HomePitches`: The home scale's spellings for that degree.
  - `ParallelPitches`: The parallel scale's spellings for that degree.

#### Properties

- `public int Degree { get; init; }`
  **[V2]** The one-based written degree.

- `public IReadOnlyList<SpelledPitch> HomePitches { get; init; }`
  **[V2]** The home scale's spellings for that degree.

- `public IReadOnlyList<SpelledPitch> ParallelPitches { get; init; }`
  **[V2]** The parallel scale's spellings for that degree.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(ParallelDegreeChange? left, ParallelDegreeChange? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(ParallelDegreeChange? left, ParallelDegreeChange? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(ParallelDegreeChange? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out int Degree, out IReadOnlyList<SpelledPitch> HomePitches, out IReadOnlyList<SpelledPitch> ParallelPitches)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `ParallelScaleComparison`

**[V2]** Compares two collections sharing the same written tonic.

**Declaration**

```csharp
public sealed record ParallelScaleComparison
```

#### Constructors

- `public ParallelScaleComparison(Scale Home, Scale Parallel, IReadOnlyList<SpelledPitch> CommonNotes, IReadOnlyList<ParallelDegreeChange> ChangedDegrees)`
  **[V2]** Compares two collections sharing the same written tonic.
  - `Home`: The original scale.
  - `Parallel`: The scale with the same tonic.
  - `CommonNotes`: The shared written pitches.
  - `ChangedDegrees`: The added, removed, or altered scale degrees.

#### Properties

- `public Scale Home { get; init; }`
  **[V2]** The original scale.

- `public Scale Parallel { get; init; }`
  **[V2]** The scale with the same tonic.

- `public IReadOnlyList<SpelledPitch> CommonNotes { get; init; }`
  **[V2]** The shared written pitches.

- `public IReadOnlyList<ParallelDegreeChange> ChangedDegrees { get; init; }`
  **[V2]** The added, removed, or altered scale degrees.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(ParallelScaleComparison? left, ParallelScaleComparison? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(ParallelScaleComparison? left, ParallelScaleComparison? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(ParallelScaleComparison? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Scale Home, out Scale Parallel, out IReadOnlyList<SpelledPitch> CommonNotes, out IReadOnlyList<ParallelDegreeChange> ChangedDegrees)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `ResolutionKind`

**[V2]** Identifies the harmonic reason for an expected voice motion.

**Declaration**

```csharp
public enum ResolutionKind
```

#### Constructors

- `public ResolutionKind()`
  **[V2]** Creates a `ResolutionKind` instance.

#### Values

- `LeadingTone`
  **[V2]** A leading tone rising to its tonic.

- `DominantSeventh`
  **[V2]** A dominant seventh descending by a diatonic step.

### `ScaleChord`

Describes one basic chord obtained by stacking alternate degrees of a supported scale.

**Declaration**

```csharp
public sealed class ScaleChord
```

#### Properties

- `public Chord Chord { get; }`
  Gets the realized chord with its root and chord-tone spellings.

- `public ScaleDegreeNumber Degree { get; }`
  Gets the one-based scale degree used as the chord root.

- `public HarmonicFunction Function { get; }`
  Gets the harmonic-function value that can be formatted as a Roman numeral.

- `public HarmonicChordQuality Quality { get; }`
  Gets the normalized quality used for Roman-numeral formatting.

- `public Scale SourceScale { get; }`
  Gets the realized scale from which the chord was derived.

### `ScaleDegreeNumber`

Represents a validated one-based scale degree number.

**Declaration**

```csharp
public struct ScaleDegreeNumber
```

#### Constructors

- `public ScaleDegreeNumber(int value)`
  Creates a scale-degree number.
  - `value`: A value from 1 through 12.

- `public ScaleDegreeNumber()`
  Creates a `ScaleDegreeNumber` instance.

#### Properties

- `public int Value { get; }`
  Gets the one-based degree value.

#### Methods

- `public override bool Equals(object obj)`
  Determines whether this value equals another value.

- `public bool Equals(ScaleDegreeNumber other)`
  Determines whether this value equals another value.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public static bool operator ==(ScaleDegreeNumber left, ScaleDegreeNumber right)`
  Determines whether two values are equal.

- `public static bool operator !=(ScaleDegreeNumber left, ScaleDegreeNumber right)`
  Determines whether two values are different.

- `public override string ToString()`
  Returns the string representation of this value.

### `ScaleHarmony`

Builds basic scale-degree chords from realized scales.

**Declaration**

```csharp
public static class ScaleHarmony
```

#### Methods

- `public static IReadOnlyList<ScaleChord> GetDiatonicTriads(Scale scale)`
  Returns one three-note chord per degree by stacking alternate tones of a scale.

- `public static IReadOnlyList<ScaleChord> GetDiatonicSevenths(Scale scale)`
  **[V2]** Stacks four alternate tones from each degree of a seven-degree scale.

- `public static IReadOnlyList<Chord> GetContainedStandardChords(Scale scale)`
  Returns standard chords whose pitch classes are fully contained in the scale.
  - Remarks: This method is collection-based and does not infer harmonic function or Roman numerals. Roots are tried in scale order, and chord definitions are tried in `All` order.

- `public static IReadOnlyList<Chord> GetContainedChords(Scale scale, IEnumerable<ChordDefinition> catalog)`
  Returns chords from the supplied catalog whose pitch classes are fully contained in the scale.
  - Remarks: This method compares pitch classes rather than stacked scale degrees. It is intended for collections such as octatonic scales where many standard triads and seventh chords are available without implying tonal function. Results are immutable and deterministic.

### `SecondaryDominantMatch`

**[V2]** Describes an applied dominant and its diatonic target.

**Declaration**

```csharp
public sealed record SecondaryDominantMatch
```

#### Constructors

- `public SecondaryDominantMatch(MusicalKey Key, Chord Dominant, Chord Target, ScaleDegreeNumber TargetDegree, SpelledPitch LeadingTone, int? Index, bool ResolvesToTarget, bool ReturnsToHome)`
  **[V2]** Describes an applied dominant and its diatonic target.
  - `Key`: The home key.
  - `Dominant`: The applied dominant chord.
  - `Target`: The expected target, or the observed chord if it resolves.
  - `TargetDegree`: The scale degree of the target in the home key.
  - `LeadingTone`: The raised or diatonic third of the applied dominant.
  - `Index`: The zero-based position of the dominant, when it was analyzed.
  - `ResolvesToTarget`: Whether the next chord realizes the expected target.
  - `ReturnsToHome`: Whether a home dominant and tonic immediately follow the target.

#### Properties

- `public MusicalKey Key { get; init; }`
  **[V2]** The home key.

- `public Chord Dominant { get; init; }`
  **[V2]** The applied dominant chord.

- `public Chord Target { get; init; }`
  **[V2]** The expected target, or the observed chord if it resolves.

- `public ScaleDegreeNumber TargetDegree { get; init; }`
  **[V2]** The scale degree of the target in the home key.

- `public SpelledPitch LeadingTone { get; init; }`
  **[V2]** The raised or diatonic third of the applied dominant.

- `public int? Index { get; init; }`
  **[V2]** The zero-based position of the dominant, when it was analyzed.

- `public bool ResolvesToTarget { get; init; }`
  **[V2]** Whether the next chord realizes the expected target.

- `public bool ReturnsToHome { get; init; }`
  **[V2]** Whether a home dominant and tonic immediately follow the target.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(SecondaryDominantMatch? left, SecondaryDominantMatch? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(SecondaryDominantMatch? left, SecondaryDominantMatch? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(SecondaryDominantMatch? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out MusicalKey Key, out Chord Dominant, out Chord Target, out ScaleDegreeNumber TargetDegree, out SpelledPitch LeadingTone, out int? Index, out bool ResolvesToTarget, out bool ReturnsToHome)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `SecondaryDominants`

**[V2]** Analyzes and proposes dominants of diatonic major and minor chords.

**Declaration**

```csharp
public static class SecondaryDominants
```

#### Methods

- `public static IReadOnlyList<SecondaryDominantMatch> Analyze(MusicalKey key, IReadOnlyList<HarmonicChord> progression)`
  **[V2]** Finds applied dominants and reports whether their expected targets follow.

- `public static IReadOnlyList<SecondaryDominantMatch> Analyze(MusicalKey key, Chord chord, Chord? next = null)`
  **[V2]** Analyzes a single chord with an optional observed successor.

- `public static SecondaryDominantMatch? Suggest(MusicalKey key, ScaleDegreeNumber target, bool seventh = true)`
  **[V2]** Proposes an applied dominant for an eligible diatonic target degree.

- `public static SecondaryDominantMatch? Suggest(MusicalKey key, Chord target, bool seventh = true)`
  **[V2]** Proposes an applied dominant for an eligible diatonic target chord.

### `TendencyResolution`

**[V2]** Describes a tonal tendency supported by the source and destination chords.

**Declaration**

```csharp
public sealed record TendencyResolution
```

#### Constructors

- `public TendencyResolution(SpelledPitch From, SpelledPitch To, ResolutionKind Kind)`
  **[V2]** Describes a tonal tendency supported by the source and destination chords.
  - `From`: The pitch that has the tendency.
  - `To`: The expected destination pitch.
  - `Kind`: The reason for the tendency.

#### Properties

- `public SpelledPitch From { get; init; }`
  **[V2]** The pitch that has the tendency.

- `public SpelledPitch To { get; init; }`
  **[V2]** The expected destination pitch.

- `public ResolutionKind Kind { get; init; }`
  **[V2]** The reason for the tendency.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(TendencyResolution? left, TendencyResolution? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(TendencyResolution? left, TendencyResolution? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(TendencyResolution? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out SpelledPitch From, out SpelledPitch To, out ResolutionKind Kind)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `TonalCenterCandidate`

**[V2]** Describes a tonal interpretation and the clues used to rank it.

**Declaration**

```csharp
public sealed record TonalCenterCandidate
```

#### Constructors

- `public TonalCenterCandidate(MusicalKey Key, int Score, IReadOnlyList<TonalChordEvidence> Evidence)`
  **[V2]** Describes a tonal interpretation and the clues used to rank it.
  - `Key`: The candidate key.
  - `Score`: The relative evidence score for this region.
  - `Evidence`: The evidence in original progression order.

#### Properties

- `public MusicalKey Key { get; init; }`
  **[V2]** The candidate key.

- `public int Score { get; init; }`
  **[V2]** The relative evidence score for this region.

- `public IReadOnlyList<TonalChordEvidence> Evidence { get; init; }`
  **[V2]** The evidence in original progression order.

- `public bool MatchesKeySignature { get; init; }`
  **[V2]** Gets whether the candidate matches the supplied key signature.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(TonalCenterCandidate? left, TonalCenterCandidate? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(TonalCenterCandidate? left, TonalCenterCandidate? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(TonalCenterCandidate? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out MusicalKey Key, out int Score, out IReadOnlyList<TonalChordEvidence> Evidence)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `TonalCenters`

**[V2]** Ranks major and minor tonal centers using collections, cadences, and phrase boundaries.

**Declaration**

```csharp
public static class TonalCenters
```

#### Methods

- `public static IReadOnlyList<TonalRegion> Analyze(IReadOnlyList<HarmonicChord> progression, IEnumerable<int>? phraseEnds = null, MusicalKey? startingKey = null, int maximumCandidates = 3, KeySignature? signature = null)`
  **[V2]** Ranks centers for each explicit phrase, or uses strong arrivals to propose phrase boundaries.

- `public static IReadOnlyList<MelodicKeyCandidate> FindCompatibleKeys(IEnumerable<SpelledPitch> pitches, int maximumCandidates = 6, KeySignature? signature = null)`
  **[V2]** Ranks compatible keys from an unordered pitch collection.

- `public static IReadOnlyList<MelodicKeyCandidate> AnalyzeMelody(IReadOnlyList<MelodyNote> melody, bool endsPhrase = true, int maximumCandidates = 6, KeySignature? signature = null)`
  **[V2]** Ranks keys from weighted melodic notes and an optional phrase-ending inference.

### `TonalChordEvidence`

**[V2]** Associates a clue with a chord in the original progression.

**Declaration**

```csharp
public sealed record TonalChordEvidence
```

#### Constructors

- `public TonalChordEvidence(int Index, TonalEvidenceKind Kind, Chord Chord, SpelledPitch? LeadingTone = null)`
  **[V2]** Associates a clue with a chord in the original progression.
  - `Index`: The zero-based position of the chord.
  - `Kind`: The evidence category.
  - `Chord`: The observed chord.
  - `LeadingTone`: The note supporting a dominant or dominant-to-tonic reading, when applicable.

#### Properties

- `public int Index { get; init; }`
  **[V2]** The zero-based position of the chord.

- `public TonalEvidenceKind Kind { get; init; }`
  **[V2]** The evidence category.

- `public Chord Chord { get; init; }`
  **[V2]** The observed chord.

- `public SpelledPitch? LeadingTone { get; init; }`
  **[V2]** The note supporting a dominant or dominant-to-tonic reading, when applicable.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(TonalChordEvidence? left, TonalChordEvidence? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(TonalChordEvidence? left, TonalChordEvidence? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(TonalChordEvidence? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out int Index, out TonalEvidenceKind Kind, out Chord Chord, out SpelledPitch? LeadingTone)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `TonalEvidenceKind`

**[V2]** Identifies a tonal clue found in a progression.

**Declaration**

```csharp
public enum TonalEvidenceKind
```

#### Constructors

- `public TonalEvidenceKind()`
  **[V2]** Creates a `TonalEvidenceKind` instance.

#### Values

- `DiatonicChord`
  **[V2]** A chord belonging to the natural key collection.

- `TonicChord`
  **[V2]** A tonic chord with the expected major or minor quality.

- `DominantChord`
  **[V2]** A chord with the major dominant's function and spelling.

- `AuthenticArrival`
  **[V2]** A dominant followed by the tonic.

- `PhraseEnding`
  **[V2]** A tonic arrival at a declared phrase end.

- `ChromaticChord`
  **[V2]** A chord outside the natural collection and outside the primary dominant function.

- `AppliedDominant`
  **[V2]** An applied dominant that resolves to a chord of the current key.

### `TonalRegion`

**[V2]** Describes the possible center of a consecutive passage.

**Declaration**

```csharp
public sealed record TonalRegion
```

#### Constructors

- `public TonalRegion(int StartIndex, int EndIndex, IReadOnlyList<TonalCenterCandidate> Candidates, ModulationPivot? Pivot, IReadOnlyList<SecondaryDominantMatch> Tonicizations, bool IsAmbiguous)`
  **[V2]** Describes the possible center of a consecutive passage.
  - `StartIndex`: The zero-based index of the first chord.
  - `EndIndex`: The inclusive, zero-based index of the final chord.
  - `Candidates`: The ranked tonal interpretations.
  - `Pivot`: A common chord near the boundary with the previous region, when found.
  - `Tonicizations`: Resolved applied dominants within the region's strongest reading.
  - `IsAmbiguous`: Whether the evidence is close or the passage offers only a brief, unconfirmed arrival.

#### Properties

- `public int StartIndex { get; init; }`
  **[V2]** The zero-based index of the first chord.

- `public int EndIndex { get; init; }`
  **[V2]** The inclusive, zero-based index of the final chord.

- `public IReadOnlyList<TonalCenterCandidate> Candidates { get; init; }`
  **[V2]** The ranked tonal interpretations.

- `public ModulationPivot? Pivot { get; init; }`
  **[V2]** A common chord near the boundary with the previous region, when found.

- `public IReadOnlyList<SecondaryDominantMatch> Tonicizations { get; init; }`
  **[V2]** Resolved applied dominants within the region's strongest reading.

- `public bool IsAmbiguous { get; init; }`
  **[V2]** Whether the evidence is close or the passage offers only a brief, unconfirmed arrival.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(TonalRegion? left, TonalRegion? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(TonalRegion? left, TonalRegion? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(TonalRegion? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out int StartIndex, out int EndIndex, out IReadOnlyList<TonalCenterCandidate> Candidates, out ModulationPivot? Pivot, out IReadOnlyList<SecondaryDominantMatch> Tonicizations, out bool IsAmbiguous)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `VoiceLeading`

**[V2]** Analyzes tonal resolutions and finds close, ordered realizations.

**Declaration**

```csharp
public static class VoiceLeading
```

#### Methods

- `public static IReadOnlyList<VoiceLeadingAnalysis> SuggestResolutions(Chord source, MusicalKey key)`
  **[V2]** Proposes authentic, deceptive, or applied dominant destinations from a source chord.

- `public static VoiceLeadingAnalysis Analyze(Chord source, Chord target, MusicalKey? key = null)`
  **[V2]** Analyzes two chord spellings for common notes and expected resolutions.

- `public static VoiceLeadingAnalysis Analyze(ChordRealization source, ChordRealization target, MusicalKey? key = null)`
  **[V2]** Analyzes two voiced chords with the same number of voices.

- `public static IReadOnlyList<VoiceLeadingSuggestion> Suggest(ChordRealization source, Chord target, MusicalKey? key = null, VoiceLeadingOptions? options = null)`
  **[V2]** Proposes scored target realizations, preserving the number and order of voices.

### `VoiceLeadingAnalysis`

**[V2]** Describes the harmonic tendencies of a transition and any observed movements.

**Declaration**

```csharp
public sealed record VoiceLeadingAnalysis
```

#### Constructors

- `public VoiceLeadingAnalysis(Chord Source, Chord Target, IReadOnlyList<SpelledPitch> CommonNotes, IReadOnlyList<TendencyResolution> Resolutions, IReadOnlyList<VoiceMotion> Motions)`
  **[V2]** Describes the harmonic tendencies of a transition and any observed movements.
  - `Source`: The source chord.
  - `Target`: The destination chord.
  - `CommonNotes`: The shared written pitches.
  - `Resolutions`: The expected tonal resolutions supported by the destination.
  - `Motions`: The observed motions, when both voicings are known.

#### Properties

- `public Chord Source { get; init; }`
  **[V2]** The source chord.

- `public Chord Target { get; init; }`
  **[V2]** The destination chord.

- `public IReadOnlyList<SpelledPitch> CommonNotes { get; init; }`
  **[V2]** The shared written pitches.

- `public IReadOnlyList<TendencyResolution> Resolutions { get; init; }`
  **[V2]** The expected tonal resolutions supported by the destination.

- `public IReadOnlyList<VoiceMotion> Motions { get; init; }`
  **[V2]** The observed motions, when both voicings are known.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(VoiceLeadingAnalysis? left, VoiceLeadingAnalysis? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(VoiceLeadingAnalysis? left, VoiceLeadingAnalysis? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(VoiceLeadingAnalysis? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Chord Source, out Chord Target, out IReadOnlyList<SpelledPitch> CommonNotes, out IReadOnlyList<TendencyResolution> Resolutions, out IReadOnlyList<VoiceMotion> Motions)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `VoiceLeadingOptions`

**[V2]** Constrains how a target chord may be voiced.

**Declaration**

```csharp
public sealed record VoiceLeadingOptions
```

#### Constructors

- `public VoiceLeadingOptions()`
  **[V2]** Creates a `VoiceLeadingOptions` instance.

#### Properties

- `public Note? Bass { get; init; }`
  **[V2]** Gets a required target bass.

- `public Note? Soprano { get; init; }`
  **[V2]** Gets a required target soprano.

- `public IReadOnlyList<VoiceRange>? Ranges { get; init; }`
  **[V2]** Gets optional per-voice ranges in ascending voice order.

- `public int MaximumSemitoneMotion { get; init; }`
  **[V2]** Gets the greatest permitted chromatic displacement per voice, from 0 to 24.

- `public bool RequireAllChordTones { get; init; }`
  **[V2]** Gets whether the realization must include all tones of the destination chord.

- `public bool AvoidParallelPerfectIntervals { get; init; }`
  **[V2]** Gets whether to exclude parallel perfect fifths and octaves between moving voices.

- `public int MaximumResults { get; init; }`
  **[V2]** Gets the maximum number of realizations to return, from 1 to 100.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(VoiceLeadingOptions? left, VoiceLeadingOptions? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(VoiceLeadingOptions? left, VoiceLeadingOptions? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(VoiceLeadingOptions? other)`
  **[V2]** Determines whether this value equals another value.

### `VoiceLeadingSuggestion`

**[V2]** Describes a concrete destination voicing and its movement cost.

**Declaration**

```csharp
public sealed record VoiceLeadingSuggestion
```

#### Constructors

- `public VoiceLeadingSuggestion(ChordRealization Realization, VoiceLeadingAnalysis Analysis, int Cost)`
  **[V2]** Describes a concrete destination voicing and its movement cost.
  - `Realization`: The proposed destination voicing.
  - `Analysis`: Its harmonic and voice-by-voice analysis.
  - `Cost`: Semitone distance with penalties for unresolved tendencies, lower is closer.

#### Properties

- `public ChordRealization Realization { get; init; }`
  **[V2]** The proposed destination voicing.

- `public VoiceLeadingAnalysis Analysis { get; init; }`
  **[V2]** Its harmonic and voice-by-voice analysis.

- `public int Cost { get; init; }`
  **[V2]** Semitone distance with penalties for unresolved tendencies, lower is closer.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(VoiceLeadingSuggestion? left, VoiceLeadingSuggestion? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(VoiceLeadingSuggestion? left, VoiceLeadingSuggestion? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(VoiceLeadingSuggestion? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out ChordRealization Realization, out VoiceLeadingAnalysis Analysis, out int Cost)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `VoiceMotion`

**[V2]** Describes the absolute movement of one voice.

**Declaration**

```csharp
public sealed record VoiceMotion
```

#### Constructors

- `public VoiceMotion(Note From, Note To)`
  **[V2]** Describes the absolute movement of one voice.
  - `From`: The source note.
  - `To`: The destination note.

#### Properties

- `public Note From { get; init; }`
  **[V2]** The source note.

- `public Note To { get; init; }`
  **[V2]** The destination note.

- `public long Semitones { get; }`
  **[V2]** Gets the signed chromatic displacement.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(VoiceMotion? left, VoiceMotion? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(VoiceMotion? left, VoiceMotion? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(VoiceMotion? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Note From, out Note To)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

### `VoiceRange`

**[V2]** Specifies the inclusive absolute range for one voice.

**Declaration**

```csharp
public sealed record VoiceRange
```

#### Constructors

- `public VoiceRange(Note Lowest, Note Highest)`
  **[V2]** Specifies the inclusive absolute range for one voice.
  - `Lowest`: The lowest permitted note.
  - `Highest`: The highest permitted note.

#### Properties

- `public Note Lowest { get; init; }`
  **[V2]** The lowest permitted note.

- `public Note Highest { get; init; }`
  **[V2]** The highest permitted note.

#### Methods

- `public override string ToString()`
  **[V2]** Returns the string representation of this value.

- `public static bool operator !=(VoiceRange? left, VoiceRange? right)`
  **[V2]** Determines whether two values are different.

- `public static bool operator ==(VoiceRange? left, VoiceRange? right)`
  **[V2]** Determines whether two values are equal.

- `public override int GetHashCode()`
  **[V2]** Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  **[V2]** Determines whether this value equals another value.

- `public bool Equals(VoiceRange? other)`
  **[V2]** Determines whether this value equals another value.

- `public void Deconstruct(out Note Lowest, out Note Highest)`
  **[V2]** Assigns the positional record properties to the corresponding output parameters.

## `Enaxos.MusicTheory.Tuning`

### `EqualTemperament12`

Implements twelve-tone equal temperament relative to a configurable reference pitch.

**Declaration**

```csharp
public sealed class EqualTemperament12
```

#### Constructors

- `public EqualTemperament12(Note? referenceNote = null, double referenceFrequency = 440)`
  Creates a twelve-tone equal-temperament tuning.
  - `referenceNote`: The reference note, or null for A4.
  - `referenceFrequency`: The positive reference frequency in hertz, defaulting to 440.

#### Properties

- `public double ReferenceFrequency { get; }`
  Gets the frequency assigned to `ReferenceNote`.

- `public Note ReferenceNote { get; }`
  Gets the note from which all frequency ratios are measured.

#### Methods

- `public double GetFrequency(Note note)`
  Gets a note's frequency using a ratio of 2^(semitone distance / 12).

- `public FrequencyMatch GetNearestNote(double frequency, EnharmonicPreference preference = PreferSharps)`
  Gets the nearest note to a positive measured frequency, its tuned frequency, and the deviation in cents.

### `FrequencyMatch`

Represents the nearest equal-temperament note for a measured frequency.

**Declaration**

```csharp
public sealed record FrequencyMatch(Note Note, double Frequency, double CentsDeviation)
```

#### Properties

- `public Note Note { get; init; }`
  Gets the nearest note in the selected spelling preference.

- `public double Frequency { get; init; }`
  Gets the exact frequency assigned to `Note` by the tuning system.

- `public double CentsDeviation { get; init; }`
  Gets the measured deviation from `Frequency`, in cents.

#### Constructors

- `public FrequencyMatch(Note Note, double Frequency, double CentsDeviation)`
  Represents the nearest equal-temperament note for a measured frequency.
  - `Note`: The nearest note in the selected spelling preference.
  - `Frequency`: The exact frequency assigned to `Note` by the tuning system.
  - `CentsDeviation`: The deviation of the measured frequency from `Frequency`, in cents.

#### Methods

- `public override string ToString()`
  Returns the string representation of this value.

- `public static bool operator !=(FrequencyMatch? left, FrequencyMatch? right)`
  Determines whether two values are different.

- `public static bool operator ==(FrequencyMatch? left, FrequencyMatch? right)`
  Determines whether two values are equal.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(FrequencyMatch? other)`
  Determines whether this value equals another value.

- `public void Deconstruct(out Note Note, out double Frequency, out double CentsDeviation)`
  Assigns the positional record properties to the corresponding output parameters.

### `InstrumentFrequencyRange`

Describes an instrument's fundamental range and indicative upper harmonic energy.

**Declaration**

```csharp
public sealed record InstrumentFrequencyRange
```

#### Constructors

- `public InstrumentFrequencyRange(string instrumentName, double fundamentalLowFrequency, double fundamentalHighFrequency, double harmonicHighFrequency)`
  Creates a frequency-only range.

- `public InstrumentFrequencyRange(string instrumentName, Note fundamentalLowNote, Note fundamentalHighNote, double harmonicHighFrequency, ITuningSystem? tuningSystem = null)`
  Creates a range whose fundamentals are defined by notes in the supplied tuning.

#### Properties

- `public string InstrumentName { get; }`
- `public Note? FundamentalLowNote { get; }`
- `public Note? FundamentalHighNote { get; }`
- `public double FundamentalLowFrequency { get; }`
- `public double FundamentalHighFrequency { get; }`
- `public double HarmonicHighFrequency { get; }`

#### Methods

- `public override string ToString()`
  Returns the string representation of this value.

- `public static bool operator !=(InstrumentFrequencyRange? left, InstrumentFrequencyRange? right)`
  Determines whether two values are different.

- `public static bool operator ==(InstrumentFrequencyRange? left, InstrumentFrequencyRange? right)`
  Determines whether two values are equal.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(InstrumentFrequencyRange? other)`
  Determines whether this value equals another value.

### `InstrumentFrequencyRangeGroup`

Groups instrument ranges by musical family.

**Declaration**

```csharp
public sealed record InstrumentFrequencyRangeGroup(string GroupName, IReadOnlyList<InstrumentFrequencyRange> Ranges)
```

#### Constructors

- `public InstrumentFrequencyRangeGroup(string GroupName, IReadOnlyList<InstrumentFrequencyRange> Ranges)`
  Groups instrument ranges by musical family.
  - `GroupName`: The family display name.
  - `Ranges`: The ranges in this family.

#### Properties

- `public string GroupName { get; init; }`
  The family display name.

- `public IReadOnlyList<InstrumentFrequencyRange> Ranges { get; init; }`
  The ranges in this family.

#### Methods

- `public override string ToString()`
  Returns the string representation of this value.

- `public static bool operator !=(InstrumentFrequencyRangeGroup? left, InstrumentFrequencyRangeGroup? right)`
  Determines whether two values are different.

- `public static bool operator ==(InstrumentFrequencyRangeGroup? left, InstrumentFrequencyRangeGroup? right)`
  Determines whether two values are equal.

- `public override int GetHashCode()`
  Returns a hash code for this value.

- `public override bool Equals(object? obj)`
  Determines whether this value equals another value.

- `public bool Equals(InstrumentFrequencyRangeGroup? other)`
  Determines whether this value equals another value.

- `public void Deconstruct(out string GroupName, out IReadOnlyList<InstrumentFrequencyRange> Ranges)`
  Assigns the positional record properties to the corresponding output parameters.

### `InstrumentFrequencyRanges`

Provides documented, display-oriented frequency ranges for common instruments.

**Declaration**

```csharp
public static class InstrumentFrequencyRanges
```

#### Properties

- `public static IReadOnlyList<InstrumentFrequencyRangeGroup> DefaultGroups { get; }`
  Gets the default range groups for a broad 20 Hz to 20 kHz spectrum view.

### `ITuningSystem`

Defines a strategy that maps absolute musical notes to frequencies in hertz.

**Declaration**

```csharp
public interface ITuningSystem
```

#### Methods

- `double GetFrequency(Note note)`
  Gets the frequency assigned to a note.
  - `note`: The absolute spelled note to evaluate.
  - Returns: A positive frequency in hertz.

---

Generated from the version 2.0.1 assembly and its compiler-validated XML documentation.
