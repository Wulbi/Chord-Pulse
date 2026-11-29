"""
Pattern data: the eight fever tracks (lead, shaker, bass fifths, build roll, build riser, impact, outro fall, outro
snare), for the PatternScheduler (Task 14), and the fever bed variants (VARIANTS, 2026-11-27). They were made by hand on the music event's timeline, so no generator ever
held them: extract_fever.py (now FMOD/Tools/retired/) read them from the event XML once (every copy - 4 tempo sections x 8 bars - was equal) and
printed the data block below. This file is the source from now on.

Fever phases (ArrangementState.Fever, ArrangementTimeline: a step function, no parameter lead):
    Build   the build-up bar (the last bar of the phrase before fever)  roll, riser    [old condition FeverBuild]
    Impact  fever's first beat                                          impact         [FeverImpact]
    Fever   the fever phrase: Impact + Fever + Outro                    lead, shaker, bass fifths   [Fever]
    Outro   fever's last bar                                            fall, snare    [FeverOutro]
Each clip is a 16-beat phrase like the timeline copy: 1-bar tracks are repeated in every bar, 4-bar tracks follow the
chords (C Am F G); a phase only lets its own bars through (the riser and the fall sound only in bar 4, G).

Layers = the eight old tracks (deleted in stages 3-8 Task 15b like the other migrated tracks). The tracks had no effects and no
ADSR: the lead, riser and fall played into the event's Harmony group (-> bus:/Music Bed/Harmony, ducked by the kill
chords, one block late like every Harmony layer), the rest into Music Bed (-> bus:/Music Bed/Layers). Every note keeps
its timeline length (stop with the 5 ms region-end fade) and its dB plus its track's fader (TRACK_DB; the one-shot path
has no track fader).

Fever bed variants (ArrangementState.FeverVariant, picked per fever by Unity's FeverSelector): variant 0 is the original
lead / shaker / bass fifths above; 1-3 replace those three parts for the whole fever phrase (Impact + Fever + Outro). The
build roll / riser, impact and outro clips are shared by every variant, and the bed and core drums play under all of
them as before (synthpop, intensity 3). Every variant keeps to C - Am - F - G chord tones, so any fever guest loop
(pattern_feature.py, fever=True) fits over any variant; variant 3 has no lead (its 16th arpeggio leaves room for one).
Chord progressions (progressions.py): every pitched part is built once per progression (patterns.expand). Lines written
over the original bars (lead, anthem lead, riser, fall) move bar by bar onto the progression's chords
(progressions.remap_rows); chord-built parts (bass, disco lead, arpeggio) read the bar's chord. Progression 0 plays the
original notes. The percussion is the same on every progression.
The snare rolls pitch the snare by fractions of a semitone per hit, so the fever percussion is one
instrument (FeverDrums) whose table maps each Note to (sample, pitch) directly (samples.pick with a dict). Data only.
"""
import progressions as P
import samples
from patterns import Clip, Inst, Layer, N, expand

