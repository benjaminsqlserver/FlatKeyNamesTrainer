# Flat Key Note Names Trainer

A Blazor WebAssembly app (using Radzen Blazor components) that teaches:

1. **What a flat (♭) is** — lowering a note by one semitone — including the two special
   cases where a flat lands on a white key instead of a black one: **C♭ = B** and **F♭ = E**.
2. **The names of all 7 flat keys**: A♭, B♭, C♭, D♭, E♭, F♭, G♭.

## Tabs

- **Learn** — a plain-language explanation of flats, an interactive explorer where you
  tap each of the 7 flat letters to hear it and see exactly where it sits on the keyboard
  (black or white key), and a reference table of all 7 flats with their enharmonic
  equivalents.
- **Guided Trainer** — pick a starting flat note, octave, span, direction, and tempo, then
  play the sequence (through a MIDI output or the built-in synth) while it's highlighted on
  an on-screen keyboard. Optional practice mode listens to a real MIDI keyboard.
- **Flashcard Quiz** — "Name the key" (a key lights up, you pick the flat letter) or
  "Find the key" (a flat letter is shown, you click the matching key), with a running score
  and streak.

## Tech stack

Same as the companion Sharp Key Note Names Trainer app:

- .NET 10 / Blazor WebAssembly (standalone PWA, installable and offline-capable)
- Radzen.Blazor 11.1.0 component library (Material theme)
- Web MIDI API bridge (`wwwroot/js/midiInterop.js`) for real MIDI hardware, with a
  built-in WebAudio synth fallback when no MIDI output is selected

## Music theory notes

The 7 flat keys, taken in pitch order starting at C♭, are exactly the notes of the
C♭ major scale (C♭, D♭, E♭, F♭, G♭, A♭, B♭) — every natural letter name, each lowered
a semitone. Because B–C and E–F are already only a semitone apart on the keyboard,
flattening C or F doesn't reach a black key: **C♭ sounds identical to B**, and
**F♭ sounds identical to E**. Everywhere in this app, `FlatNoteInfo.SemitoneFromC`
models this precisely — C♭'s offset is `-1`, so it naturally rolls back into the
previous octave (C♭5 is the same pitch as B4), the same way the sharp app's B♯ rolls
forward into the next octave.

## Running

```
dotnet run
```

Then open the printed `https://localhost:...` URL in Chrome or Edge for full Web MIDI
support (playback still works in any modern browser via the built-in synth; only
practice mode and real MIDI output require Web MIDI).
