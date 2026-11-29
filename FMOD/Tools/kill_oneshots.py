"""
Kill chord one-shots: which instrument, notes, length and gain each style/colour plays (was kill_voices.py's
timeline notes; now Unity schedules them as one-shots of the shared instrument events, see instruments.py).

Registers every note a kill chord can play with the instrument library (LAYERS in instruments.py) and writes
Assets/Scripts/Audio/Generated/KillChordTable.g.cs and kill_oneshots.js (the FMOD project step that removes the old
timeline kill chords; the kill-chord mixing is in mixer.py; see the comment above JS_PATH). Run
`python FMOD/Tools/instruments.py` (it calls register() and also writes both files); running this file alone rewrites
only the table and the .js.

Values are the ones from the old kill_voices.py (style 3's target trimmed by 0.5 dB in Task 6). The instrument events normalise every note to instruments.NORMALIZE_DB
(-27 dB); GainDb = target - (-27). Style 0 uses the original synth samples at their original level (GainDb 0).
"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import progressions  # noqa: E402
import samples  # noqa: E402

CS_PATH = os.path.join(HERE, "..", "..", "Assets", "Scripts", "Audio", "Generated", "KillChordTable.g.cs")
BUS = "Kill Chords"    # mixer bus the instrument events play through (bus:/Kill Chords)
NORMALIZE_DB = -27.0   # keep equal to instruments.NORMALIZE_DB (not imported: instruments imports this module)
MAX_INSTANCES = 24     # one beat can stack 3 colours x 5 voices + extras on the same instrument

COLORS = ["Red", "Blue", "Yellow"]
VOICE_MIN = [1, 1, 1, 2, 3]   # smallest voicing (1 triad, 2 + octave, 3 + top voice) that plays voice i
BELL_LENGTH = 1.5
PUNCH_LENGTH = 0.7

# instrument name -> sample table
TABLES = {
    "OrigRed": samples.ORIGINAL["Red"], "OrigBlue": samples.ORIGINAL["Blue"], "OrigYellow": samples.ORIGINAL["Yellow"],
    "Marimba": samples.MARIMBA, "Vibes": samples.VIBES, "Glock": samples.GLOCK,
    "Brass": samples.BRASS, "Guitar": samples.GUITAR, "Clav": samples.CLAV,
    "Glass": samples.GLASS, "Harp": samples.HARP, "Bells": samples.BELLS,
    "Bass": samples.BASS, "Sub": samples.SUB,
}
# style -> colour -> (instrument, octave shift in semitones, note length in beats)
STYLES = {
    0: [("OrigRed", 0, 0.78), ("OrigBlue", 0, 0.78), ("OrigYellow", 0, 0.78)],
    1: [("Marimba", 0, 1.0), ("Vibes", 0, 1.5), ("Glock", 24, 1.5)],
    2: [("Brass", 0, 0.6), ("Guitar", -12, 0.6), ("Clav", 12, 0.5)],
    3: [("Glass", 0, 1.5), ("Harp", 0, 2.0), ("Bells", 12, 2.0)],
    4: [("Brass", 0, 0.6), ("Guitar", -12, 0.6), ("OrigRed", 0, 0.6)],      # rock (2026-11-29)
    5: [("Vibes", 0, 1.5), ("Harp", 0, 1.5), ("Marimba", 0, 1.0)],          # lo-fi
}
TARGET = [-27.0, -27.0, -27.0, -28.5, -27.0, -27.0]   # style 0: original per-note level (~-27 dB); 3 trimmed by the Task 6 styles capture
EXTRA = {"seventh": -30.0, "bell": -33.0, "punch": -30.0}


def _max_pitch(name):
    # the original synth leads/plucks are one sample each and were pitched up to +19 semitones on the timeline
    return 24 if name.startswith("Orig") else 15


def _fits(entry):
    """A chord's kill notes stay inside every style's instrument range (progressions.derive ok)."""
    try:
        for style, cols in STYLES.items():
            for inst, octave, _ in cols:
                for m in list(entry["v"]) + [entry["s"]]:
                    samples.pick(TABLES[inst], m + octave, _max_pitch(inst))
            samples.pick(TABLES["Bells"], entry["v"][2] + 12, 15)
        return True
    except AssertionError:
        return False


# Per chord id (progressions.CHORD_NAMES: C Am F G are the old bar order, then Dm Em): the voicing (VOICE_MIN voices),
# the seventh (combo 2+) and the low punch root. Dm / Em are derived from the original four (progressions.derive);
# KillChordPlanner reads the chord of the beat's bar from the phrase's progression.
_CHORDS = progressions.derive({
    "C": dict(v=(60, 64, 67, 72, 79), s=71), "Am": dict(v=(57, 60, 64, 69, 76), s=67),
    "F": dict(v=(53, 57, 60, 65, 72), s=64), "G": dict(v=(55, 59, 62, 67, 74), s=65),
}, _fits)
VOICING = [_CHORDS[c]["v"] for c in progressions.CHORD_NAMES]
SEVENTH = [_CHORDS[c]["s"] for c in progressions.CHORD_NAMES]
ROOT_LOW = [progressions.BASS_ROOT[c] + 12 for c in progressions.CHORD_NAMES]
CHORD_COUNT = len(progressions.CHORD_NAMES)
assert VOICING[:4] == [(60, 64, 67, 72, 79), (57, 60, 64, 69, 76), (53, 57, 60, 65, 72), (55, 59, 62, 67, 74)]
assert SEVENTH[:4] == [71, 67, 64, 65] and ROOT_LOW[:4] == [48, 45, 41, 43]


def punch_instrument(style):
    return "Sub" if style == 3 else "Bass"


# --- miss "ti-rik" (2026-11-28): a wrong note on the missed enemy's own kill instrument --------------------------------
# A pulse that kills nothing breaks the combo. Unity plays at once (not on the beat) a quick figure on the instrument the
# kill chord of that colour uses in the bed style ([style, colour] as above, fever = style 0): the chord's VOICING voice
# MISS_VOICE (a chord tone of the bar playing), then a semitone above it - a short, deliberate clash. A miss that lost a
# big combo plays three notes falling by semitones (+1, 0, -1). A pulse that hit no enemy (it reached the edge) uses the
# style's MISS_WHIFF colour an octave lower (or higher where the instrument does not reach down). Plays through bus:/SFX (not ducked, not under
# the Danger low-pass), louder than a kill note (MISS_DB over the style's kill-note level).
SFX_BUS = "SFX"
MISS_VOICE = 2
MISS_GAP_S = 0.05          # between the figure's notes
MISS_LENGTH_S = 0.11       # each note's length
MISS_FIGURE = [0, 1]       # semitones from the chord tone
MISS_BIG_FIGURE = [1, 0, -1]
MISS_BIG_COMBO = 5         # lost combo from which the big figure plays
MISS_DB = {"soft": 1.5, "normal": 3.0, "big": 5.0}   # dB over the kill-note level (combo 0 / normal / big)
MISS_WHIFF_COLOR = 1
# [style][colour 0-2, whiff] level trim (dB): a single miss note against that colour's 3-note kill chord differs by
# instrument, so each was rendered from the built bank (render_miss, 124 BPM, 2026-11-28) and trimmed until the
# ordinary miss peaks 3 dB over the colour's kill chord.
MISS_TRIM = [[0.5, 3.8, 0.8, 9.0], [2.3, 1.9, 5.1, 4.4], [5.3, -0.6, 0.7, -1.4], [2.6, -1.5, 2.6, 1.9],
             [5.3, -0.6, 0.5, -1.4], [1.9, -2.5, 2.3, 0.9]]   # rock / jazz rows: rendered the same way (2026-11-29)


def _miss_offsets():
    return sorted(set(MISS_FIGURE) | set(MISS_BIG_FIGURE))


def _miss_fits(inst, base):
    try:
        for o in _miss_offsets():
            samples.pick(TABLES[inst], base + o, _max_pitch(inst))
        return True
    except AssertionError:
        return False


def _whiff_octave(style):
    """Octave shift of the whiff: the colour's own shift an octave down, else an octave up (so a whiff never sounds
    like a blocked miss of that colour), else as it is."""
    inst, octave, _ = STYLES[style][MISS_WHIFF_COLOR]
    for shift in (octave - 12, octave + 12, octave):
        if all(_miss_fits(inst, VOICING[ch][MISS_VOICE] + shift) for ch in range(CHORD_COUNT)):
            return shift
    raise AssertionError(f"style {style}: no whiff octave fits {inst}")


MISS_WHIFF_OCTAVE = [_whiff_octave(s) for s in range(len(STYLES))]
for _s, _cols in STYLES.items():
    for _inst, _oct, _ in _cols:
        assert all(_miss_fits(_inst, VOICING[ch][MISS_VOICE] + _oct) for ch in range(CHORD_COUNT)), (_s, _inst)


def miss_notes():
    """Yield (instrument, midi) for every note a miss can play."""
    for style, cols in STYLES.items():
        heads = [(inst, octave) for inst, octave, _ in cols]
        heads.append((cols[MISS_WHIFF_COLOR][0], MISS_WHIFF_OCTAVE[style]))
        for inst, octave in heads:
            for ch in range(CHORD_COUNT):
                for o in _miss_offsets():
                    yield inst, VOICING[ch][MISS_VOICE] + octave + o


def all_notes():
    """Yield (instrument, midi) for every note any kill chord can play."""
    for style, cols in STYLES.items():
        for inst, octave, _ in cols:
            for pb in range(CHORD_COUNT):
                for m in VOICING[pb]:
                    yield inst, m + octave
                yield inst, SEVENTH[pb] + octave
        for pb in range(CHORD_COUNT):
            yield "Bells", VOICING[pb][2] + 12
            yield punch_instrument(style), ROOT_LOW[pb]


def register(lib):
    for name, table in TABLES.items():
        lib.add(name, table, MAX_INSTANCES, bus=BUS, max_pitch=_max_pitch(name))
    for inst, midi in all_notes():
        lib.need(inst, BUS, midi)
    miss_insts = sorted({inst for inst, _ in miss_notes()})
    for name in miss_insts:
        lib.add(name, TABLES[name], MAX_INSTANCES, bus=SFX_BUS, max_pitch=_max_pitch(name))
    for inst, midi in miss_notes():
        lib.need(inst, SFX_BUS, midi)


def _arr(values):
    return "{ " + ", ".join(str(v) for v in values) + " }"


def cs_text():
    n = len(STYLES)
    inst = [[c[0] for c in STYLES[s]] for s in range(n)]
    L = [
        "// Generated by FMOD/Tools/kill_oneshots.py - edit the Python file, not this one.",
        "// Kill chord one-shot tables: per style/colour instrument, octave shift and length, plus the voicing and extras.",
        "public static class KillChordTable",
        "{",
        f"    public const int Styles = {len(STYLES)};",
        "    public const int Colors = 3;",
        "",
        "    /// <summary>[style, colour] instrument (colour: 0 Red, 1 Blue, 2 Yellow).</summary>",
        "    public static readonly Instrument[,] ColorInstrument =",
        "    {",
    ]
    for s in range(n):
        L.append("        { " + ", ".join(f"Instrument.{x}" for x in inst[s]) + " },")
    L += ["    };", "", "    /// <summary>[style, colour] octave shift in semitones.</summary>",
          "    public static readonly int[,] Octave =", "    {"]
    for s in range(n):
        L.append("        " + _arr([c[1] for c in STYLES[s]]) + ",")
    L += ["    };", "", "    /// <summary>[style, colour] note length in beats.</summary>",
          "    public static readonly double[,] LengthBeats =", "    {"]
    for s in range(n):
        L.append("        " + _arr([repr(c[2]) for c in STYLES[s]]) + ",")
    L += ["    };", "", "    /// <summary>[style] main-note target level in dB; style 0 keeps the original per-note level.</summary>",
          "    public static readonly float[] TargetDb = " + _arr([f"{t}f" for t in TARGET]) + ";", "",
          "    /// <summary>Chord ids (PatternTable.ChordNames): 0 C, 1 Am, 2 F, 3 G, 4 Dm, 5 Em.</summary>",
          f"    public const int Chords = {CHORD_COUNT};", "",
          "    /// <summary>[chord, voice] MIDI note, lowest first.</summary>",
          "    public static readonly int[,] Voicing =", "    {"]
    for pb in range(CHORD_COUNT):
        L.append("        " + _arr(VOICING[pb]) + ",")
    L += ["    };", "",
          "    /// <summary>[voice] smallest voicing (1 triad, 2 + octave, 3 + top voice) that plays the voice.</summary>",
          "    public static readonly int[] VoiceMinVoicing = " + _arr(VOICE_MIN) + ";", "",
          "    public static readonly int[] Seventh = " + _arr(SEVENTH) + ";",
          "    public static readonly int[] RootLow = " + _arr(ROOT_LOW) + ";", "",
          f"    public const float SeventhDb = {EXTRA['seventh']}f;",
          f"    public const float BellDb = {EXTRA['bell']}f;",
          f"    public const float PunchDb = {EXTRA['punch']}f;",
          f"    public const double BellLengthBeats = {BELL_LENGTH!r};",
          f"    public const double PunchLengthBeats = {PUNCH_LENGTH!r};",
          f"    public const float NormalizeDb = {NORMALIZE_DB}f;",
          "    public const int BellStyleOffset = 12;   // bell plays VOICING[chord][2] + 12", "",
          "    public static Instrument PunchInstrument(int style)",
          "    {",
          f"        return style == 3 ? Instrument.Sub : Instrument.Bass;",
          "    }", "",
          "    // Miss \"ti-rik\" (kill_oneshots.py MISS_*): a wrong note on the missed colour's kill instrument.",
          "    /// <summary>Voice of <see cref=\"Voicing\"/> the miss figure starts from.</summary>",
          f"    public const int MissVoice = {MISS_VOICE};",
          f"    public const double MissGapSeconds = {MISS_GAP_S!r};",
          f"    public const double MissLengthSeconds = {MISS_LENGTH_S!r};",
          "    /// <summary>Semitones from the chord tone: the ordinary figure and the one for a big lost combo.</summary>",
          "    public static readonly int[] MissFigure = " + _arr(MISS_FIGURE) + ";",
          "    public static readonly int[] MissBigFigure = " + _arr(MISS_BIG_FIGURE) + ";",
          f"    public const int MissBigCombo = {MISS_BIG_COMBO};",
          "    /// <summary>dB over the style's kill-note level: combo 0 / ordinary / big lost combo.</summary>",
          f"    public const float MissSoftDb = {MISS_DB['soft']}f;",
          f"    public const float MissDb = {MISS_DB['normal']}f;",
          f"    public const float MissBigDb = {MISS_DB['big']}f;",
          "    /// <summary>A miss that hit no enemy: this colour's instrument, at MissWhiffOctave[style].</summary>",
          f"    public const int MissWhiffColor = {MISS_WHIFF_COLOR};",
          "    public static readonly int[] MissWhiffOctave = " + _arr(MISS_WHIFF_OCTAVE) + ";",
          "    /// <summary>[style, colour 0-2 / 3 = whiff] trim (dB) so an ordinary miss peaks 3 dB over that colour's kill chord.</summary>",
          "    public static readonly float[,] MissTrimDb =", "    {"] + [
          "        " + _arr([f"{v}f" for v in row]) + "," for row in MISS_TRIM] + [
          "    };",
          "}", ""]
    return "\n".join(L)


def write_if_different(path, text):
    """Writes only when the content changed (a second run leaves the file and its mtime alone)."""
    old = None
    if os.path.exists(path):
        with open(path, "r", encoding="utf-8", newline="") as f:
            old = f.read()
    if old == text:
        return False
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    return True


def write_table():
    write_if_different(CS_PATH, cs_text())


# --- FMOD project step: kill_oneshots.js (run after mixer.js) ------------------------------------------------------
# Removes what is left of the old timeline kill chords in the music event: the Red/Blue/Yellow kill chord tracks,
# leftover Kill combo/punch/<style> tracks, the in-event "Kill Chords" group, and the RedKills/BlueKills/YellowKills,
# *KillsEven/Odd and KillChordMix parameters (only if present; KillChordMix is now Unity's bus setVolume).
# The kill-chord mixing (bus:/Kill Chords chain, ducking of Harmony and Feature) moved to mixer.py.
# Idempotent. Run with FMOD Studio closed, then build as a SEPARATE command (the CLI can crash after saving):
#     fmodstudiocl.exe -script FMOD/Tools/kill_oneshots.js FMOD/ChordPulse/ChordPulse.fspro
#     fmodstudiocl.exe -build FMOD/ChordPulse/ChordPulse.fspro
JS_PATH = os.path.join(HERE, "kill_oneshots.js")
OLD_TRACKS = ["Red kill chord", "Blue kill chord", "Yellow kill chord"]
OLD_TRACK_PATTERN = r"^Kill (combo|punch|latin|funk|dreamy)$"
OLD_PARAMETERS = [c + s for c in COLORS for s in ("Kills", "KillsEven", "KillsOdd")] + ["KillChordMix"]

JS_TEMPLATE = r"""// Generated by FMOD/Tools/kill_oneshots.py - edit the Python file, not this one.
// Kill chords as Unity one-shots: removes what is left of the timeline kill chords (mixing: mixer.js).
var OLD_TRACKS = __OLD_TRACKS__;
var OLD_TRACK_PATTERN = new RegExp(__OLD_PATTERN__);
var OLD_PARAMETERS = __OLD_PARAMETERS__;