# ---- data block (extract_fever.py) ----
# Fever lead: 4-bar pattern; condition {'Fever': (0.5, 1.0)}; ADSR None; track fader 0.0 dB
LEAD = [   # (beat in the phrase, MIDI, length beats, dB)
    (0.0, 72, 0.44, -15.0),
    (1.0, 76, 0.44, -15.0),
    (1.5, 79, 0.44, -15.0),
    (2.5, 76, 0.44, -15.0),
    (3.0, 79, 0.44, -15.0),
    (4.0, 69, 0.44, -15.0),
    (5.0, 72, 0.44, -15.0),
    (5.5, 76, 0.44, -15.0),
    (6.5, 72, 0.44, -15.0),
    (7.0, 76, 0.44, -15.0),
    (8.0, 65, 0.44, -15.0),
    (9.0, 69, 0.44, -15.0),
    (9.5, 72, 0.44, -15.0),
    (10.5, 69, 0.44, -15.0),
    (11.0, 72, 0.44, -15.0),
    (12.0, 67, 0.44, -15.0),
    (13.0, 71, 0.44, -15.0),
    (13.5, 74, 0.44, -15.0),
    (14.5, 71, 0.44, -15.0),
    (15.0, 74, 0.44, -15.0),
]
# Fever shaker: 1-bar pattern; condition {'Fever': (0.5, 1.0)}; ADSR None; track fader 0.0 dB
SHAKER = [   # (beat in the bar, pitch semitones, length beats, dB)
    (0.25, 0.0, 0.2, -18.0),
    (0.75, 0.0, 0.2, -20.0),
    (1.25, 0.0, 0.2, -18.0),
    (1.75, 0.0, 0.2, -20.0),
    (2.25, 0.0, 0.2, -18.0),
    (2.75, 0.0, 0.2, -20.0),
    (3.25, 0.0, 0.2, -18.0),
    (3.75, 0.0, 0.2, -20.0),
]
# Fever bass fifths: 4-bar pattern; condition {'Fever': (0.5, 1.0)}; ADSR None; track fader 0.0 dB
BASS_FIFTHS = [   # (beat in the phrase, MIDI, length beats, dB)
    (1.0, 43, 0.85, -10.0),
    (3.0, 43, 0.85, -10.0),
    (5.0, 40, 0.85, -10.0),
    (7.0, 40, 0.85, -10.0),
    (9.0, 36, 0.85, -10.0),
    (11.0, 36, 0.85, -10.0),
    (13.0, 38, 0.85, -10.0),
    (15.0, 38, 0.85, -10.0),
]
# Fever build roll: 1-bar pattern; condition {'FeverBuild': (0.5, 1.0)}; ADSR None; track fader -2.0 dB
BUILD_ROLL = [   # (beat in the bar, pitch semitones, length beats, dB)
    (0.0, 0.0, 0.2375, -30.0),
    (0.5, 0.363636374, 0.2375, -28.545454),
    (1.0, 0.727272749, 0.2375, -27.09091),
    (1.5, 1.09090912, 0.2375, -25.636364),
    (2.0, 1.4545455, 0.2375, -24.181818),
    (2.25, 1.81818187, 0.2375, -22.727272),
    (2.5, 2.18181825, 0.2375, -21.272728),
    (2.75, 2.5454545, 0.2375, -19.818182),
    (3.0, 2.909091, 0.2375, -18.363636),
    (3.25, 3.27272725, 0.2375, -16.9090919),
    (3.5, 3.63636374, 0.2375, -15.454546),
    (3.75, 4.0, 0.2375, -14.0),
]
# Fever build riser: 4-bar pattern; condition {'FeverBuild': (0.5, 1.0)}; ADSR None; track fader -4.0 dB
BUILD_RISER = [   # (beat in the phrase, MIDI, length beats, dB)
    (2.0, 60, 0.375, -22.0),
    (2.25, 64, 0.375, -20.0),
    (2.5, 67, 0.375, -18.0),
    (2.75, 72, 0.375, -16.0),
    (3.0, 76, 0.375, -14.0),
    (3.25, 79, 0.375, -12.0),
    (3.5, 84, 0.375, -10.0),
    (3.75, 84, 0.375, -8.0),
    (6.0, 57, 0.375, -22.0),
    (6.25, 60, 0.375, -20.0),
    (6.5, 64, 0.375, -18.0),
    (6.75, 69, 0.375, -16.0),
    (7.0, 72, 0.375, -14.0),
    (7.25, 76, 0.375, -12.0),
    (7.5, 81, 0.375, -10.0),
    (7.75, 84, 0.375, -8.0),
    (10.0, 65, 0.375, -22.0),
    (10.25, 69, 0.375, -20.0),
    (10.5, 72, 0.375, -18.0),
    (10.75, 77, 0.375, -16.0),
    (11.0, 81, 0.375, -14.0),
    (11.25, 84, 0.375, -12.0),
    (11.5, 84, 0.375, -10.0),
    (11.75, 84, 0.375, -8.0),
    (14.0, 55, 0.375, -22.0),
    (14.25, 59, 0.375, -20.0),
    (14.5, 62, 0.375, -18.0),
    (14.75, 67, 0.375, -16.0),
    (15.0, 71, 0.375, -14.0),
    (15.25, 74, 0.375, -12.0),
    (15.5, 79, 0.375, -10.0),
    (15.75, 83, 0.375, -8.0),
]
# Fever impact: 1-bar pattern; condition {'FeverImpact': (0.5, 1.0)}; ADSR None; track fader -3.0 dB
IMPACT = [   # (beat in the bar, sample, length beats, dB)
    (0.0, 'Pallor_Clap_Synthpop_v110.wav', 1.0, -12.0),
    (0.0, 'Pallor_Kick_Synthpop_v115.wav', 1.0, 0.0),
    (0.0, 'Pallor_OpenHat_Synthpop_v110.wav', 2.0, -4.0),
]
# Fever outro fall: 4-bar pattern; condition {'FeverOutro': (0.5, 1.0)}; ADSR None; track fader -4.0 dB
OUTRO_FALL = [   # (beat in the phrase, MIDI, length beats, dB)
    (2.0, 84, 0.375, -8.0),
    (2.25, 84, 0.375, -10.0),
    (2.5, 79, 0.375, -12.0),
    (2.75, 76, 0.375, -14.0),
    (3.0, 72, 0.375, -16.0),
    (3.25, 67, 0.375, -18.0),
    (3.5, 64, 0.375, -20.0),
    (3.75, 60, 0.375, -22.0),
    (6.0, 84, 0.375, -8.0),
    (6.25, 81, 0.375, -10.0),
    (6.5, 76, 0.375, -12.0),
    (6.75, 72, 0.375, -14.0),
    (7.0, 69, 0.375, -16.0),
    (7.25, 64, 0.375, -18.0),
    (7.5, 60, 0.375, -20.0),
    (7.75, 57, 0.375, -22.0),
    (10.0, 84, 0.375, -8.0),
    (10.25, 84, 0.375, -10.0),
    (10.5, 84, 0.375, -12.0),
    (10.75, 81, 0.375, -14.0),
    (11.0, 77, 0.375, -16.0),
    (11.25, 72, 0.375, -18.0),
    (11.5, 69, 0.375, -20.0),
    (11.75, 65, 0.375, -22.0),
    (14.0, 83, 0.375, -8.0),
    (14.25, 79, 0.375, -10.0),
    (14.5, 74, 0.375, -12.0),
    (14.75, 71, 0.375, -14.0),
    (15.0, 67, 0.375, -16.0),
    (15.25, 62, 0.375, -18.0),
    (15.5, 59, 0.375, -20.0),
    (15.75, 55, 0.375, -22.0),
]
# Fever outro snare: 1-bar pattern; condition {'FeverOutro': (0.5, 1.0)}; ADSR None; track fader -4.0 dB
OUTRO_SNARE = [   # (beat in the bar, pitch semitones, length beats, dB)
    (2.0, 0.0, 0.2375, -16.0),
    (2.25, -0.571428597, 0.2375, -18.5714283),
    (2.5, -1.14285719, 0.2375, -21.1428566),
    (2.75, -1.71428573, 0.2375, -23.7142868),
    (3.0, -2.28571439, 0.2375, -26.2857151),
    (3.25, -2.85714293, 0.2375, -28.8571434),
    (3.5, -3.42857146, 0.2375, -31.4285717),
    (3.75, -4.0, 0.2375, -34.0),
]
# ---- end of the data block ----

