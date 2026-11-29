using System.Collections.Generic;

/// <summary>One note of the miss figure: instrument, MIDI, start after the miss (s), gain (dB, relative to -27 dB).</summary>
public readonly struct MissNote
{
    public readonly Instrument Instrument;
    public readonly int Midi;
    public readonly double DelaySeconds;
    public readonly float GainDb;

    public MissNote(Instrument instrument, int midi, double delaySeconds, float gainDb)
    {
        Instrument = instrument;
        Midi = midi;
        DelaySeconds = delaySeconds;
        GainDb = gainDb;
    }
}

/// <summary>
/// The miss "ti-rik" (FMOD/Tools/kill_oneshots.py MISS_*): a quick wrong note on the kill instrument of the missed
/// enemy's colour in the bed style - a chord tone of the bar playing, then a semitone above it. A big lost combo plays
/// three notes falling by semitones, louder. A miss that hit no enemy (colour -1) uses the style's whiff colour in
/// another octave. Louder than a kill note. Pure: no FMOD, no allocation besides <paramref name="into"/>.
/// </summary>
public static class MissVoicer
{
    /// <param name="style">Bed style (fever: 0).</param>
    /// <param name="color">0 Red, 1 Blue, 2 Yellow; -1 = the pulse hit no enemy.</param>
    /// <param name="chord">Chord id of the bar playing (PatternTable.ChordNames).</param>
    /// <param name="lostCombo">Combo the miss broke.</param>
    public static void Voice(int style, int color, int chord, int lostCombo, List<MissNote> into)
    {
        style = Clamp(style, 0, KillChordTable.Styles - 1);
        chord = Clamp(chord, 0, KillChordTable.Chords - 1);
        bool whiff = color < 0 || color >= KillChordTable.Colors;
        int c = whiff ? KillChordTable.MissWhiffColor : color;
        Instrument inst = KillChordTable.ColorInstrument[style, c];
        int octave = whiff ? KillChordTable.MissWhiffOctave[style] : KillChordTable.Octave[style, c];
        int tone = KillChordTable.Voicing[chord, KillChordTable.MissVoice] + octave;

        bool big = lostCombo >= KillChordTable.MissBigCombo;
        int[] figure = big ? KillChordTable.MissBigFigure : KillChordTable.MissFigure;
        float over = big ? KillChordTable.MissBigDb : lostCombo <= 0 ? KillChordTable.MissSoftDb : KillChordTable.MissDb;
        float gain = KillChordTable.TargetDb[style] - KillChordTable.NormalizeDb + over
                     + KillChordTable.MissTrimDb[style, whiff ? KillChordTable.Colors : color];
        for (int i = 0; i < figure.Length; i++)
            into.Add(new MissNote(inst, tone + figure[i], i * KillChordTable.MissGapSeconds, gain));
    }

    static int Clamp(int v, int lo, int hi) => v < lo ? lo : v > hi ? hi : v;
}
