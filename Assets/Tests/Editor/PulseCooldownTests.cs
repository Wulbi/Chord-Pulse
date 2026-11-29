using NUnit.Framework;

public class PulseCooldownTests
{
    // NUnit shares one fixture instance between tests: build fresh state per test.
    PulseCooldown _cd;

    [SetUp]
    public void SetUp()
    {
        _cd = new PulseCooldown();
    }

    // Times are written relative to a press at beat 4 so the tests follow the tuned cooldown length.
    const double C = GameplayTuning.CooldownBeats;
    const double B = GameplayTuning.CooldownBufferBeats;
    const double End = 4.0 + C;

    [Test] public void FirstPress_Fires() { Assert.IsTrue(_cd.Press(4.0, false)); }

    [Test]
    public void Press_BeforeMusicRuns_DoesNothing()
    { Assert.IsFalse(_cd.Press(-1, false)); Assert.IsTrue(_cd.Press(0.1, false)); }

    [Test]
    public void Press_DuringCooldown_IsIgnored()
    { _cd.Press(4.0, false); Assert.IsFalse(_cd.Press(4.0 + C * 0.5, false)); Assert.IsFalse(_cd.Tick(End, false)); Assert.IsTrue(_cd.Press(End, false)); }

    [Test]
    public void Press_InsideTheBuffer_IsBufferedAndFiresOnce()
    {
        _cd.Press(4.0, false); Assert.IsFalse(_cd.Press(End - B * 0.8, false)); Assert.IsFalse(_cd.Tick(End - B * 0.4, false));
        Assert.IsTrue(_cd.Tick(End, false)); Assert.IsFalse(_cd.Tick(End + 0.01, false)); Assert.IsFalse(_cd.Press(End + C * 0.5, false));
    }

    [Test]
    public void Fever_HasNoCooldown_AndStartsNone()
    { Assert.IsTrue(_cd.Press(4.0, true)); Assert.IsTrue(_cd.Press(4.1, true)); Assert.IsTrue(_cd.Press(4.2, false)); }

    [Test]
    public void FeverStart_ReleasesCooldown_AndBufferedPressFiresOnce()
    { _cd.Press(4.0, false); _cd.Press(End - B * 0.8, false); Assert.IsTrue(_cd.Tick(End - B * 0.6, true)); Assert.IsFalse(_cd.Tick(End - B * 0.4, true)); }

    [Test]
    public void Reset_AllowsPressAtEarlierBeat()
    { _cd.Press(40.0, false); _cd.Reset(); Assert.IsTrue(_cd.Press(0.5, false)); }

    [Test]
    public void Progress_IsClamped_WhenBeatIsBehindTheLock()
    { _cd.Press(4.0, false); Assert.AreEqual(0f, _cd.Progress(3.0, false)); }

    [Test]
    public void Progress_FillsOverTheCooldown()
    {
        Assert.AreEqual(1f, _cd.Progress(3.0, false)); _cd.Press(4.0, false);
        Assert.AreEqual(0.5f, _cd.Progress(4.0 + C * 0.5, false), 1e-4f); Assert.AreEqual(1f, _cd.Progress(End + 1.0, false)); Assert.AreEqual(1f, _cd.Progress(4.0 + C * 0.5, true));
    }

    const double O = GameplayTuning.OverheatCooldownBeats;
    const double OEnd = 4.0 + O;
    // The Miss of the shot at 4.0 is known here (a pulse crosses the arena in 0.75 beat).
    const double M = 4.0 + 0.75 * C;