function log(m) { console.log("[kill-oneshots] " + m); }
var project = studio.project;
// The music event is gone since unity-music-clock Task 8 (remove_music_event.js); then only the parameters are checked.
var ev = project.lookup("event:/Music/ChordPulseGame");
if (!ev) ev = { groupTracks: [], parameters: [] };

function countNotes() { var n = 0; ev.groupTracks.forEach(function (t) { n += t.modules.length; }); return n; }
var notesBefore = countNotes();

// --- 1. old timeline kill chords and the in-event Kill Chords group (it only fed them) ---
var removed = [];
ev.groupTracks.slice().forEach(function (t) {
    var n = t.mixerGroup.name;
    if (OLD_TRACKS.indexOf(n) >= 0 || OLD_TRACK_PATTERN.test(n) || n === "Kill Chords") {
        removed.push(n + " (" + t.modules.length + ")");
        project.deleteObject(t);
    }
});
log("removed tracks: " + (removed.join(", ") || "none"));

// --- 2. parameters ---
var gone = [];
OLD_PARAMETERS.forEach(function (name) {
    var preset = null;
    project.model.ParameterPreset.findInstances().forEach(function (p) { if (p.isValid && p.name === name) preset = p; });
    if (!preset) return;
    ev.parameters.slice().forEach(function (proxy) {
        if (proxy.preset && (proxy.preset.id === preset.parameter.id || proxy.preset.id === preset.id)) project.deleteObject(proxy);
    });
    project.deleteObject(preset);
    gone.push(name);
});
log("removed parameters: " + (gone.join(", ") || "none"));
log("notes in event: " + notesBefore + " -> " + countNotes());
if (removed.length || gone.length) { project.save(); log("saved"); } else log("nothing to do");
"""


def js_text():
    return (JS_TEMPLATE.replace("__OLD_TRACKS__", json.dumps(OLD_TRACKS))
            .replace("__OLD_PATTERN__", json.dumps(OLD_TRACK_PATTERN))
            .replace("__OLD_PARAMETERS__", json.dumps(OLD_PARAMETERS)))


def write_js():
    write_if_different(JS_PATH, js_text())


if __name__ == "__main__":
    write_table()
    write_js()
    print("KillChordTable.g.cs and kill_oneshots.js written")
