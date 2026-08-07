namespace Enaxos.MusicTheory.Presentation;

/// <summary>Stores thread-safe process-wide defaults used when a formatter call has no override.</summary>
/// <remarks>
/// The default terminology is American so that software targeting an international audience
/// produces <c>C</c>-style note names and English chord qualities out of the box. Callers can
/// either pass a per-call <see cref="MusicFormatOptions.TerminologyOverride"/> or change this
/// process-wide default to <see cref="MusicTerminology.French"/>.
/// </remarks>
public static class MusicDisplayDefaults
{
    // The enum is stored as an integer because Volatile has direct atomic overloads for int.
    private static int _terminology = (int)MusicTerminology.American;

    /// <summary>Gets or atomically sets the process-wide default terminology.</summary>
    public static MusicTerminology Terminology
    {
        get => (MusicTerminology)Volatile.Read(ref _terminology);
        set
        {
            if (!Enum.IsDefined(value)) throw new ArgumentOutOfRangeException(nameof(value));
            Volatile.Write(ref _terminology, (int)value);
        }
    }
}