LAYERS_BUS, HARMONY = "Music Bed/Layers", "Music Bed/Harmony"
TRACK_DB = {"Fever build roll": -2.0, "Fever build riser": -4.0, "Fever impact": -3.0, "Fever outro fall": -4.0,
            "Fever outro snare": -4.0}

# The fever percussion: Note -> (samples.PERC entry, pitch). Unpitched sounds keep their drum-kit number; each other
# snare pitch of the rolls gets a note from SNARE_NOTE_BASE up, in pitch order.
SNARE_NOTE_BASE = 100
_PERC = {s[0]: s for s in samples.PERC}
_BY_FILE = {"Pallor_Kick_Synthpop_v115.wav": samples.KICK, "Pallor_Clap_Synthpop_v110.wav": samples.CLAP,
            "Pallor_OpenHat_Synthpop_v110.wav": samples.OPEN_HAT}
_SNARE = _PERC["Pallor_Snare_Synthpop_v115.wav"]
_SNARE_PITCHES = sorted({p for _, p, _, _ in BUILD_ROLL + OUTRO_SNARE} - {0.0})
FEVER_DRUMS_TABLE = {samples.SHAKER: (_PERC["Pallor_Shaker_Synthpop_v110.wav"], 0), samples.SNARE: (_SNARE, 0)}
FEVER_DRUMS_TABLE.update({n: (_PERC[f], 0) for f, n in _BY_FILE.items()})
FEVER_DRUMS_TABLE.update({SNARE_NOTE_BASE + i: (_SNARE, p) for i, p in enumerate(_SNARE_PITCHES)})
assert SNARE_NOTE_BASE + len(_SNARE_PITCHES) <= 128


