using Enaxos.MusicTheory.Primitives;

namespace Enaxos.MusicTheory.Harmony;

/// <summary>Represents a lead-sheet chord symbol as a spelled root and a stable definition identifier.</summary>
public readonly record struct ChordSymbol
{
    /// <summary>Creates a chord symbol from normalized components.</summary>
    public ChordSymbol(SpelledPitch root, string definitionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(definitionId);
        Root = root;
        DefinitionId = definitionId;
    }

    /// <summary>Gets the written chord root.</summary>
    public SpelledPitch Root { get; }

    /// <summary>Gets the stable chord-definition identifier encoded by the suffix.</summary>
    public string DefinitionId { get; }

    /// <summary>Parses one of the supported lead-sheet chord symbols.</summary>
    public static ChordSymbol Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!TryParse(text.AsSpan(), out var result))
        {
            throw new FormatException("The value is not a supported chord symbol.");
        }

        return result;
    }

    /// <summary>Attempts to parse a complete supported lead-sheet chord symbol.</summary>
    public static bool TryParse(ReadOnlySpan<char> text, out ChordSymbol result)
    {
        result = default;
        // Try the longest plausible root first so a multi-character accidental is not
        // incorrectly consumed as part of the chord-quality suffix.
        for (var length = Math.Min(3, text.Length); length >= 1; length--)
        {
            if (!SpelledPitch.TryParse(text[..length], out var root)) continue;
            var id = ChordSuffixes.TryGetId(text[length..]);
            if (id is null) continue;
            result = new ChordSymbol(root, id);
            return true;
        }

        return false;
    }

    /// <summary>Returns the root followed by the canonical suffix for its definition.</summary>
    public override string ToString() => string.Concat(Root.ToString(), ChordSuffixes.CanonicalSuffix(DefinitionId));
}
