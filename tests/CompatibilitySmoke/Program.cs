using System.Reflection;
using Enaxos.MusicTheory.Analysis;
using Enaxos.MusicTheory.Presentation;
using Enaxos.MusicTheory.Primitives;
using Enaxos.MusicTheory.Scales;
using Enaxos.MusicTheory.Tonality;

var assembly = typeof(SpelledPitch).Assembly;
var release = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
Require(args.Length == 1 && release?.Split('+')[0] == args[0], $"Unexpected library release {release}.");
Require(assembly.GetName().Version == new Version(1, 2, 5, 0), "The assembly identity changed.");

var tonic = SpelledPitch.Parse("C");
Require(MusicFormatter.Format(tonic) == "Do", "Default note terminology changed.");
Require(MusicFormatter.Format(tonic, new MusicFormatOptions { TerminologyOverride = MusicTerminology.American }) == "C",
    "The explicit terminology override changed.");
Require(KeyRelationships.ParallelOf(MusicalKey.Major(tonic)) == MusicalKey.Minor(tonic),
    "The parallel key changed.");

var scale = Scale.Create(tonic, StandardScales.Major);
var triads = ScaleHarmony.GetDiatonicTriads(scale);
Require(triads.Count == 7 && triads[4].Chord.Symbol.ToString() == "G", "Triad harmonization changed.");
Require(ChordRecognizer.TryRecognizeBest([Note.Parse("E4"), Note.Parse("G4"), Note.Parse("C5")], out var match)
    && match.Chord.Symbol.ToString() == "C" && match.InversionNumber == 1 && match.Score == 103,
    "Chord recognition changed.");

Console.WriteLine($"The precompiled 1.2.5 client passed with MusicTheory {release}.");

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