def snare_note(pitch):
    return samples.SNARE if pitch == 0 else SNARE_NOTE_BASE + _SNARE_PITCHES.index(pitch)


# One (instrument, bus) event each, no ADSR (attack 0 / release 0 like the tracks).
LEAD_INST = Inst("FeverLead", samples.ORIGINAL["Red"], HARMONY, 0, 0, max_pitch=24)
PLUCK_INST = Inst("FeverPluck", samples.PLUCK, HARMONY, 0, 0, max_pitch=24)
BASS_INST = Inst("Bass", samples.BASS, LAYERS_BUS, 0, 0)
DRUMS_INST = Inst("FeverDrums", FEVER_DRUMS_TABLE, LAYERS_BUS, 0, 0, max_pitch=4)

# Impact gong (2026-11-29): it sounds C, so it rings only when fever's first chord holds a C (C, Am, F).
GONG_INST = Inst("Gong", samples.GONG, LAYERS_BUS, 0, 0)
GONG_DB = -12.0


def _gong(p):
    first = P.chords(p)[0]
    return [N(0.0, 24, 0, GONG_DB, GONG_INST)] if 0 in P.chord_tones(first) else []


FEVER_ON = ("Impact", "Fever", "Outro")   # the old Fever parameter: on for the whole fever phrase

LAYERS = [Layer(t, t) for t in ("Fever lead", "Fever shaker", "Fever bass fifths", "Fever build roll",
                                "Fever build riser", "Fever impact", "Fever outro fall", "Fever outro snare")]
LAYERS.append(Layer("Fever comp", "Fever comp"))   # variant chord / arpeggio parts (no old timeline track)
LAYERS.append(Layer("Fever gong", "Fever gong"))   # impact gong (2026-11-29; empty on progressions without a C)


def fits(inst):
    def ok(midis):
        try:
            for m in midis:
                inst.sample(m)
            return True
        except AssertionError:
            return False
    return ok


def phrase(layer, rows, inst):
    """A 4-bar track: (beat in the phrase, MIDI, length beats, dB)."""
    return [N(b, m, length, v + TRACK_DB.get(layer, 0.0), inst) for b, m, length, v in rows]


def melody(layer, rows, inst):
    """make(progression): a 4-bar line written over C - Am - F - G, moved bar by bar onto the progression."""
    return lambda p: phrase(layer, P.remap_rows(rows, p, lambda r: 1, fits(inst)), inst)


def chord_built(layer, make_bar, inst):
    """make(progression): per_bar rows built from each bar's chord data."""
    return lambda p: phrase(layer, per_bar(make_bar, p), inst)


def every_bar(layer, rows, note_of):
    """A 1-bar track repeated in the 4 bars of the phrase: (beat in the bar, x, length beats, dB); note_of(x) -> Note."""
    return [N(bar * 4 + b, note_of(x), length, v + TRACK_DB.get(layer, 0.0), DRUMS_INST)
            for bar in range(4) for b, x, length, v in rows]