    [Test] public void Overheat_ExtendsTheLockToTwoBeatsAfterTheShot()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, false);
      Assert.IsFalse(_cd.Press(End, false)); Assert.IsFalse(_cd.Press(OEnd - B - 0.01, false)); Assert.IsTrue(_cd.Press(OEnd, false)); }
    [Test] public void Overheat_BufferedPress_FiresOnceAtTheExtendedEnd()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, false);
      Assert.IsFalse(_cd.Press(OEnd - B * 0.8, false)); Assert.IsFalse(_cd.Tick(End, false)); Assert.IsFalse(_cd.Tick(OEnd - 0.01, false));
      Assert.IsTrue(_cd.Tick(OEnd, false)); Assert.IsFalse(_cd.Tick(OEnd + 0.01, false)); }
    [Test] public void Overheat_PressInsideTheOldBufferIsNotBuffered()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, false); Assert.IsFalse(_cd.Press(End - B * 0.5, false)); Assert.IsFalse(_cd.Tick(OEnd, false)); }
    // The arc looks the same as ever: it carries on from where it was at the Miss and fills the rest more slowly.
    [Test] public void Overheat_ArcCarriesOnFromTheMiss_AndFillsSlowerToTheExtendedEnd()
    { _cd.Press(4.0, false); Assert.IsFalse(_cd.IsOverheated(4.5, false));
      float atMiss = _cd.Progress(M, false); _cd.Overheat(4.0, M, false);
      Assert.AreEqual(atMiss, _cd.Progress(M, false), 1e-4f); Assert.IsTrue(_cd.IsOverheated(M, false));
      Assert.AreEqual(atMiss + (1f - atMiss) * 0.5f, _cd.Progress((M + OEnd) * 0.5, false), 1e-4f);
      Assert.Less(_cd.Progress(M + 0.1, false) - atMiss, 0.1f / (float)C);
      Assert.Less(_cd.Progress(OEnd - 0.01, false), 1f); Assert.AreEqual(1f, _cd.Progress(OEnd, false)); Assert.IsFalse(_cd.IsOverheated(OEnd, false)); }
    [Test] public void Overheat_AfterTheOldLockEnded_ArcComesBackPartlyFilled()
    { _cd.Press(4.0, false); double late = End + 0.1; _cd.Overheat(4.0, late, false);
      Assert.IsTrue(_cd.IsOverheated(late, false)); Assert.AreEqual((float)((late - 4.0) / O), _cd.Progress(late, false), 1e-4f);
      Assert.AreEqual(1f, _cd.Progress(OEnd, false)); }
    [Test] public void Overheat_AfterANewerShot_NeverShortensIt()
    { _cd.Press(4.0, false); Assert.IsTrue(_cd.Press(End + 0.5, false)); _cd.Overheat(4.0, End + 0.6, false);
      Assert.IsFalse(_cd.Press(End + 0.5 + C - 0.01, false)); Assert.IsTrue(_cd.Press(End + 0.5 + C, false)); }
    [Test] public void Overheat_DuringFever_DoesNotLock()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, true);
      Assert.IsTrue(_cd.Press(4.9, true)); Assert.IsTrue(_cd.Press(End, false)); Assert.IsFalse(_cd.IsOverheated(End, false)); }
    [Test] public void NewShotAfterOverheat_IsAPlainOneBeatLock()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, false); Assert.IsTrue(_cd.Press(OEnd, false));
      Assert.IsFalse(_cd.IsOverheated(OEnd + 0.1, false)); Assert.AreEqual(0.5f, _cd.Progress(OEnd + C * 0.5, false), 1e-4f);
      Assert.IsTrue(_cd.Press(OEnd + C, false)); }
    [Test] public void Overheat_OfAStaleShot_LeavesTheOneBeatLock()
    { _cd.Press(4.0, false); _cd.Overheat(double.NegativeInfinity, M, false);
      Assert.IsFalse(_cd.IsOverheated(4.5, false)); Assert.IsFalse(_cd.Press(End - 0.01, false)); Assert.IsTrue(_cd.Press(End, false)); }
    [Test] public void Overheat_DropsAPressBufferedInTheOldWindow()
    { _cd.Press(4.0, false); Assert.IsFalse(_cd.Press(End - B * 0.5, false)); _cd.Overheat(4.0, End - B * 0.4, false);
      Assert.IsFalse(_cd.Tick(End, false)); Assert.IsFalse(_cd.Tick(OEnd, false)); Assert.IsTrue(_cd.Press(OEnd, false)); }
    [Test] public void Overheat_WhenTheLockAlreadyEndsAtTheSameBeat_ChangesNothing()
    { _cd.Press(4.0, false); Assert.IsTrue(_cd.Press(4.0 + O - C, false)); // the new lock ends at 4.0 + O
      float before = _cd.Progress(4.0 + O - C * 0.5, false); _cd.Overheat(4.0, 4.0 + O - C * 0.9, false);
      Assert.IsFalse(_cd.IsOverheated(4.0 + O - C * 0.5, false)); Assert.AreEqual(before, _cd.Progress(4.0 + O - C * 0.5, false), 1e-6f); }
    [Test] public void Reset_ClearsOverheat()
    { _cd.Press(4.0, false); _cd.Overheat(4.0, M, false); _cd.Reset(); Assert.IsTrue(_cd.Press(4.5, false)); }
}
