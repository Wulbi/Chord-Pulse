using System.Collections.Generic;
using NUnit.Framework;

/// <summary>The miss "ti-rik" (MissVoicer, FMOD/Tools/kill_oneshots.py MISS_*).</summary>
public class MissVoicerTests
{
    static List<MissNote> Voice(int style, int color, int chord, int lostCombo)
    {
        var list = new List<MissNote>();
        MissVoicer.Voice(style, color, chord, lostCombo, list);
        return list;
    }

    [Test]
    public void Figure_IsAChordToneThenASemitoneAbove_OnTheColoursKillInstrument()
    {
        for (int style = 0; style < KillChordTable.Styles; style++)
            for (int color = 0; color < KillChordTable.Colors; color++)
                for (int chord = 0; chord < KillChordTable.Chords; chord++)
                {
                    var n = Voice(style, color, chord, 2);
                    Assert.AreEqual(2, n.Count);
                    int tone = KillChordTable.Voicing[chord, KillChordTable.MissVoice] + KillChordTable.Octave[style, color];
                    Assert.AreEqual(tone, n[0].Midi, "first note: a chord tone of the bar");
                    Assert.AreEqual(tone + 1, n[1].Midi, "second note: a semitone above (the clash)");
                    Assert.AreEqual(KillChordTable.ColorInstrument[style, color], n[0].Instrument);
                    Assert.AreEqual(0.0, n[0].DelaySeconds);
                    Assert.AreEqual(KillChordTable.MissGapSeconds, n[1].DelaySeconds, 1e-9);
                }
    }

    [Test]
    public void BigLostCombo_ThreeFallingNotes_Louder()
    {
        var small = Voice(0, 0, 0, KillChordTable.MissBigCombo - 1);
        var big = Voice(0, 0, 0, KillChordTable.MissBigCombo);
        Assert.AreEqual(3, big.Count);
        Assert.Greater(big[0].Midi, big[1].Midi);
        Assert.Greater(big[1].Midi, big[2].Midi);
        Assert.Greater(big[0].GainDb, small[0].GainDb);
        Assert.Less(Voice(0, 0, 0, 0)[0].GainDb, small[0].GainDb, "a miss at combo 0 is the softest");
    }

    [Test]
    public void Miss_IsLouderThanAKillNote()
    {
        var kill = new List<KillNote>();
        for (int style = 0; style < KillChordTable.Styles; style++)
        {
            kill.Clear();
            KillChordVoicer.Voice(style, 0, 0, 1, 0, 0f, kill);
            foreach (int lost in new[] { 0, 1, KillChordTable.MissBigCombo })
                Assert.Greater(Voice(style, 0, 0, lost)[0].GainDb, kill[0].GainDb, "style {0}, lost combo {1}", style, lost);
        }
    }

    [Test]
    public void Whiff_UsesTheWhiffColour_InAnotherOctaveThanABlockedMiss()
    {
        for (int style = 0; style < KillChordTable.Styles; style++)
        {
            var whiff = Voice(style, -1, 0, 1);
            var blocked = Voice(style, KillChordTable.MissWhiffColor, 0, 1);
            Assert.AreEqual(blocked[0].Instrument, whiff[0].Instrument);
            Assert.AreNotEqual(blocked[0].Midi, whiff[0].Midi, "style {0}: a whiff sounds unlike a blocked miss", style);
            Assert.AreEqual(0, (whiff[0].Midi - blocked[0].Midi) % 12, "same pitch class, another octave");
        }
        Assert.AreEqual(Voice(0, -1, 0, 1)[0].Midi, Voice(0, 7, 0, 1)[0].Midi, "an unknown colour counts as a whiff");
    }

    [Test]
    public void EveryMissNote_IsInTheInstrumentLibrary_OnTheSfxBus()
    {
        for (int style = 0; style < KillChordTable.Styles; style++)
            for (int color = -1; color < KillChordTable.Colors; color++)
                for (int chord = 0; chord < KillChordTable.Chords; chord++)
                    foreach (int lost in new[] { 0, KillChordTable.MissBigCombo })
                        foreach (var n in Voice(style, color, chord, lost))
                            Assert.IsTrue(InstrumentTable.Has(n.Instrument, OutputBus.Sfx, n.Midi),
                                "style {0} colour {1} chord {2}: {3} {4} is not on the SFX bus", style, color, chord, n.Instrument, n.Midi);
    }
}