# ---- fever bed variants 1-3 ----
# Per chord: the chord's tones from C5 up (lead / comp lines) and the lowest arpeggio voicing; roots are
# progressions.BASS_ROOT. Written for the original four chords, Dm / Em derived (progressions.derive).
TONES = P.derive({"C": (72, 76, 79), "Am": (72, 76, 81), "F": (72, 77, 81), "G": (74, 79, 83)},
                 lambda v: max(v) <= 84 and fits(LEAD_INST)(v))
ARP_BASE = P.derive({"C": (60, 64, 67), "Am": (57, 60, 64), "F": (57, 60, 65), "G": (55, 59, 62)},
                    lambda v: fits(PLUCK_INST)(list(v) + [v[0] + 24, v[2] + 12]))
VARIANT_NAMES = ["Fever Classic", "Disco Drive", "Anthem", "Arp Rush", "Band Lift"]
# Variant 4 "Band Lift" (2026-11-29) has no clips of its own: fever keeps the style it starts from, and for latin, rock
# and lo-fi the fever is that style's bed at full intensity plus the impact, outro and guest (FeverSelector.VariantStyles).


def per_bar(make, p):
    """make(bar, chord dict) -> rows with beats in the bar; returns rows with beats in the phrase (progression p)."""
    rows = []
    for bar, name in enumerate(P.chords(p)):
        ch = dict(name=name, root=P.BASS_ROOT[name], tones=TONES[name], arp=ARP_BASE[name])
        rows += [(bar * 4 + b,) + tuple(rest) for b, *rest in make(bar, ch)]
    return rows


def _fifths_bar(bar, ch):
    return [(1.0, P.fifth(ch["name"]), 0.85, -10.0), (3.0, P.fifth(ch["name"]), 0.85, -10.0)]


def drums(rows):
    """(beat in the phrase, drum Note, length beats, dB) -> FeverDrums notes."""
    return [N(b, n, length, v, DRUMS_INST) for b, n, length, v in rows]


# 1 Disco Drive: octave-bouncing bass 8ths, open hats on the off-beats, a syncopated lead hook an octave up.
def _disco_bass(bar, ch):
    return [(i * 0.5, ch["root"] + (12 if i % 2 else 0), 0.4, -11.0 if i % 2 == 0 else -13.0) for i in range(8)]


def _disco_lead(bar, ch):
    lo, mid, hi = ch["tones"]
    return [(0.0, mid, 0.4, -16.0), (0.75, hi, 0.3, -17.0), (1.5, mid, 0.4, -17.0), (2.5, lo + 12 if lo + 12 <= 84 else hi, 0.4, -15.0),
            (3.0, hi, 0.4, -16.0)] + ([(3.5, mid, 0.4, -18.0)] if bar != 3 else [])


DISCO_HATS = [(bar * 4 + b + 0.5, samples.OPEN_HAT, 0.45, -16.0) for bar in range(4) for b in range(4)]

# 2 Anthem: a sung lead in long notes, driving 8th roots, claps doubling every beat.
ANTHEM_LEAD = [   # (beat in the phrase, MIDI, length beats, dB)
    (0.0, 79, 2.0, -15.0), (2.0, 76, 1.0, -16.0), (3.0, 79, 1.0, -16.0),
    (4.0, 81, 2.0, -15.0), (6.0, 84, 1.0, -15.0), (7.0, 81, 1.0, -16.0),
    (8.0, 84, 2.0, -14.0), (10.0, 81, 1.0, -16.0), (11.0, 77, 1.0, -16.0),
    (12.0, 79, 2.0, -15.0), (14.0, 83, 1.5, -14.0),
]


def _anthem_bass(bar, ch):
    return [(i * 0.5, ch["root"], 0.42, -11.0 if i % 2 == 0 else -14.0) for i in range(8)]


ANTHEM_CLAPS = [(bar * 4 + b, samples.CLAP, 0.5, -17.0 if b % 2 == 0 else -15.0) for bar in range(4) for b in range(4)]


