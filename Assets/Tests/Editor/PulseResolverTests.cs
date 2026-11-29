using System.Collections.Generic;
using NUnit.Framework;

public class PulseResolverTests
{
    // NUnit shares one fixture instance between tests: build fresh state per test.
    PulseResolver _resolver;
    List<PulseEvent> _events;

    [SetUp]
    public void SetUp()
    {
        _resolver = new PulseResolver();
        _events = new List<PulseEvent>();
    }

    static EnemyState E(int color, float distance, bool hidden = false) =>
        new EnemyState { ColorIndex = color, Distance = distance, Speed = 0.4f, HalfSize = 0.21f, IsHidden = hidden };

    static EnemyState Pair(int c1, int c2, float distance)
    {
        var e = E(c1, distance);
        e.SecondColorIndex = c2;
        e.ChordFirstColor = c1;
        e.ChordSecondColor = c2;
        return e;
    }

    static EnemyState Splitter(int color, float distance)
    {
        var e = E(color, distance);
        e.Kind = EnemyKind.Splitter;
        e.HalfSize = 0.21f * GameplayTuning.SplitterScale;
        return e;
    }

    static EnemyState Charger(int color, float distance)
    {
        var e = E(color, distance);
        e.Kind = EnemyKind.Charger;
        e.Speed = 0.8f;
        return e;
    }

    static EnemyState Dye(int color, float distance)
    {
        var e = E(color, distance);
        e.Kind = EnemyKind.Dye;
        return e;
    }

    static PulseState P(int color, bool fever = false) =>
        new PulseState { ColorIndex = color, Radius = 0.42f, IsFever = fever };

    static List<EnemyState> L(params EnemyState[] enemies) => new List<EnemyState>(enemies);

    PulseOutcome Run(PulseState pulse, List<EnemyState> enemies)
    {
        PulseOutcome outcome;
        do
        {
            outcome = _resolver.Advance(pulse, enemies, 8f, 5f, 1f / 60f, _events);
        } while (outcome == PulseOutcome.Travelling);
        return outcome;
    }

    List<int> KillPoints()
    {
        var points = new List<int>();
        foreach (var e in _events)
            if (e.Type == PulseEventType.Kill)
                points.Add(e.Points);
        return points;
    }

