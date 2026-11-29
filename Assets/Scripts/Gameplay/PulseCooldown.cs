/// <summary>
/// Pulse (Space) cooldown measured in beats. Pure logic, no engine dependency.
/// </summary>
public sealed class PulseCooldown
{
    double _lockedUntil = double.NegativeInfinity;
    // The arc fills from _fillFromProgress at _fillFromBeat to 1 at _lockedUntil (0 at the shot for a plain lock;
    // where it stood at the Miss for an overheat, so the arc never jumps back, it only slows down).
    double _fillFromBeat = double.NegativeInfinity;
    double _fillFromProgress;
    bool _buffered;
    bool _overheated;

    public void Reset()
    {
        _lockedUntil = double.NegativeInfinity;
        _fillFromBeat = double.NegativeInfinity;
        _fillFromProgress = 0.0;
        _buffered = false;
        _overheated = false;
    }

    /// The pulse fired at firedBeat ended as a Miss at beat: the lock runs to firedBeat + OverheatCooldownBeats.
    /// The arc carries on from where it is now and fills the rest more slowly (from a share of the whole overheat
    /// if the old lock had already ended). Does nothing if the lock already ends later (a newer shot) or in fever.
    public void Overheat(double firedBeat, double beat, bool fever)
    {
        if (fever) return;
        double end = firedBeat + GameplayTuning.OverheatCooldownBeats;
        if (_lockedUntil >= end) return;
        double now = Progress(beat, false);
        if (now >= 1.0)
            now = Clamp01((beat - firedBeat) / GameplayTuning.OverheatCooldownBeats);
        _fillFromBeat = beat;
        _fillFromProgress = now;
        _lockedUntil = end;
        _overheated = true;
        _buffered = false;   // a press buffered in the old window is not within the buffer of the extended end
    }

    /// The current lock was lengthened by an overheat and has not ended yet (never in fever).
    public bool IsOverheated(double beat, bool fever) => _overheated && !fever && beat < _lockedUntil;

    /// Space was pressed. True: fire now. False: ignored or buffered.
    public bool Press(double beat, bool fever)
    {
        if (beat < 0) return false;
        if (fever) return true;
        if (beat >= _lockedUntil)
        {
            Lock(beat);
            return true;
        }
        if (_lockedUntil - beat <= GameplayTuning.CooldownBufferBeats) _buffered = true;
        return false;
    }

    /// Call every frame. True: a buffered press fires now (once).
    public bool Tick(double beat, bool fever)
    {
        if (!_buffered) return false;
        if (fever)
        {
            _buffered = false;
            return true;
        }
        if (beat < _lockedUntil) return false;
        Lock(beat);
        return true;
    }

    /// 0..1, 1 means ready. Always 1 during fever or before the first shot.
    public float Progress(double beat, bool fever)
    {
        if (fever) return 1f;
        double remaining = _lockedUntil - beat;
        if (remaining <= 0) return 1f;
        double span = _lockedUntil - _fillFromBeat;
        double progress = _fillFromProgress + (1.0 - _fillFromProgress) * (beat - _fillFromBeat) / span;
        return (float)Clamp01(progress);
    }

    static double Clamp01(double value) => value < 0.0 ? 0.0 : value > 1.0 ? 1.0 : value;

    void Lock(double beat)
    {
        _lockedUntil = beat + GameplayTuning.CooldownBeats;
        _fillFromBeat = beat;
        _fillFromProgress = 0.0;
        _buffered = false;
        _overheated = false;
    }
}
