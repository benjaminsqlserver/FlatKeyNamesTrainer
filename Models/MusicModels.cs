namespace FlatKeyNamesTrainer.Models;

/// <summary>
/// One of the 7 flat keys (A♭ through G♭), identified by its letter name plus "♭".
/// Every natural letter (A-G) can take a flat, which lowers it by one semitone.
/// Two of these land on white keys rather than black keys, because the natural
/// half-steps in the musical alphabet (B-C and E-F) mean lowering C or F by a
/// semitone reaches the previous natural key: C♭ is enharmonically B, and
/// F♭ is enharmonically E.
/// </summary>
public class FlatNoteInfo
{
    /// <summary>Letter name including the flat sign, e.g. "C♭".</summary>
    public string Letter { get; init; } = string.Empty;

    /// <summary>The natural letter this flat is built from, e.g. "C" for "C♭".</summary>
    public string BaseLetter { get; init; } = string.Empty;

    /// <summary>
    /// Semitone offset from C within an octave, using the *unlowered* letter's position
    /// minus one. For C♭ this is -1 (dropping into the previous octave's B), which is exactly
    /// what happens in real notation: C♭5 sounds identical to B4.
    /// </summary>
    public int SemitoneFromC { get; init; }

    /// <summary>Position of this letter within the 7-note flat sequence, C♭=0 .. B♭=6.</summary>
    public int LetterIndex { get; init; }

    /// <summary>Pitch class (0-11) that this flat actually sounds as.</summary>
    public int PitchClass => ((SemitoneFromC % 12) + 12) % 12;

    /// <summary>True for the two flats that land on a white key (C♭ and F♭).</summary>
    public bool IsWhiteKeyEnharmonic => PitchClass == 11 || PitchClass == 4;

    /// <summary>The plain natural-note name this flat is enharmonically equivalent to
    /// when it lands on a white key (e.g. "B" for C♭, "E" for F♭); otherwise null.</summary>
    public string? WhiteKeyEnharmonicName => PitchClass switch
    {
        11 => "B",
        4 => "E",
        _ => null
    };

    /// <summary>MIDI note number for this letter in the given octave (octave 4 => middle C = 60).
    /// Because SemitoneFromC can be -1 (for C♭), this naturally rolls back into the previous
    /// octave, exactly matching how C♭ is written and heard in real music.</summary>
    public int MidiNoteForOctave(int octave) => 12 * (octave + 1) + SemitoneFromC;
}

/// <summary>Direction of flat-key playback/teaching.</summary>
public enum PlaybackDirection
{
    Ascending,
    Descending,
    AscendingThenDescending
}

/// <summary>
/// A single step (flat key) in a sequence being taught: its MIDI note number,
/// letter name, and octave.
/// </summary>
public class NoteStep
{
    public int MidiNote { get; init; }
    public string Letter { get; init; } = string.Empty;
    public int Octave { get; init; }
    public bool IsTonic { get; init; }
    public bool IsWhiteKeyEnharmonic { get; init; }
    public string? WhiteKeyEnharmonicName { get; init; }

    /// <summary>Display label combining letter and octave, e.g. "C♭4".</summary>
    public string DisplayLabel => $"{Letter}{Octave}";
}

/// <summary>Represents a connected Web MIDI output device, mirrored from JS.</summary>
public class MidiDeviceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
}

/// <summary>Outcome of the most recent flashcard-quiz guess.</summary>
public enum QuizFeedback
{
    None,
    Correct,
    Incorrect
}

/// <summary>Which direction the flashcard quiz tests: recognizing a highlighted key,
/// or locating the key that matches a given letter name.</summary>
public enum QuizMode
{
    /// <summary>A key is highlighted (unlabeled); the learner names it.</summary>
    NameTheKey,

    /// <summary>A letter name is shown; the learner finds and clicks the matching key.</summary>
    FindTheKey
}