    [Test] public void SameColor_PiercesAll_PointsCountUp()
    { var e = L(E(0,1f), E(0,2f), E(0,3f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e));
      Assert.AreEqual(0, e.Count); CollectionAssert.AreEqual(new[]{1,2,3}, KillPoints()); Assert.AreEqual(3, p.Kills); }
    [Test] public void WrongColor_Blocks_AndEnemiesBehindSurvive()
    { var e = L(E(0,1f), E(1,2f), E(0,3f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.AreEqual(2, e.Count); Assert.IsTrue(p.HitWrongColor); Assert.AreEqual(1, p.Kills); }
    [Test] public void Hidden_IsRevealedNotKilled_BlocksWithoutWrongColor()
    { var gray = E(1,1f,true); var e = L(gray, E(0,2f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.IsFalse(gray.IsHidden); Assert.AreEqual(2, e.Count); Assert.IsFalse(p.HitWrongColor);
      Assert.AreEqual(PulseEventType.Reveal, _events[0].Type); Assert.AreEqual(0, _events[0].Points); }
    [Test] public void Fever_KillsEveryColorAndHidden()
    { var e = L(E(0,1f), E(1,2f,true), E(2,3f)); var p = P(0, fever: true);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(0, e.Count); Assert.AreEqual(3, p.Kills); }
    [Test] public void SimultaneousContact_MatchingEnemyBesideWrongColorStillDies()
    { var e = L(E(1,2f), E(0,2.005f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(1, e.Count); Assert.AreEqual(1, e[0].ColorIndex); }
    [Test] public void EnemyAlreadyBehindTheWave_IsIgnored()
    { var e = L(E(0,1f)); var p = P(0); p.Radius = 2f;
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(1, e.Count); }
    [Test] public void LargerEnemy_IsHitEarlier()
    { var big = E(1,3.4f); big.HalfSize = 0.5f; var p = P(0);
      _resolver.Advance(p, L(big), 8f, 5f, 0.3f, _events);   // 반경 0.42 + 2.4 = 2.82 >= 3.4 - 0.5 - 패딩
      Assert.IsTrue(p.HitWrongColor);
      var control = P(0);
      var outcome = _resolver.Advance(control, L(E(1,3.4f)), 8f, 5f, 0.3f, new List<PulseEvent>());
      Assert.IsFalse(control.HitWrongColor); Assert.AreEqual(PulseOutcome.Travelling, outcome); }
    [Test] public void Travelling_AdvancesTheRadius()
    { var p = P(0); _resolver.Advance(p, L(), 8f, 5f, 0.1f, _events);
      Assert.AreEqual(0.42f + 0.8f, p.Radius, 1e-4f); }
    [Test] public void HugeFrame_StillResolvesInOrder()
    { var e = L(E(0,3f), E(1,2f), E(0,1f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, _resolver.Advance(p, e, 8f, 5f, 10f, _events));
      Assert.AreEqual(2, e.Count); Assert.AreEqual(1, p.Kills); }
    [Test] public void Pair_HitByFirstColor_StripsAndBlocks()
    { var pair = Pair(0, 1, 1f); var e = L(pair); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.AreEqual(1, e.Count); Assert.AreEqual(1, pair.ColorIndex); Assert.AreEqual(-1, pair.SecondColorIndex);
      Assert.AreEqual(0, pair.StrippedColorIndex); Assert.IsFalse(p.HitWrongColor); Assert.AreEqual(0, p.Kills);
      Assert.AreEqual(PulseEventType.Strip, _events[0].Type); Assert.AreEqual(0, _events[0].Points); }
    [Test] public void Pair_HitBySecondColor_StripsAndKeepsTheFirst()
    { var pair = Pair(0, 1, 1f); var p = P(1);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, L(pair)));
      Assert.AreEqual(0, pair.ColorIndex); Assert.AreEqual(1, pair.StrippedColorIndex); Assert.IsFalse(pair.IsChordPair); }
    [Test] public void Pair_HitByThirdColor_IsWrongColor()
    { var pair = Pair(0, 1, 1f); var p = P(2);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, L(pair))); Assert.IsTrue(p.HitWrongColor); Assert.IsTrue(pair.IsChordPair); }
    [Test] public void Pair_TwoPulsesInEitherOrder_Kill()
    { var pair = Pair(0, 1, 1f); var e = L(pair);
      Run(P(1), e); _events.Clear(); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e));
      Assert.AreEqual(0, e.Count); Assert.AreEqual(1, p.Kills); Assert.AreEqual(1, pair.StrippedColorIndex); }
    [Test] public void Pair_FirstColourThenSecond_Kills()
    { var pair = Pair(0, 1, 1f); var e = L(pair);
      Run(P(0), e); _events.Clear(); var p = P(1);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e));
      Assert.AreEqual(0, e.Count); Assert.AreEqual(1, p.Kills); Assert.AreEqual(0, pair.StrippedColorIndex); }
    [Test] public void StrippedPair_HitByItsPoppedColor_IsWrongColor()
    { var pair = Pair(0, 1, 1f); var e = L(pair);
      Run(P(0), e); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.IsTrue(p.HitWrongColor); Assert.AreEqual(1, e.Count); }
    [Test] public void Pair_BlocksThePulse_EnemyBehindSurvives()
    { var e = L(Pair(0, 1, 1f), E(0, 2f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(2, e.Count); Assert.AreEqual(0, p.Kills); }
    [Test] public void Pair_AndMatchingEnemyInTheSameBand_StripAndKill()
    { var e = L(Pair(0, 1, 2f), E(0, 2.005f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(1, e.Count); Assert.AreEqual(1, p.Kills); }
    [Test] public void Fever_KillsAnIntactPairOutright()
    { var pair = Pair(0, 1, 1f); var e = L(pair); var p = P(0, fever: true);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e));
      Assert.AreEqual(0, e.Count); Assert.AreEqual(1, p.Kills); Assert.IsTrue(pair.IsChordPair); }
    [Test] public void Splitter_Killed_LeavesTwoImmuneChildren()
    { var parent = Splitter(0, 1f); var e = L(parent); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e));
      Assert.AreEqual(2, e.Count); Assert.AreEqual(1, p.Kills);
      foreach (var c in e) { Assert.AreEqual(EnemyKind.Basic, c.Kind); Assert.AreEqual(0, c.ColorIndex);
        Assert.AreEqual(parent.Distance, c.Distance, 1e-4f); Assert.AreEqual(GameplayTuning.BaseEnemySpeed, c.Speed);
        Assert.AreEqual(0.21f * GameplayTuning.SplitChildScale, c.HalfSize, 1e-4f); Assert.AreSame(p, c.ImmuneTo); }
      Assert.AreEqual(PulseEventType.Split, _events[0].Type); Assert.AreSame(parent, _events[0].Parent);
      Assert.AreEqual(PulseEventType.Split, _events[1].Type); Assert.AreNotSame(_events[0].Enemy, _events[1].Enemy);
      Assert.AreEqual(PulseEventType.Kill, _events[2].Type); Assert.AreSame(parent, _events[2].Enemy); Assert.AreEqual(1, _events[2].Points); }
    [Test] public void SplitChildren_DieToTheNextPulse()
    { var e = L(Splitter(0, 1f)); Run(P(0), e); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(0, e.Count); Assert.AreEqual(2, p.Kills); }
    [Test] public void Splitter_InsideARun_PulseKeepsPiercing()
    { var e = L(E(0, 1f), Splitter(0, 2f), E(0, 3f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(3, p.Kills); Assert.AreEqual(2, e.Count); }
    [Test] public void Splitter_WrongColor_BlocksWithoutSplitting()
    { var e = L(Splitter(1, 1f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(1, e.Count); Assert.IsTrue(p.HitWrongColor); }
    [Test] public void Fever_SplitsToo_AndChildrenSurviveThatPulse()
    { var e = L(Splitter(1, 1f)); var p = P(0, fever: true);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(2, e.Count); Assert.AreEqual(1, p.Kills); }
    [Test] public void Charger_WrongColor_SpeedsUpAndBlocks()
    { var c = Charger(1, 1f); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, L(c))); Assert.IsTrue(p.HitWrongColor);
      Assert.AreEqual(0.8f * GameplayTuning.ChargerBoostMultiplier, c.Speed, 1e-4f); Assert.AreEqual(1, c.Boosts);
      Assert.AreEqual(PulseEventType.Boost, _events[0].Type); Assert.AreSame(c, _events[0].Enemy); }
    [Test] public void Charger_BoostIsCapped()
    { var c = Charger(1, 1f); var e = L(c);
      Run(P(0), e); Run(P(0), e); _events.Clear(); Run(P(0), e);
      Assert.AreEqual(GameplayTuning.ChargerMaxBoosts, c.Boosts);
      Assert.AreEqual(0.8f * GameplayTuning.ChargerBoostMultiplier * GameplayTuning.ChargerBoostMultiplier, c.Speed, 1e-4f);
      Assert.AreEqual(0, _events.Count); }
    [Test] public void Charger_RightColor_DiesWithoutBoost()
    { var c = Charger(0, 1f); var e = L(c); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(0, e.Count); Assert.AreEqual(0, c.Boosts); }
    [Test] public void Fever_NeverBoostsACharger()
    { var c = Charger(1, 1f); var e = L(c); var p = P(0, fever: true);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(0, e.Count); Assert.AreEqual(0, c.Boosts);
      foreach (var ev in _events) Assert.AreNotEqual(PulseEventType.Boost, ev.Type); }
    [Test] public void GrayCharger_Reveal_IsNotABoost()
    { var c = Charger(1, 1f); c.IsHidden = true; var e = L(c); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.IsFalse(c.IsHidden); Assert.AreEqual(0, c.Boosts); Assert.AreEqual(0.8f, c.Speed, 1e-4f); Assert.IsFalse(p.HitWrongColor);
      Assert.AreEqual(1, e.Count);
      foreach (var ev in _events) Assert.AreNotEqual(PulseEventType.Boost, ev.Type); }
    [Test] public void BasicEnemy_WrongColor_NeverSpeedsUp()
    { var b = E(1, 1f); float speed = b.Speed; Run(P(0), L(b)); Assert.AreEqual(speed, b.Speed); Assert.AreEqual(0, b.Boosts); }
    // Run-on (GameplayTuning.PulsePassThrough): after its first stop a pulse goes a little further before ending.
    [Test] public void WrongColor_RunOn_KillsAMatchingEnemyJustBehind()
    { var e = L(E(1, 2f), E(0, 2.3f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.IsTrue(p.HitWrongColor); Assert.AreEqual(1, p.Kills); Assert.AreEqual(1, e.Count); Assert.AreEqual(1, e[0].ColorIndex); }
    [Test] public void WrongColor_RunOn_StopsBeforeAFartherEnemy()
    { var e = L(E(1, 2f), E(0, 2.6f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(0, p.Kills); Assert.AreEqual(2, e.Count); }
    [Test] public void Reveal_RunOn_KillsAMatchingEnemyJustBehind()
    { var e = L(E(1, 2f, true), E(0, 2.3f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(1, p.Kills); Assert.IsFalse(p.HitWrongColor); }
    [Test] public void Reveal_TheRevealedEnemyIsNotHitAgainByTheSamePulse()
    { var gray = E(0, 2f, true); var e = L(gray); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e));
      Assert.AreEqual(1, e.Count); Assert.IsFalse(gray.IsHidden); Assert.AreEqual(0, p.Kills); }
    [Test] public void Strip_TheSurvivingHalfIsNotAWrongColorForTheSamePulse()
    { var pair = Pair(0, 1, 2f); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, L(pair))); Assert.IsFalse(p.HitWrongColor); }
    [Test] public void Charger_IsBoostedOncePerPulse()
    { var c = Charger(1, 2f); Run(P(0), L(c)); Assert.AreEqual(1, c.Boosts); }
    [Test] public void RunOn_PastTheEdge_IsStillBlocked()
    { var e = L(E(1, 4.9f)); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.IsTrue(p.HitWrongColor); }
    [Test] public void ContactRadius_MatchesWhatThePulseHitsFirst()
    { var small = E(0, 2f); var big = E(1, 2.1f); big.HalfSize = 0.4f; var p = P(0);
      Assert.Less(PulseResolver.ContactRadius(big, 0.42f, 8f), PulseResolver.ContactRadius(small, 0.42f, 8f));
      Run(p, L(small, big)); Assert.IsTrue(p.HitWrongColor); }

    // HitProgress: what keeps the combo when a pulse kills nothing.
    [Test] public void Reveal_WithAWrongColorMateAlongside_IsProgress()
    { var e = L(E(1, 2f, true), E(1, 2f)); var p = P(0);
      Run(p, e); Assert.IsTrue(p.HitProgress); Assert.IsTrue(p.HitWrongColor); Assert.AreEqual(0, p.Kills); }
    [Test] public void Strip_WithAWrongColorMateAlongside_IsProgress()
    { var e = L(Pair(0, 1, 2f), E(0, 2f)); var p = P(1);
      Run(p, e); Assert.IsTrue(p.HitProgress); Assert.IsTrue(p.HitWrongColor); Assert.AreEqual(0, p.Kills); }
    [Test] public void WrongColorOnly_IsNotProgress()
    { var p = P(0); Run(p, L(E(1, 2f))); Assert.IsFalse(p.HitProgress); }
    [Test] public void PairHitByAThirdColor_IsNotProgress()
    { var p = P(2); Run(p, L(Pair(0, 1, 2f))); Assert.IsFalse(p.HitProgress); }

    // The miss pop-up shows on the enemy that blocked the pulse: the first wrong colour it met, not a later one.
    [Test] public void WrongColor_RecordsTheFirstBlockingEnemy()
    { var first = E(1, 2f); var second = E(2, 2.1f); var p = P(0);
      Run(p, L(second, first)); Assert.AreSame(first, p.WrongColorEnemy); }
    [Test] public void NoWrongColor_RecordsNoEnemy()
    { var p = P(0); Run(p, L(E(0, 2f), E(2, 3f, hidden: true))); Assert.IsNull(p.WrongColorEnemy); }

    [Test] public void NoEnemies_ZeroDelta_KeepsTravelling()
    { var p = P(0); Assert.AreEqual(PulseOutcome.Travelling, _resolver.Advance(p, L(), 8f, 5f, 0f, _events)); Assert.AreEqual(0, _events.Count); }

    [Test] public void IsMiss_OnlyWhenNothingKilledOrProgressed()
    { var p = P(0); Run(p, L(E(1, 1f))); Assert.IsTrue(p.IsMiss);                    // blocked by a wrong colour
      p = P(0); Run(p, L()); Assert.IsTrue(p.IsMiss);                                 // empty field
      p = P(0); Run(p, L(E(0, 1f), E(1, 2f))); Assert.IsFalse(p.IsMiss);              // killed, then blocked
      p = P(0); Run(p, L(E(1, 1f, hidden: true))); Assert.IsFalse(p.IsMiss);          // gray reveal
      p = P(0); Run(p, L(Pair(0, 1, 1f))); Assert.IsFalse(p.IsMiss);                  // chord strip
      p = P(0, fever: true); Run(p, L()); Assert.IsFalse(p.IsMiss); }                 // fever

    [Test] public void Restore_WrongColorOnAStrippedPair_BringsBothColoursBack()
    { var pair = Pair(0, 1, 1f); var e = L(pair); Run(P(0), e);           // 빨강이 벗김 → 남은 색 1
      var p = P(2); Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.IsTrue(p.IsMiss);
      Assert.AreSame(pair, PulseResolver.RestoreChordOnMiss(p, e));
      Assert.IsTrue(pair.IsChordPair); Assert.AreEqual(0, pair.ColorIndex); Assert.AreEqual(1, pair.SecondColorIndex); Assert.AreEqual(-1, pair.StrippedColorIndex); }
    [Test] public void Restore_AlsoWhenShootingTheAlreadyPoppedColour()
    { var pair = Pair(0, 1, 1f); var e = L(pair); Run(P(0), e); var p = P(0); Run(p, e);
      Assert.AreSame(pair, PulseResolver.RestoreChordOnMiss(p, e)); Assert.IsTrue(pair.IsChordPair); }
    [Test] public void Restored_Pair_NeedsTwoHitsAgain()
    { var pair = Pair(0, 1, 1f); var e = L(pair); Run(P(0), e); var p = P(2); Run(p, e); PulseResolver.RestoreChordOnMiss(p, e);
      var a = P(0); Run(a, e); Assert.AreEqual(1, e.Count); Assert.AreEqual(0, a.Kills);
      var b = P(1); Run(b, e); Assert.AreEqual(0, e.Count); Assert.AreEqual(1, b.Kills); }
    [Test] public void Restore_LeavesOtherEnemiesAlone()
    { var hit = Pair(0, 1, 1f); var other = Pair(0, 1, 3f); var intact = Pair(0, 2, 3.5f); var basic = E(1, 4f);
      var e = L(hit, other, intact, basic); Run(P(0), L(hit)); Run(P(0), L(other));   // 둘 다 반쪽
      var p = P(2); Run(p, e); Assert.AreSame(hit, PulseResolver.RestoreChordOnMiss(p, e));
      Assert.IsTrue(other.IsStrippedPair); Assert.IsTrue(intact.IsChordPair); Assert.AreEqual(0, intact.ColorIndex); Assert.AreEqual(1, basic.ColorIndex); }
    [Test] public void Restore_NotForAMissOnAnotherEnemy()
    { var pair = Pair(0, 1, 3f); var e = L(E(2, 1f), pair); Run(P(0), L(pair));
      var p = P(0); Run(p, e); Assert.IsTrue(p.IsMiss); Assert.IsNull(PulseResolver.RestoreChordOnMiss(p, e)); Assert.IsTrue(pair.IsStrippedPair); }
    [Test] public void Restore_NotWhenThePulseKilledFirst()
    { var pair = Pair(1, 2, 1.2f); var e = L(E(0, 1f), pair); Run(P(1), L(pair));    // 남은 색 2
      var p = P(0); Run(p, e); Assert.IsFalse(p.IsMiss); Assert.IsNull(PulseResolver.RestoreChordOnMiss(p, e)); Assert.IsTrue(pair.IsStrippedPair); }
    [Test] public void Restore_NotByTheStrippingPulse()
    { var pair = Pair(0, 1, 1f); var e = L(pair); var p = P(0); Run(p, e); Assert.IsNull(PulseResolver.RestoreChordOnMiss(p, e)); Assert.IsTrue(pair.IsStrippedPair); }
    [Test] public void Restore_SkipsAnEnemyThatIsGone()
    { var pair = Pair(0, 1, 1f); var e = L(pair); Run(P(0), e); var p = P(2); Run(p, e); e.Remove(pair);
      Assert.IsNull(PulseResolver.RestoreChordOnMiss(p, e)); Assert.IsTrue(pair.IsStrippedPair); }

    [Test] public void Dye_WrongColor_TakesThePulseColour_AndSurvivesIt()
    { var d = Dye(1, 1f); var e = L(d); var p = P(0);
      Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(1, e.Count); Assert.AreEqual(0, d.ColorIndex);
      Assert.IsTrue(p.HitWrongColor); Assert.AreSame(d, p.WrongColorEnemy); Assert.IsTrue(p.IsMiss); Assert.AreEqual(EnemyKind.Dye, d.Kind);
      Assert.AreEqual(PulseEventType.Dye, _events[0].Type); Assert.AreSame(d, _events[0].Enemy); Assert.AreEqual(0, _events[0].Points); }
    [Test] public void Dye_DiesToTheNextPulseOfThatColour()
    { var d = Dye(1, 1f); var e = L(d); Run(P(0), e); var p = P(0);
      Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(0, e.Count); Assert.AreEqual(1, p.Kills); }
    [Test] public void Dye_CyclingColoursNeverKillsIt()
    { var d = Dye(0, 3f); var e = L(d);
      for (int i = 0; i < 12; i++) { var p = P((i + 1) % 3); Assert.AreEqual(PulseOutcome.Blocked, Run(p, e), "shot " + i);
        Assert.IsTrue(p.IsMiss, "shot " + i); Assert.AreEqual((i + 1) % 3, d.ColorIndex, "shot " + i); }
      Assert.AreEqual(1, e.Count); }
    [Test] public void Dye_RightColour_DiesLikeABasicEnemy()
    { var e = L(Dye(0, 1f), E(0, 2f)); var p = P(0); Assert.AreEqual(PulseOutcome.ReachedEdge, Run(p, e)); Assert.AreEqual(2, p.Kills); }
    [Test] public void Dye_Fever_KillsWhateverTheColour()
    { var e = L(Dye(1, 1f)); var p = P(0, fever: true); Run(p, e); Assert.AreEqual(0, e.Count); }
    [Test] public void Dye_BlocksAndShieldsWhatIsBehind()
    { var e = L(Dye(1, 1f), E(1, 3f)); var p = P(0); Assert.AreEqual(PulseOutcome.Blocked, Run(p, e)); Assert.AreEqual(2, e.Count); }
    [Test] public void Dye_GroupOfTwo_BothDyedNeitherDies()
    { var a = Dye(1, 1f); var b = Dye(1, 1f); var e = L(a, b); var p = P(2);
      Run(p, e); Assert.AreEqual(2, e.Count); Assert.AreEqual(2, a.ColorIndex); Assert.AreEqual(2, b.ColorIndex); Assert.AreEqual(0, p.Kills); }
    [Test] public void Dye_SameColourEnemyInTheRunOn_StillDies_ButTheDyedOneDoesNot()
    { var d = Dye(1, 1f); var e = L(d, E(0, 1f + GameplayTuning.PulsePassThrough * 0.5f)); var p = P(0);
      Run(p, e); Assert.AreEqual(1, p.Kills); Assert.AreEqual(1, e.Count); Assert.AreSame(d, e[0]); Assert.AreEqual(0, d.ColorIndex); }
    [Test] public void WrongColorIndex_IsTheColourAtFirstContact_EvenForADyeEnemy()
    { var d = Dye(1, 1f); var p = P(0); Run(p, L(d)); Assert.AreEqual(1, p.WrongColorIndex); Assert.AreEqual(0, d.ColorIndex);
      var p2 = P(0); Run(p2, L(E(2, 1f))); Assert.AreEqual(2, p2.WrongColorIndex);
      var p3 = P(0); Run(p3, L()); Assert.AreEqual(-1, p3.WrongColorIndex); }
    [Test] public void NonDyeKinds_NeverChangeColour()
    { var b = E(1, 1f); var s = Splitter(1, 1f); var c = Charger(1, 1f);
      Run(P(0), L(b)); Run(P(0), L(s)); Run(P(0), L(c)); Assert.AreEqual(1, b.ColorIndex); Assert.AreEqual(1, s.ColorIndex); Assert.AreEqual(1, c.ColorIndex); }

    // Dyeing counts as a wrong colour, never as progress: a Miss unless the same pulse killed something.
    [Test] public void Dye_ThenAKillInTheRunOn_IsNotAMiss()
    { var e = L(Dye(1, 1f), E(0, 1f + GameplayTuning.PulsePassThrough * 0.5f)); var p = P(0);
      Run(p, e); Assert.AreEqual(1, p.Kills); Assert.IsFalse(p.IsMiss); }
    [Test] public void KillThenDye_IsNotAMiss()
    { var e = L(E(0, 1f), Dye(1, 1.2f)); var p = P(0);
      Run(p, e); Assert.AreEqual(1, p.Kills); Assert.IsFalse(p.IsMiss); }
    [Test] public void DyeAndAnotherWrongColour_IsAMiss()
    { var e = L(Dye(0, 1f), E(2, 1.2f)); var p = P(1);
      Run(p, e); Assert.AreEqual(0, p.Kills); Assert.IsTrue(p.IsMiss); Assert.AreEqual(2, e.Count); }
    [Test] public void FeverPulse_KillsADyeEnemy_NoMiss()
    { var p = P(1, fever: true); Run(p, L(Dye(0, 1f))); Assert.AreEqual(1, p.Kills); Assert.IsFalse(p.IsMiss); }
}