# 3 Arp Rush: 16th pluck arpeggio over two octaves (no lead), syncopated bass, 16th shaker.
def _arp(bar, ch):
    lo, mid, hi = ch["arp"]
    up = [lo, mid, hi, lo + 12, mid + 12, hi + 12, lo + 24, hi + 12]
    seq = up + up[::-1]
    rows = []
    for i, m in enumerate(seq):
        if bar == 3 and i == 15:
            continue   # nothing on the phrase's last 16th
        rows.append((i * 0.25, m, 0.22, -19.0 if i % 4 == 0 else -22.0))
    return rows


def _arp_bass(bar, ch):
    fifth = ch["root"] + 7
    return [(0.0, ch["root"], 1.2, -10.0), (1.5, ch["root"], 0.45, -12.0), (2.5, ch["root"], 0.45, -12.0),
            (3.0, fifth, 0.45, -11.0)]


ARP_SHAKER = [(bar * 4 + i * 0.25, samples.SHAKER, 0.2, -19.0 if i % 2 else -22.0)
              for bar in range(4) for i in range(16) if not (bar == 3 and i == 15)]


def variant(v, name, layer, make):
    """A variant's part; make(progression) -> notes (or a plain note list for percussion)."""
    if callable(make):
        return expand(f"FeverV{v}{name}", layer, make, fever=FEVER_ON, fever_variants=(v,))
    return [Clip(f"FeverV{v}{name}", layer, make, fever=FEVER_ON, fever_variants=(v,))]


# The fifths track was hand-made on C Am F G: the fifth of each bar's chord on beats 2 and 4 (same notes on progression 0).
assert per_bar(_fifths_bar, 0) == BASS_FIFTHS
CLIPS = [c for group in (
    expand("FeverLead", "Fever lead", melody("Fever lead", LEAD, LEAD_INST), fever=FEVER_ON, fever_variants=(0,)),
    [Clip("FeverShaker", "Fever shaker", every_bar("Fever shaker", SHAKER, lambda p: samples.SHAKER), fever=FEVER_ON,
          fever_variants=(0,))],
    expand("FeverBassFifths", "Fever bass fifths", chord_built("Fever bass fifths", _fifths_bar, BASS_INST),
           fever=FEVER_ON, fever_variants=(0,)),
    variant(1, "Bass", "Fever bass fifths", chord_built("", _disco_bass, BASS_INST)),
    variant(1, "Hats", "Fever shaker", drums(DISCO_HATS)),
    variant(1, "Lead", "Fever lead", chord_built("", _disco_lead, LEAD_INST)),
    variant(2, "Lead", "Fever lead", melody("", ANTHEM_LEAD, LEAD_INST)),
    variant(2, "Bass", "Fever bass fifths", chord_built("", _anthem_bass, BASS_INST)),
    variant(2, "Claps", "Fever shaker", drums(ANTHEM_CLAPS)),
    variant(3, "Arp", "Fever comp", chord_built("", _arp, PLUCK_INST)),
    variant(3, "Bass", "Fever bass fifths", chord_built("", _arp_bass, BASS_INST)),
    variant(3, "Shaker", "Fever shaker", drums(ARP_SHAKER)),
    [Clip("FeverBuildRoll", "Fever build roll", every_bar("Fever build roll", BUILD_ROLL, snare_note),
          fever=("Build",))],
    expand("FeverBuildRiser", "Fever build riser", melody("Fever build riser", BUILD_RISER, PLUCK_INST),
           fever=("Build",)),
    [Clip("FeverImpact", "Fever impact", every_bar("Fever impact", IMPACT, lambda f: _BY_FILE[f]), fever=("Impact",))],
    expand("FeverImpactGong", "Fever gong", _gong, fever=("Impact",)),
    expand("FeverOutroFall", "Fever outro fall", melody("Fever outro fall", OUTRO_FALL, PLUCK_INST), fever=("Outro",)),
    [Clip("FeverOutroSnare", "Fever outro snare", every_bar("Fever outro snare", OUTRO_SNARE, snare_note),
          fever=("Outro",))],
) for c in group]

assert len(VARIANT_NAMES) == __import__("patterns").FEVER_VARIANT_COUNT
