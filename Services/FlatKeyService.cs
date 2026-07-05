using FlatKeyNamesTrainer.Models;

namespace FlatKeyNamesTrainer.Services;

/// <summary>
/// Provides the 7 flat keys (C♭ through B♭, in pitch order) and generates
/// ascending/descending sequences of flat-key note names spanning one or more octaves.
/// Taken in pitch order starting from C♭, these 7 flats are exactly the notes of the
/// C♭ major scale (C♭, D♭, E♭, F♭, G♭, A♭, B♭) - a scale that uses every one of the
/// 7 natural letter names lowered by a flat, which is a handy way to see all of them
/// laid out in musical order rather than just alphabetically.
/// </summary>
public class FlatKeyService
{
    // Flat notes in pitch order starting at C♭, with base natural letters and
    // semitone offsets from C (natural offset - 1). C♭ dips to -1, which lands
    // exactly on the previous octave's B, matching real notation.
    private static readonly string[] Letters = { "C♭", "D♭", "E♭", "F♭", "G♭", "A♭", "B♭" };
    private static readonly string[] BaseLetters = { "C", "D", "E", "F", "G", "A", "B" };
    private static readonly int[] SemitoneOffsets = { -1, 1, 3, 4, 6, 8, 10 };

    /// <summary>The 7 flat keys, in pitch order starting at C♭.</summary>
    public IReadOnlyList<FlatNoteInfo> Notes { get; } = BuildNotes();

    private static List<FlatNoteInfo> BuildNotes()
    {
        var list = new List<FlatNoteInfo>();
        for (int i = 0; i < Letters.Length; i++)
        {
            list.Add(new FlatNoteInfo
            {
                Letter = Letters[i],
                BaseLetter = BaseLetters[i],
                SemitoneFromC = SemitoneOffsets[i],
                LetterIndex = i
            });
        }
        return list;
    }

    /// <summary>
    /// Builds an ascending run of flat keys (octaveSpan octaves, tonic to tonic),
    /// starting at the given flat letter/octave.
    /// </summary>
    public List<NoteStep> BuildAscending(FlatNoteInfo startNote, int octave, int octaveSpan)
    {
        int totalSteps = 7 * octaveSpan + 1;
        var steps = new List<NoteStep>();
        for (int i = 0; i < totalSteps; i++)
        {
            int position = startNote.LetterIndex + i;
            int idx = position % 7;
            int octavesAdvanced = position / 7;
            int stepOctave = octave + octavesAdvanced;
            var note = Notes[idx];
            steps.Add(new NoteStep
            {
                MidiNote = 12 * (stepOctave + 1) + SemitoneOffsets[idx],
                Letter = Letters[idx],
                Octave = stepOctave,
                IsTonic = idx == startNote.LetterIndex,
                IsWhiteKeyEnharmonic = note.IsWhiteKeyEnharmonic,
                WhiteKeyEnharmonicName = note.WhiteKeyEnharmonicName
            });
        }
        return steps;
    }

    /// <summary>
    /// Builds a descending run of flat keys (octaveSpan octaves, tonic down to tonic),
    /// starting at the given flat letter/octave.
    /// </summary>
    public List<NoteStep> BuildDescending(FlatNoteInfo startNote, int octave, int octaveSpan)
    {
        int totalSteps = 7 * octaveSpan + 1;
        var steps = new List<NoteStep>();
        for (int i = 0; i < totalSteps; i++)
        {
            int position = startNote.LetterIndex - i;
            int idx = ((position % 7) + 7) % 7;
            int octavesDescended = FloorDiv(position, 7);
            int stepOctave = octave + octavesDescended;
            var note = Notes[idx];
            steps.Add(new NoteStep
            {
                MidiNote = 12 * (stepOctave + 1) + SemitoneOffsets[idx],
                Letter = Letters[idx],
                Octave = stepOctave,
                IsTonic = idx == startNote.LetterIndex,
                IsWhiteKeyEnharmonic = note.IsWhiteKeyEnharmonic,
                WhiteKeyEnharmonicName = note.WhiteKeyEnharmonicName
            });
        }
        return steps;
    }

    /// <summary>Builds the full teaching sequence: ascending then descending.</summary>
    public List<NoteStep> BuildAscendingThenDescending(FlatNoteInfo startNote, int octave, int octaveSpan)
    {
        var asc = BuildAscending(startNote, octave, octaveSpan);
        var desc = BuildDescending(startNote, octave + octaveSpan, octaveSpan);
        var combined = new List<NoteStep>(asc);
        combined.AddRange(desc.Skip(1));
        return combined;
    }

    private static int FloorDiv(int a, int b)
    {
        int q = a / b;
        if ((a % b != 0) && ((a < 0) != (b < 0))) q--;
        return q;
    }
}
