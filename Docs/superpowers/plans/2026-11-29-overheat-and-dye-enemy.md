# 과열, 화음 적 복구, 물드는 적 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Miss 한 번이 콤보 끊김에 더해 과열(다음 쿨타임 2박)과 그 화음 적의 복구를 일으키게 하고, 틀린 색에 맞으면 그 색으로 물드는 적을 더해 색을 돌리며 연타하는 플레이를 손해로 만든다.

**Architecture:** 판정은 순수 규칙 클래스(`Assets/Scripts/Gameplay`)에 둔다. "Miss"를 `PulseState.IsMiss` 하나로 정의하고 과열(`PulseCooldown.Overheat`), 복구(`PulseResolver.RestoreChordOnMiss`)가 같은 판정을 쓴다. 물듦은 `PulseResolver.Advance`의 틀린 색 분기에, 등장은 `SpawnStage`의 새 열과 `SpawnDirector`에 넣는다. `ChordPulsePrototype`은 Miss 순간의 연결과 모양, 연출만 맡는다.

**Tech Stack:** Unity 6 (C#), NUnit EditMode 테스트, FMOD (변경 없음).

**Spec:** `Docs/superpowers/specs/2026-11-28-overheat-and-dye-enemy-design.md` (구현자는 이 문서를 끝까지 읽는다). 스폰 표의 배경은 `Docs/superpowers/specs/2026-11-27-spawn-curve-design.md`.

## Global Constraints

- FMOD 프로젝트와 뱅크, `Assets/Scripts/Audio`, `SoundManager`는 건드리지 않는다. 새 음원은 만들지 않는다. `Assets/Scripts/Visual`, `GamePanel`도 건드리지 않는다 (MISS 표시는 기존 `MissPopups.Show` 그대로 쓴다).
- 작업 트리에 사용자의 커밋되지 않은 수정이 많고, 사용자나 다른 세션이 같은 파일을 동시에 고칠 수 있다. **커밋하지 않는다.** `git add`, `git commit`, `git stash`, `git checkout --`, `git restore`, `git clean`, `git reset` 금지. 자기 태스크의 파일만 고친다. 고치기 직전에 파일을 다시 읽고, 컨트롤러가 떠 둔 사본(`.superpowers/sdd/2026-11-29-overheat-and-dye-enemy/backup/`)과 다르게 바뀐 부분이 자기 것이 아니면 덮어쓰지 말고 보고한다.
- Miss의 정의는 지금과 같다: 피버가 아닌 펄스가 처치 0, 진행(회색 공개, 화음 벗기기) 없이 끝남. 과열과 복구는 이 판정과 **정확히 같은** 순간과 조건에서만 일어난다.
- 과열: Miss로 끝난 펄스의 쿨타임은 발사 후 `OverheatCooldownBeats = 2.0`박. Miss가 아니면 1박. 입력 예약(마지막 0.25박)은 연장된 끝 기준. 피버 중에는 쿨타임도 과열도 없다.
- 화음 적 복구: 그 Miss의 `WrongColorEnemy`가 반쪽이 벗겨진 화음 적일 때 **그 적 하나만** 처음 두 색으로 되돌린다. 점수, 콤보(이미 Miss로 끊김), 처치음 변화 없음.
- 물드는 적: 피버가 아닌 펄스가 틀린 색으로 닿으면 그 펄스의 색이 된다. 틀린 색에 막힌 것과 똑같이 취급(막힘, `HitWrongColor`, `WrongColorEnemy`, 진행 아님). 그 펄스에는 잡히지 않고, 다음 같은 색 펄스에 죽는다. 횟수 제한 없음. 크기, 속도, 점수, 콤보, 처치음은 기본 적과 같다. 회색, 화음, 분열형, 돌격형과 겹치지 않는다.
- 물드는 적 확률(자리마다, 회색, 화음, 분열형이 아닌 자리): 0, 15, 30초 줄은 0. 60초 0.05, 120초 0.08, 180초 0.11, 300초 0.14, 420초 0.17, 600초 0.20. 피버 스폰에는 없다.
- 기존 규칙(콤보, 피버 조건, 코어 체력, 조작, 회색, 분열형, 돌격형)과 기존 테스트는 그대로 통과해야 한다.
- 정보 전달을 색에만 의존하지 않는다. 과열(코어의 굵은 점선 호, Miss 순간 코어 흔들림), 복구(도형이 다시 자라고 막대가 이어지며 적이 한 번 흔들림), 물듦(줄무늬 질감, 쓸고 지나가는 띠, 도형 교체, 한 번 커졌다 돌아옴)은 모양과 움직임으로 구분된다.
- 조정용 규칙 수치는 `GameplayTuning`에만 둔다. 화면 연출 수치는 `ChordPulsePrototype`의 상수로 둘 수 있다.
- 테스트 스타일: 네임스페이스 없음, `using NUnit.Framework;`, `[SetUp]`에서 상태 생성, 기존 헬퍼 재사용(`PulseResolverTests`의 `E`, `Pair`, `P`, `L`, `Run`).
- 테스트 실행: UnityMCP `refresh_unity` → `read_console`(오류 0, 새 경고 0) → `run_tests`(EditMode). 에디터가 연결되지 않으면 보고하고 멈춘다. 플레이 모드면 바꾸지 말고 보고하고 멈춘다(사용자가 플레이 중일 수 있다). 플레이 모드 확인이 필요한 태스크에서 들어갔다면 끝낼 때 반드시 나온다. 파일에 시험용 코드를 남기지 않는다 (확인은 플레이 모드 메모리 안에서 `FirePulse`, `SpawnFromNewDirection` 등을 리플렉션으로 불러서 한다).

## Review Focus

1. 펄스가 Miss로 끝나는 순간이 쿨타임이 이미 풀린 뒤이고 플레이어가 새로 쐈을 때(프레임이 크게 밀린 경우): 과열이 새 펄스의 잠금을 짧게 만들거나 진행 표시를 거꾸로 돌리면 안 된다. (Task 1: `Overheat_AfterANewerShot_NeverShortensIt`)
2. 비피버 펄스가 쏜 직후 피버가 시작되어 피버 중에 Miss로 끝날 때: 과열이 피버가 끝난 뒤까지 남거나 피버 중 발사를 막으면 안 된다. (Task 1: `Overheat_DuringFever_DoesNotLock`)
3. 반쪽 화음 적을 막은 펄스의 Miss 순간에 그 적이 이미 다른 펄스(피버 펄스)에 죽어 목록에 없을 때: 복구가 죽은 적을 되살리면 안 된다. (Task 2: `Restore_SkipsAnEnemyThatIsGone`)
4. 물드는 적이 같은 자리 동료(그룹)와 함께 올 때: 한 펄스가 동료 여럿에 닿으면 전부 그 색으로 물들고, 같은 펄스의 연장 구간에서 어느 것도 죽지 않아야 한다. (Task 3: `Dye_GroupOfTwo_BothDyedNeitherDies`)
5. 물드는 적으로 쓰였던 풀 오브젝트가 다른 종류로 재사용되거나, 연출 도중 죽거나 코어에 닿을 때: 줄무늬, 쓸기 띠, 커진 크기, 복구 중 축소된 도형이 남으면 안 된다. (Task 5, 플레이 모드 확인 항목)

---

### Task 1: 과열

**Files:**
- Modify: `Assets/Scripts/Gameplay/GameplayTuning.cs` (쿨타임 블록)
- Modify: `Assets/Scripts/Gameplay/PulseCooldown.cs`
- Modify: `Assets/Scripts/Gameplay/EnemyState.cs` (`PulseState`)
- Modify: `Assets/Scripts/ChordPulsePrototype.cs` (`Wave`, `FirePulse`, `Update`의 쿨타임 부분, `AdvanceWaves`의 Miss 처리, `DrawCooldownArc`, `CreateCoreIndicators`)
- Test: `Assets/Tests/Editor/PulseCooldownTests.cs`, `Assets/Tests/Editor/PulseResolverTests.cs`

**Interfaces:**
- Produces:

```csharp
// GameplayTuning (CooldownBeats 옆)
public const double OverheatCooldownBeats = 2.0;   // Miss로 끝난 펄스의 쿨타임 (발사 후 박)

// PulseState
/// 끝난 펄스가 Miss인가: 피버가 아니고 처치도 진행도 없음. 콤보 끊김, 과열, 화음 적 복구가 모두 이것을 본다.
public bool IsMiss => !IsFever && Kills == 0 && !HitProgress;

// PulseCooldown
/// 발사 시각 firedBeat의 펄스가 Miss로 끝났다: 잠금을 firedBeat + OverheatCooldownBeats까지 늘린다.
/// 지금 잠금이 이미 그보다 늦으면(더 새로운 발사) 아무것도 하지 않는다. 피버 중이면 아무것도 하지 않는다.
public void Overheat(double firedBeat, bool fever);
/// 지금 잠금이 과열로 늘어난 잠금이고 아직 풀리지 않았다 (피버 중이면 false).
public bool IsOverheated(double beat, bool fever);
```

규칙:
- `PulseCooldown`은 잠금 시작(`_lockStart`)과 끝(`_lockedUntil`)을 기억한다. `Progress`는 `(beat - start) / (end - start)`를 0..1로 자른 값이다(과열 중에도 호가 0에서 1까지 한 번 찬다). 1박 잠금일 때 지금 값과 같아야 한다.
- `Overheat`가 잠금을 늘리면 `_lockStart = firedBeat`, `_lockedUntil = firedBeat + OverheatCooldownBeats`, 과열 표시 플래그를 켠다. 새 `Lock`과 `Reset`은 플래그를 끈다.
- 예약 입력은 지금 코드대로(`_lockedUntil - beat <= CooldownBufferBeats`) 늘어난 끝 기준이 된다.

- [ ] **Step 1: 실패하는 테스트 추가** (`PulseCooldownTests`; 상수 `O = GameplayTuning.OverheatCooldownBeats`, `OEnd = 4.0 + O`)

```csharp
[Test] public void Overheat_ExtendsTheLockToTwoBeatsAfterTheShot()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, false);
  Assert.IsFalse(_cd.Press(End, false)); Assert.IsFalse(_cd.Press(OEnd - B - 0.01, false)); Assert.IsTrue(_cd.Press(OEnd, false)); }
[Test] public void Overheat_BufferedPress_FiresOnceAtTheExtendedEnd()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, false);
  Assert.IsFalse(_cd.Press(OEnd - B * 0.8, false)); Assert.IsFalse(_cd.Tick(End, false)); Assert.IsFalse(_cd.Tick(OEnd - 0.01, false));
  Assert.IsTrue(_cd.Tick(OEnd, false)); Assert.IsFalse(_cd.Tick(OEnd + 0.01, false)); }
[Test] public void Overheat_PressInsideTheOldBufferIsNotBuffered()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, false); Assert.IsFalse(_cd.Press(End - B * 0.5, false)); Assert.IsFalse(_cd.Tick(OEnd, false)); }
[Test] public void Overheat_ProgressFillsOverTwoBeats_AndFlagShows()
{ _cd.Press(4.0, false); Assert.IsFalse(_cd.IsOverheated(4.5, false)); _cd.Overheat(4.0, false);
  Assert.AreEqual(0.25f, _cd.Progress(4.0 + O * 0.25, false), 1e-4f); Assert.IsTrue(_cd.IsOverheated(4.0 + O * 0.25, false));
  Assert.IsFalse(_cd.IsOverheated(OEnd, false)); Assert.AreEqual(1f, _cd.Progress(OEnd, false)); }
[Test] public void Overheat_AfterANewerShot_NeverShortensIt()
{ _cd.Press(4.0, false); Assert.IsTrue(_cd.Press(End + 0.5, false)); _cd.Overheat(4.0, false);
  Assert.IsFalse(_cd.Press(End + 0.5 + C - 0.01, false)); Assert.IsTrue(_cd.Press(End + 0.5 + C, false)); }
[Test] public void Overheat_DuringFever_DoesNotLock()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, true);
  Assert.IsTrue(_cd.Press(4.5, true)); Assert.IsTrue(_cd.Press(End, false)); Assert.IsFalse(_cd.IsOverheated(End, false)); }
[Test] public void NewShotAfterOverheat_IsAPlainOneBeatLock()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, false); Assert.IsTrue(_cd.Press(OEnd, false));
  Assert.IsFalse(_cd.IsOverheated(OEnd + 0.1, false)); Assert.IsTrue(_cd.Press(OEnd + C, false)); }
[Test] public void Reset_ClearsOverheat()
{ _cd.Press(4.0, false); _cd.Overheat(4.0, false); _cd.Reset(); Assert.IsTrue(_cd.Press(4.5, false)); }
```

`PulseResolverTests`에 Miss 판정 테스트를 더한다:

```csharp
[Test] public void IsMiss_OnlyWhenNothingKilledOrProgressed()
{ var p = P(0); Run(p, L(E(1, 1f))); Assert.IsTrue(p.IsMiss);                    // 틀린 색에 막힘
  p = P(0); Run(p, L()); Assert.IsTrue(p.IsMiss);                                 // 빈 곳
  p = P(0); Run(p, L(E(0, 1f), E(1, 2f))); Assert.IsFalse(p.IsMiss);              // 잡고 막힘
  p = P(0); Run(p, L(E(1, 1f, hidden: true))); Assert.IsFalse(p.IsMiss);          // 회색 공개
  p = P(0); Run(p, L(Pair(0, 1, 1f))); Assert.IsFalse(p.IsMiss);                  // 화음 벗기기
  p = P(0, fever: true); Run(p, L()); Assert.IsFalse(p.IsMiss); }                 // 피버
```

- [ ] **Step 2: 테스트 실행, 컴파일 실패 확인**
- [ ] **Step 3: `OverheatCooldownBeats`, `PulseState.IsMiss`, `PulseCooldown.Overheat`/`IsOverheated`/`Progress` 구현.** 테스트 통과 확인.
- [ ] **Step 4: 화면 연결** (`ChordPulsePrototype`)
  - `Wave`에 `public double FiredBeat;`. `FirePulse(bool fever, double beat)`가 채운다 (`Update`의 호출부 수정).
  - `AdvanceWaves`의 Miss 조건을 `pulse.IsMiss`로 바꾸고(동작 동일), 그 블록 안에서 `_pulseCooldown.Overheat(wave.FiredBeat, _soundManager.FeverActive)`와 코어 흔들림 시작을 더한다.
  - 과열 호: `DrawCooldownArc(progress, overheated)`. 과열 중에는 호의 굵기가 `CooldownArcWidth * OverheatArcWidthScale`(2.0)이고 점선이다. 점선은 호를 짧은 조각과 빈칸이 번갈아 나오게 그린다(예: 같은 `LineRenderer`에서 `colorGradient` 알파 키 대신 조각마다 따로 그리기 어렵다면, 과열 전용 `LineRenderer` 몇 개를 미리 만들어 조각을 하나씩 맡기거나 점선 텍스처와 `LineTextureMode.Tile`을 쓴다; 텍스처는 `_ringMaterial`을 바꾸지 말고 별도 재질에). 호의 길이로 남은 시간을 읽는 방식과 호의 색(선택 색)은 그대로다. 과열이 아닐 때는 지금과 똑같이 보인다.
  - 코어 흔들림: Miss 순간부터 `MissShakeSeconds`(0.25초) 동안 코어 링, 코어 도형, 쿨타임 호가 좌우로 흔들리고(진폭 `MissShakeStrength` 0.05 월드 단위에서 0으로 줄어듦) 끝나면 제자리. 기존 흔들림(코어 피격, 게임 오버)이 쓰는 위치 값과 싸우지 않게, 같은 프레임에 둘 다 있으면 더 큰 쪽만 쓰거나 더한다(구현자가 기존 코드를 보고 정한다). 라운드 시작과 게임 오버에서 흔들림 상태를 지운다.
- [ ] **Step 5: EditMode 전체 실행, 콘솔 오류/새 경고 0 확인.** 플레이 모드 확인(에디터가 플레이 중이 아닐 때만): 메모리에서 빈 곳에 `FirePulse`를 불러 Miss를 내고, 다음 몇 프레임의 `_pulseCooldown.IsOverheated`와 `Progress`가 2박에 걸쳐 차는지, 예외가 없는지 본다. 끝나면 플레이 모드에서 나온다.

---

### Task 2: 화음 적 복구

**Files:**
- Modify: `Assets/Scripts/Gameplay/EnemyState.cs` (`EnemyState`)
- Modify: `Assets/Scripts/Gameplay/PulseResolver.cs`
- Modify: `Assets/Scripts/ChordPulsePrototype.cs` (`SpawnFromNewDirection`, `AdvanceWaves`의 Miss 블록, `Enemy`, `Update`의 적 위치 루프, `ApplyEnemyAppearance`)
- Test: `Assets/Tests/Editor/PulseResolverTests.cs`

**Interfaces:**
- Consumes: `PulseState.IsMiss` (Task 1)
- Produces:

```csharp
// EnemyState
public int ChordFirstColor = -1;    // 화음 적: 처음의 ColorIndex (스폰 때 기록). 아니면 -1
public int ChordSecondColor = -1;   // 화음 적: 처음의 SecondColorIndex. 아니면 -1
public bool IsStrippedPair => !IsChordPair && StrippedColorIndex >= 0;

// PulseResolver
/// 끝난 펄스가 Miss이고 그 WrongColorEnemy가 enemies에 남아 있는 반쪽짜리 화음 적이면 처음 두 색으로 되돌리고 그 적을 돌려준다.
/// 아니면 아무것도 바꾸지 않고 null.
public static EnemyState RestoreChordOnMiss(PulseState pulse, List<EnemyState> enemies);
```

규칙: 되돌리면 `ColorIndex = ChordFirstColor`, `SecondColorIndex = ChordSecondColor`, `StrippedColorIndex = -1`. `ChordFirstColor < 0`이면 되돌리지 않는다. `HalfSize`, `Distance`, `Speed`는 그대로.

- [ ] **Step 1: 실패하는 테스트 추가.** `Pair` 헬퍼가 `ChordFirstColor = c1`, `ChordSecondColor = c2`도 채우게 고친다(기존 테스트에 영향 없음). 헬퍼 `Stripped(c1, c2, stripColor, distance)`: `Pair`를 만들고 `stripColor` 펄스 하나를 `Run`해서 반쪽을 벗긴 뒤 돌려준다.

```csharp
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
```

- [ ] **Step 2: 테스트 실행, 실패 확인**
- [ ] **Step 3: 필드, `IsStrippedPair`, `RestoreChordOnMiss` 구현.** 테스트 통과 확인.
- [ ] **Step 4: 화면 연결**
  - `SpawnFromNewDirection`: 화음 적이면 `ChordFirstColor = order.ColorIndex`, `ChordSecondColor = order.SecondColorIndex`. 뷰의 `LeftColor`는 이미 처음 `ColorIndex`이므로 되돌린 뒤 왼쪽/오른쪽 배치가 처음과 같다.
  - `AdvanceWaves`의 Miss 블록: `ShowMiss`와 `PlayMiss`(둘 다 되돌리기 전의 색을 본다) **뒤에** `RestoreChordOnMiss(pulse, _enemyStates)`를 부르고, 돌려받은 적이 있으면 그 뷰의 복구 연출을 시작하고 `ApplyEnemyAppearance`.
  - 복구 연출(`Enemy`에 `RestoreAge` 같은 진행값; 풀에서 꺼낼 때와 `ApplyEnemyAppearance`가 부를 때 끝난 상태로 초기화되어야 함): `RestoreSeconds`(0.3초) 동안 벗겨졌던 쪽 도형이 크기 0에서 원래 크기(`ChordShapeScale`)로 자라나고, 막대가 가운데에서 양쪽으로 길어져 다시 이어지며, 적 전체가 진행 방향 옆으로 한 번 흔들린다(진폭 0.04 월드 단위, 감쇠). 시작할 때 벗겨졌던 도형 자리에 그 색의 작은 조각이 모여드는 느낌을 원하면 기존 `Shatter`를 쓰지 말고(바깥으로 튐) 생략해도 된다. 연출이 끝나면 도형과 막대의 크기와 위치는 `CreateChordParts`가 만든 값과 정확히 같아야 한다. 연출 도중 그 적이 죽으면(`StartDying`) 또는 코어에 닿으면 연출을 끊고 원래 크기로 둔다.
- [ ] **Step 5: EditMode 전체 실행, 콘솔 0.** 플레이 모드 확인: 메모리에서 화음 적을 스폰(`SpawnFromNewDirection`에 `SecondColorIndex >= 0` 주문), 한 색으로 벗기고, 틀린 색 `FirePulse`로 Miss → 상태가 처음 두 색으로, 뷰의 도형 둘과 막대가 다시 켜지고 연출 후 원래 크기인지, 예외 없는지. 끝나면 나온다.

---

### Task 3: 물드는 규칙

**Files:**
- Modify: `Assets/Scripts/Gameplay/EnemyState.cs` (`EnemyKind`, `PulseEventType`)
- Modify: `Assets/Scripts/Gameplay/PulseResolver.cs`
- Test: `Assets/Tests/Editor/PulseResolverTests.cs`

**Interfaces:**
- Produces:

```csharp
public enum EnemyKind { Basic, Splitter, Charger, Dye }
public enum PulseEventType { Kill, Reveal, Strip, Split, Boost, Dye }
// Dye 이벤트: Enemy = 물든 적(이미 새 ColorIndex), Points = 0, Parent = null.
```

규칙: `Advance`의 틀린 색 분기(회색 공개도 화음 벗기기도 아닌 경우)에서 `hit.Kind == EnemyKind.Dye`이면 `hit.ColorIndex = pulse.ColorIndex`와 `Dye` 이벤트를 더한다. 막힘, `HitWrongColor`, `WrongColorEnemy`는 일반 적과 같다. 그 펄스가 연장 구간에서 다시 잡지 못하는 것은 이미 있는 `pulse.Touched`가 보장한다 (새 필드 불필요). 피버 펄스와 맞는 색 펄스는 일반 적처럼 죽인다. `Advance`에 새 할당 없음.

- [ ] **Step 1: 실패하는 테스트 추가.** 헬퍼 `Dye(color, distance)` = `E`에 `Kind = EnemyKind.Dye`.

```csharp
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
[Test] public void NonDyeKinds_NeverChangeColour()
{ var b = E(1, 1f); var s = Splitter(1, 1f); var c = Charger(1, 1f);
  Run(P(0), L(b)); Run(P(0), L(s)); Run(P(0), L(c)); Assert.AreEqual(1, b.ColorIndex); Assert.AreEqual(1, s.ColorIndex); Assert.AreEqual(1, c.ColorIndex); }
```

- [ ] **Step 2: 테스트 실행, 컴파일 실패 확인**
- [ ] **Step 3: 열거형과 `Advance` 규칙 구현.** `ChordPulsePrototype.AdvanceWaves`의 이벤트 루프에 `Dye` 분기가 없으면 처치로 처리되므로, 이 태스크에서 최소 연결로 `if (pulseEvent.Type == PulseEventType.Dye) { ApplyEnemyAppearance(enemy); continue; }`를 더한다 (모양과 연출은 Task 5).
- [ ] **Step 4: EditMode 전체 실행, 콘솔 0.**

---

### Task 4: 물드는 적 등장

**Files:**
- Modify: `Assets/Scripts/Gameplay/GameplayTuning.cs` (`SpawnStage`, `SpawnStages`)
- Modify: `Assets/Scripts/Gameplay/SpawnDirector.cs`
- Test: `Assets/Tests/Editor/SpawnDirectorTests.cs`

**Interfaces:**
- Consumes: `EnemyKind.Dye` (Task 3)
- Produces:

```csharp
// SpawnStage: 생성자 마지막 인자와 필드
public readonly double DyeChance;   // 자리마다 (회색도 화음도 분열형도 아닐 때): 물드는 적
// SpawnOrder.Mate(): Kind가 Dye이면 동료도 Dye (그 자리의 적 전부가 물드는 적). 그 외 종류는 지금처럼 Basic.
```

규칙: 표에 "물듦" 열을 끝에 더하고 값은 Global Constraints대로. `TryNext`의 비피버 자리에서 분열형 판정 바로 뒤에, `!hidden && secondColor < 0 && kind == EnemyKind.Basic && stage.DyeChance > 0`일 때만 난수를 뽑아 `DyeChance` 확률로 `kind = EnemyKind.Dye`. 끼어들기(Mixed) 자리와 썰물 자리도 대상이다. 피버 스폰, 오프닝, 돌격형 자리는 대상이 아니다. 60초 전 줄은 확률 0이라 난수 순서가 지금과 같다.

- [ ] **Step 1: 실패하는 테스트 추가, 기존 표 테스트 갱신.** `SpawnStages_KeepTheRulesOfTheTable`의 확률 목록과 `SpawnStages_LearningRowsHaveNoSpecialsAndNoGroups`의 합에 `DyeChance`를 더한다.

```csharp
[Test] public void DyeChances_FollowTheSpec()
{ CollectionAssert.AreEqual(new[] { 0.0, 0.0, 0.0, 0.05, 0.08, 0.11, 0.14, 0.17, 0.20 },
    GameplayTuning.SpawnStages.Select(r => r.DyeChance).ToArray()); }
[Test] public void Dyes_AreNeverGrayPairsOrInFever()
{ var s = NoChargers(AfterOpening(Collect(0, 4000, Ctx(section: 3, seconds: 300))));
  var dyes = s.Where(x => x.order.Kind == EnemyKind.Dye).ToList(); Assert.Greater(dyes.Count, 20);
  foreach (var x in dyes) { Assert.IsFalse(x.order.Hidden); Assert.AreEqual(-1, x.order.SecondColorIndex); }
  Assert.IsFalse(Collect(0, 400, Ctx(fever: true, seconds: 600)).Any(x => x.order.Kind == EnemyKind.Dye)); }
[Test] public void Dyes_FollowTheTable()
{ var s = NoChargers(AfterOpening(Collect(0, 20000, Ctx(section: 3, seconds: 300))));
  var eligible = s.Where(x => !x.order.Hidden && x.order.SecondColorIndex < 0 && x.order.Kind != EnemyKind.Splitter).ToList();
  double share = eligible.Count(x => x.order.Kind == EnemyKind.Dye) / (double)eligible.Count;
  Assert.AreEqual(Stage(300).DyeChance, share, 0.04); }
[Test] public void NoDyes_BeforeSixtySeconds()
{ Assert.IsFalse(Collect(0, 4000, Ctx(section: 3, seconds: 59)).Any(x => x.order.Kind == EnemyKind.Dye)); }
[Test] public void DyeMates_AreDyesToo_OtherMatesStayBasic()
{ var dye = new SpawnOrder { Kind = EnemyKind.Dye, ColorIndex = 1, Count = 3 }; Assert.AreEqual(EnemyKind.Dye, dye.Mate().Kind);
  var split = new SpawnOrder { Kind = EnemyKind.Splitter, ColorIndex = 1, Count = 3 }; Assert.AreEqual(EnemyKind.Basic, split.Mate().Kind); }
```

`Dyes_FollowTheTable`의 비율 분모는 `Splitters_FollowTheTable`이 쓰는 방식을 보고 맞춘다 (분열형 판정 뒤에 뽑으므로 분열형 자리는 분모에서 뺀다).

- [ ] **Step 2: 테스트 실행, 실패 확인**
- [ ] **Step 3: 열, 표 값, `TryNext` 판정, `Mate` 구현.** 기존 `SpawnDirectorTests`가 60초 이후 고정 시드에서 난수 순서에 기대는 테스트가 있으면 깨질 수 있다: 깨지면 테스트의 의도(비율, 규칙)를 지키는 쪽으로만 고치고 무엇을 왜 고쳤는지 보고한다. 규칙을 고쳐 맞추지 않는다.
- [ ] **Step 4: `SpawnDirectorTests` 전체, 그다음 EditMode 전체 실행, 콘솔 0.**

---

### Task 5: 물드는 적의 모양과 연출

**Files:**
- Modify: `Assets/Scripts/ChordPulsePrototype.cs` (`_enemyShapes`, `CreateEnemyShapes`, `CreateKindParts`, `Enemy`, `CreateEnemyView`, `ApplyEnemyAppearance`, `AdvanceWaves`의 `Dye` 분기, `Update`의 적 위치 루프, `StartDying`)

**Interfaces:**
- Consumes: `EnemyKind.Dye`, `PulseEventType.Dye` (Task 3), `SpawnOrder.Mate()` (Task 4)

규칙과 모양:
- **줄무늬 도형**: `_enemyShapes` 끝에 색마다 줄무늬 도형 셋을 더한다(순서: 꽉 찬 3, 회색 사각형 1, 속 빈 3, 줄무늬 3; `StripedShape(shape)` 같은 인덱스 함수). 줄무늬 도형 = 그 색 도형의 바깥 테두리 띠(`OutlineThickness`보다 가는 두께, 예 0.1) + 안쪽을 비스듬한(45°) 줄로 채운 것. 줄 간격과 굵기는 64px 텍스처에서 줄 하나가 최소 5px 이상이고 도형 안에 줄이 3~4개 보이는 값으로 잡는다(가장 작게 보일 때도 뭉개지지 않게). 줄은 스프라이트 로컬 공간에 고정되므로 적이 코어를 향해 회전해도 진행 방향에 늘 비스듬하다.
- **모양**: `Kind == Dye`인 단독 적은 `Body`에 자기 색 줄무늬 도형, 색은 `Colors[ColorIndex]`, 크기는 기본 적과 같다. 회색, 화음, 분열형, 돌격형 부품은 꺼진다.
- **물드는 순간**(`Dye` 이벤트; `Enemy`에 연출 진행값, 풀 재사용과 `ApplyEnemyAppearance`에서 초기화):
  1. 펄스 색의 띠(새 자식 7 "Dye Sweep", 회색 사각형 스프라이트를 가늘고 길게)가 `DyeSweepSeconds`(0.18초) 동안 줄무늬 방향을 따라 적의 한쪽에서 반대쪽으로 지나간다.
  2. 띠가 가운데를 지나는 순간 `Body`가 새 색의 줄무늬 도형으로 바뀐다(색과 도형이 함께 바뀜). 그 전까지는 이전 색과 도형을 보인다(이벤트 때 이전 색을 뷰에 기억).
  3. 바뀐 직후 `DyePopSeconds`(0.15초) 동안 크기가 `DyePopScale`(1.25)배에서 1배로 돌아온다.
  4. MISS 표시는 기존 Miss 처리(`ShowMiss`)가 그 적 위에 띄운다(추가 작업 없음).
- 연출 도중 그 적이 죽으면(`StartDying`) 연출을 끊는다: 띠를 끄고, 크기를 기본으로 되돌린 뒤 지금 색으로 죽는 연출을 시작한다. 코어에 닿아 풀로 돌아갈 때도 끊는다. `StartDying`은 물드는 적의 `Body`를 다른 적처럼 속 빈 도형으로 바꾼다.
- 줄무늬 도형은 코어 아이콘(선택 색 표시), 조준 표시, 죽는 연출의 조각 색과 섞이지 않는다.

- [ ] **Step 1: 줄무늬 도형 생성과 단독 물드는 적의 모양 구현**
- [ ] **Step 2: 물드는 순간 연출과 끊김 처리 구현**
- [ ] **Step 3: EditMode 전체 실행, 콘솔 오류/새 경고 0**
- [ ] **Step 4: 플레이 모드 확인** (에디터가 플레이 중이 아닐 때만; 끝나면 나온다): 메모리에서 `Kind = Dye` 주문을 `SpawnFromNewDirection`으로 스폰(Count 2짜리 동료 포함), 틀린 색 `FirePulse` → 상태 색이 펄스 색, `Body.sprite`가 새 색의 줄무늬 도형, 연출 후 크기 기본, 그 펄스에 안 죽음; 같은 색 `FirePulse` → 죽음. 풀에서 같은 오브젝트가 일반 적, 화음 적으로 다시 나올 때 줄무늬와 띠가 남지 않는지(`Body.sprite`, 자식 7 `enabled`, `localScale`). 예외 없음. 장면 캡처가 가능하면 줄무늬가 보이는 스크린샷을 남긴다.

---

### 마지막: 문서

- 기획 문서의 상태 줄을 구현 결과로 고치고(예: "구현됨 (2026-11-29), 플레이 확인 전"), 구현하며 정한 값(점선 방식, 흔들림 수치, 연출 시간, 동료도 물드는 적, 쓸기 띠 방식)을 새 절 "8. 구현하며 정한 것"에 적는다. 문서와 달라진 값이 있으면 그 자리도 고친다.
