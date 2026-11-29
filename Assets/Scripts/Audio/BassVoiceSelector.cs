using System;

/// <summary>
/// Picks the sound of the synthpop bass (FMOD/Tools/pattern_bed.py BASS_VOICES, PatternTable.BassVoiceCount), one phrase
/// ahead. A voice holds for 3-5 phrases, and a new one is picked whenever synthpop comes back after another style, so
/// each stretch of the round has its own low end. Never the same voice twice in a row. Voice 0 is the original bass
/// (fever always plays it, ArrangementTimeline).
/// </summary>
public sealed class BassVoiceSelector
{
    const int MinHold = 3, MaxHold = 5;
    const int StyleSynthpop = 0;

    readonly Random _random;
    int _held;
    int _holdFor;
    int _lastStyle = StyleSynthpop;

    public int Current { get; private set; }
    public int Next { get; private set; }

    public BassVoiceSelector(int seed)
    {
        // Own stream so bass voices do not change the other choices for a given seed.
        _random = seed == 0 ? new Random() : new Random(unchecked(seed * 6007 + 17));
        Current = Next = 0;   // the round opens on the original bass
        _holdFor = _random.Next(MinHold, MaxHold + 1);
    }

    /// <summary>Called when a phrase starts, after the next phrase's style is chosen.</summary>
    public int Advance(int nextStyle)
    {
        Current = Next;
        _held++;
        bool back = nextStyle == StyleSynthpop && _lastStyle != StyleSynthpop;
        _lastStyle = nextStyle;
        if (!back && _held < _holdFor)
            return Next;
        int count = Math.Max(1, PatternTable.BassVoiceCount);
        int voice = _random.Next(count);
        if (count > 1 && voice == Current)
            voice = (voice + 1 + _random.Next(count - 1)) % count;
        Next = voice;
        _held = 0;
        _holdFor = _random.Next(MinHold, MaxHold + 1);
        return Next;
    }
}
