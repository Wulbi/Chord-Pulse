using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The bed style's face (Docs/MusicVisualsPlan.md 2-0, 2-5): background palette, the boundary ring's shape and a
/// faint motif in the bands beside the arena.
/// <list type="bullet">
/// <item>synthpop: the plain neon line, horizontal grid lines in the side bands step down on every kick</item>
/// <item>latin: warm palette, the ring becomes 32 beads that swell on the son clave, sun rays turn on the clave</item>
/// <item>funk: purple/orange, the ring splits into 16 segments lit by the 16th hats, guitar chops flash it,
///       diagonal stripes slide every 16th</item>
/// <item>dreamy (breath): pastel, a soft second ring breathes once a bar, light motes rise slowly</item>
/// <item>rock: dark red, the ring becomes 8 heavy chunks that punch outwards on the snare (2 and 4) and thicken on the
///       kick; equaliser columns in the side bands jump with kick, snare and hats; a crash lights everything on the
///       phrase downbeat</item>
/// <item>lo-fi (breath): sepia, two thin record grooves outside the ring with a glint that turns once every two
///       bars; dust specks flicker on the 8th hats and a scratch line flashes now and then on the snare</item>
/// </list>
/// Fever (plan 2-8) takes the ring over with its rainbow, so the ring shapes step aside, and the style's motif goes
/// into a fever mode: synthpop's grid turns rainbow and steps a whole row per kick, latin's rays turn rainbow and confetti
/// falls on the clave, funk's stripes turn rainbow under sweeping mirror-ball spots, rock's columns become flames.
/// Styles cross-fade over the last beat before the heard phrase downbeat, using <see cref="SoundManager.UpcomingStyle"/>.
/// Runs after <see cref="MusicReactiveVisuals"/> so the shapes follow the ring's beat pulse in the same frame.
/// </summary>
[DefaultExecutionOrder(100), DisallowMultipleComponent]
public sealed class BedStyleVisuals : MonoBehaviour
{
    const int StyleCount = 6;
    const int MotifOrder = -5;
    const int RingOrder = -1;
    const float MotifAlpha = 0.13f;
    const int Beads = 32;
    const int Segments = 16;
    const int SegmentPoints = 6;
    const int GridLines = 7;
    const int Rays = 12;
    const int Stripes = 9;
    const int Motes = 16;
    const int RockChunks = 8;
    const int ChunkPoints = 8;
    const int EqColumns = 5;
    const int DustSpecks = 14;
    const int Scratches = 2;
    const int GroovePoints = 64;
    const int Confetti = 30;
    const int MirrorSpots = 12;
    const float ConfettiSeconds = 2.4f;
    const float FeverMotifCeiling = 0.25f;
    // Rock beat in beats of a bar (FMOD/Tools/pattern_drums.py rock_beat): kick 1, 3 and the and of 3, snare 2 and 4.
    static readonly float[] RockKicks = { 0f, 2f, 2.5f };
    // Son clave 3-2 over two bars, in beats (FMOD/Tools/bed_style.py CLAVE).
    static readonly float[] Clave = { 0f, 1.5f, 3f, 5f, 6f };

    // Palette each style leans the background towards, and how far.
    static readonly Color[] Palettes =
    {
        new Color(0.05f, 0.12f, 0.30f),  // synthpop: neon navy (the original look)
        new Color(0.30f, 0.14f, 0.06f),  // latin: terracotta
        new Color(0.22f, 0.08f, 0.28f),  // funk: purple
        new Color(0.20f, 0.24f, 0.34f),  // dreamy: pastel sky
        new Color(0.26f, 0.04f, 0.05f),  // rock: dark red
        new Color(0.22f, 0.15f, 0.09f),  // lo-fi: sepia
    };
    static readonly float[] PaletteAmount = { 0f, 0.35f, 0.35f, 0.3f, 0.38f, 0.32f };
    // How much of the plain boundary line stays visible under each style's own ring shape.
    static readonly float[] BaseLineAlpha = { 1f, 0.3f, 0.25f, 0.6f, 0.25f, 0.55f };

    static readonly Color GridColor = new Color(0.45f, 0.75f, 1f);
    static readonly Color BeadColor = new Color(1f, 0.76f, 0.5f);
    static readonly Color SunColor = new Color(1f, 0.7f, 0.4f);
    static readonly Color FunkPurple = new Color(0.68f, 0.45f, 1f);
    static readonly Color FunkOrange = new Color(1f, 0.6f, 0.3f);
    static readonly Color DreamColor = new Color(0.78f, 0.86f, 1f);
    static readonly Color RockRed = new Color(1f, 0.42f, 0.2f);   // ember orange: not the red enemies
    static readonly Color RockHot = new Color(1f, 0.88f, 0.72f);
    static readonly Color FlameTop = new Color(1f, 0.8f, 0.15f);
    static readonly Color LofiAmber = new Color(1f, 0.8f, 0.55f);
    static readonly Color LofiDust = new Color(1f, 0.93f, 0.82f);

    SoundManager _sound;
    ArenaStage _stage;
    Camera _camera;
    Material _material;
    Sprite _dot;
    Sprite _square;
    readonly float[] _weight = { 1f, 0f, 0f, 0f, 0f, 0f };

    // Rock: ring chunks (each its own child, so a punch only moves its transform) and equaliser columns.
    Transform _rockRoot;
    readonly List<LineRenderer> _chunks = new List<LineRenderer>();
    readonly Vector3[] _chunkDirection = new Vector3[RockChunks];
    readonly List<SpriteRenderer> _eq = new List<SpriteRenderer>();
    readonly float[] _eqLevel = new float[EqColumns * 2];
    bool _chunksShown, _eqShown;
    float _chunkGlow = -1f, _chunkAlpha = -1f;
    int _lastRockEighth = int.MinValue;
    // Lo-fi: record grooves (one gradient with two glints, turned by the root), dust specks and scratch lines.
    Transform _grooveRoot;
    readonly List<LineRenderer> _grooves = new List<LineRenderer>();
    readonly Gradient _grooveGradient = new Gradient();
    readonly GradientColorKey[] _grooveColors = new GradientColorKey[2];
    readonly GradientAlphaKey[] _grooveAlphas = new GradientAlphaKey[8];
    readonly List<SpriteRenderer> _dust = new List<SpriteRenderer>();
    readonly float[] _dustAge = new float[DustSpecks];
    readonly List<LineRenderer> _scratches = new List<LineRenderer>();
    readonly float[] _scratchAge = { 9f, 9f };
    bool _groovesShown, _dustShown;
    float _grooveAlpha = -1f;
    int _lastLofiEighth = int.MinValue;
    int _nextSpeck;
    // Fever modes: confetti (latin), mirror-ball spots (funk); the rainbow line colours are rewritten once a beat.
    readonly List<SpriteRenderer> _confetti = new List<SpriteRenderer>();
    readonly Vector3[] _confettiVelocity = new Vector3[Confetti];
    readonly float[] _confettiAge = new float[Confetti];
    readonly float[] _confettiSpin = new float[Confetti];
    readonly Color[] _confettiColor = new Color[Confetti];
    int _nextConfetti;
    readonly List<SpriteRenderer> _spots = new List<SpriteRenderer>();
    readonly float[] _spotSeed = new float[MirrorSpots];
    bool _confettiShown, _spotsShown;
    int _gridFeverKey = -1, _rayFeverKey = -1, _stripeFeverKey = -1;
    float _fever;

    readonly List<SpriteRenderer> _beads = new List<SpriteRenderer>();
    readonly List<LineRenderer> _segments = new List<LineRenderer>();
    LineRenderer _dreamRing;
    readonly List<LineRenderer> _grid = new List<LineRenderer>();
    readonly List<LineRenderer> _rays = new List<LineRenderer>();
    readonly List<LineRenderer> _stripes = new List<LineRenderer>();
    readonly List<SpriteRenderer> _motes = new List<SpriteRenderer>();
    readonly float[] _moteSeed = new float[Motes];
    float _gridOffset;
    float _sunAngle;
    int _lastKickBeat = -1;
    int _lastClave = -1;

    // Parents that move whole groups, so their line geometry is written only once.
    Transform _segmentRoot;
    Transform _gridRoot;
    Transform _rayRoot;
    float _gridSpacing;
    float _baseHalfWidth;
    float _baseHalfHeight;
    // Which groups are currently shown, and the last colour state written, to skip redundant writes.
    bool _beadsShown, _segmentsShown, _gridShown, _raysShown, _stripesShown, _motesShown;
    float _gridAlpha = -1f, _rayAlpha = -1f, _stripeAlpha = -1f;
    int _lastStripeStep = int.MinValue;
    float _lastDesaturate = -1f, _lastDim = -1f;
    bool _drainChanged;

    public void Init(Camera playCamera, ArenaStage stage, Material material)
    {
        _sound = SoundManager.Instance;
        _camera = playCamera;
        _stage = stage;
        _material = material;
        _dot = DotSprite.Create("Style Dot");
        // Measured before any fever zoom, so the motif layout stays fixed.
        _baseHalfHeight = playCamera.orthographicSize;
        _baseHalfWidth = _baseHalfHeight * playCamera.aspect;
        _segmentRoot = Root("Style Segments");
        _gridRoot = Root("Motif Grid");
        _rayRoot = Root("Motif Rays");

        for (int i = 0; i < Beads; i++)
            _beads.Add(MakeSprite("Style Bead", RingOrder));
        // Funk segments on a unit circle; the root is scaled to the ring radius every frame.
        const float gap = 0.25f;   // fraction of each segment left open
        float span = 2f * Mathf.PI / Segments;
        for (int k = 0; k < Segments; k++)
        {
            var seg = Line("Style Segment", SegmentPoints, RingOrder, _segmentRoot);
            float start = Mathf.PI * 0.5f - k * span - span * gap * 0.5f;
            for (int p = 0; p < SegmentPoints; p++)
            {
                float a = start - span * (1f - gap) * p / (SegmentPoints - 1);
                seg.SetPosition(p, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
            }
            seg.startWidth = seg.endWidth = 0.045f;
            _segments.Add(seg);
        }
        _dreamRing = Line("Style Dream Ring", 64, RingOrder);
        _dreamRing.loop = true;
        for (int i = 0; i < 64; i++)
        {
            float a = i * (2f * Mathf.PI / 64);
            _dreamRing.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
        }
        // Grid rows in both side bands, laid out once with a spare row above and below; scrolling moves the root.
        float inner = stage.BaseRadius + 0.4f;
        _gridSpacing = 2f * _baseHalfHeight / GridLines;
        for (int side = -1; side <= 1; side += 2)
            for (int row = -1; row <= GridLines; row++)
            {
                var line = Line("Motif Grid", 2, MotifOrder, _gridRoot);
                float y = _baseHalfHeight - row * _gridSpacing;
                line.SetPosition(0, new Vector3(side * inner, y, 0f));
                line.SetPosition(1, new Vector3(side * (_baseHalfWidth * 1.1f + 0.3f), y, 0f));
                line.startWidth = line.endWidth = 0.02f;
                _grid.Add(line);
            }
        // Sun rays from just outside the arena to beyond the corners; the root turns on the clave.
        float outer = Mathf.Sqrt(_baseHalfWidth * _baseHalfWidth + _baseHalfHeight * _baseHalfHeight) * 1.1f;
        for (int i = 0; i < Rays; i++)
        {
            var ray = Line("Motif Ray", 2, MotifOrder, _rayRoot);
            float a = i * (2f * Mathf.PI / Rays);
            var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            ray.SetPosition(0, dir * inner);
            ray.SetPosition(1, dir * outer);
            ray.startWidth = 0.05f;
            ray.endWidth = 0.6f;
            _rays.Add(ray);
        }
        for (int i = 0; i < Stripes * 2; i++)
        {
            var stripe = Line("Motif Stripe", 2, MotifOrder);
            stripe.startWidth = stripe.endWidth = 0.08f;
            _stripes.Add(stripe);
        }
        for (int i = 0; i < Motes; i++)
        {
            _motes.Add(MakeSprite("Motif Mote", MotifOrder));
            _moteSeed[i] = Random.value;
        }
        BuildRock();
        BuildLofi();
        BuildFever();
        ResetVisuals();
    }

    public void ResetVisuals()
    {
        for (int i = 0; i < StyleCount; i++)
            _weight[i] = i == SoundManager.StyleSynthpop ? 1f : 0f;
        _lastKickBeat = -1;
        _lastClave = -1;
        System.Array.Clear(_eqLevel, 0, _eqLevel.Length);
        for (int i = 0; i < DustSpecks; i++)
            _dustAge[i] = 9f;
        _scratchAge[0] = _scratchAge[1] = 9f;
        _lastRockEighth = _lastLofiEighth = int.MinValue;
        for (int i = 0; i < Confetti; i++)
            _confettiAge[i] = ConfettiSeconds;
        _gridFeverKey = _rayFeverKey = _stripeFeverKey = -1;
    }

    void BuildRock()
    {
        _rockRoot = Root("Style Rock Chunks");
        const float gap = 0.1f;   // fraction of each chunk left open
        float span = 2f * Mathf.PI / RockChunks;
        for (int k = 0; k < RockChunks; k++)
        {
            var chunk = Line("Style Rock Chunk", ChunkPoints, RingOrder, _rockRoot);
            float start = Mathf.PI * 0.5f - k * span - span * gap * 0.5f;
            for (int p = 0; p < ChunkPoints; p++)
            {
                float a = start - span * (1f - gap) * p / (ChunkPoints - 1);
                chunk.SetPosition(p, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
            }
            float mid = start - span * (1f - gap) * 0.5f;
            _chunkDirection[k] = new Vector3(Mathf.Cos(mid), Mathf.Sin(mid), 0f);
            chunk.startWidth = chunk.endWidth = 0.075f;
            _chunks.Add(chunk);
        }
        _square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0f), 4);
        _square.name = "Style Square";
        for (int i = 0; i < EqColumns * 2; i++)
        {
            var column = MakeSprite("Motif EQ Column", MotifOrder);
            column.sprite = _square;
            _eq.Add(column);
        }
    }

    void BuildFever()
    {
        for (int i = 0; i < Confetti; i++)
        {
            var piece = MakeSprite("Motif Confetti", MotifOrder + 1);
            piece.sprite = _square;
            _confetti.Add(piece);
            _confettiAge[i] = ConfettiSeconds;
        }
        for (int i = 0; i < MirrorSpots; i++)
        {
            _spots.Add(MakeSprite("Motif Mirror Spot", MotifOrder + 1));
            _spotSeed[i] = (i + Random.value * 0.6f) / MirrorSpots;
        }
    }

    void BuildLofi()
    {
        _grooveRoot = Root("Style Lofi Grooves");
        for (int g = 0; g < 2; g++)
        {
            var groove = Line("Style Lofi Groove", GroovePoints, RingOrder, _grooveRoot);
            groove.loop = true;
            for (int i = 0; i < GroovePoints; i++)
            {
                float a = i * (2f * Mathf.PI / GroovePoints);
                groove.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
            }
            float scale = g == 0 ? 1.045f : 1.085f;
            groove.transform.localScale = new Vector3(scale, scale, 1f);
            groove.startWidth = groove.endWidth = g == 0 ? 0.018f : 0.012f;
            _grooves.Add(groove);
        }
        for (int i = 0; i < DustSpecks; i++)
            _dust.Add(MakeSprite("Motif Dust", MotifOrder));
        for (int i = 0; i < Scratches; i++)
        {
            var scratch = Line("Motif Scratch", 2, MotifOrder);
            scratch.startWidth = scratch.endWidth = 0.025f;
            _scratches.Add(scratch);
        }
    }

    void Update()
    {
        using var profile = VisualProfiler.StyleUpdate.Auto();
        if (_sound == null || _stage == null)
            return;
        UpdateWeights();

        // Background palette: weighted blend of the styles' palettes.
        Color tint = Color.black;
        float amount = 0f;
        float lineAlpha = 0f;
        for (int i = 0; i < StyleCount; i++)
        {
            tint += Palettes[i] * (_weight[i] * PaletteAmount[i]);
            amount += _weight[i] * PaletteAmount[i];
            lineAlpha += _weight[i] * BaseLineAlpha[i];
        }
        // Fever (last frame's weight): the rainbow ring takes over from the style's ring shape, and the hue-turning
        // fever background over the style palette.
        float fever = _stage.Fever;
        if (amount > 0.0001f)
        {
            _stage.BackgroundTint = tint / amount;
            _stage.BackgroundTintAmount = amount * (1f - 0.6f * fever);
        }
        _stage.RingAlpha *= Mathf.Lerp(lineAlpha, 1f, fever);
    }

    // Any style the visuals do not know yet falls back to synthpop's plain line.
    static int VisualStyle(int style) => style >= 0 && style < StyleCount ? style : SoundManager.StyleSynthpop;

    void UpdateWeights()
    {
        int target = VisualStyle(_sound.HeardStyle);
        double beat = _sound.BeatPosition;
        if (beat >= 0)
        {
            // Start blending into the next phrase's style one beat before its downbeat.
            double phraseStartBeat = (_sound.NextPhraseStep - SoundManager.StepsPerPhrase) / (double)SoundManager.StepsPerBeat;
            float beatsPerPhrase = SoundManager.StepsPerPhrase / (float)SoundManager.StepsPerBeat;
            int upcoming = VisualStyle(_sound.UpcomingStyle);
            if (beat - phraseStartBeat >= beatsPerPhrase - 1f)
                target = upcoming;
        }
        float step = Time.deltaTime / Mathf.Max(0.05f, (float)_sound.BeatSeconds);
        for (int i = 0; i < StyleCount; i++)
            _weight[i] = Mathf.MoveTowards(_weight[i], i == target ? 1f : 0f, step);
    }

    void LateUpdate()
    {
        using var profile = VisualProfiler.StyleLate.Auto();
        if (_sound == null || _stage == null)
            return;
        double beat = Mathf.Max(0f, (float)_sound.BeatPosition);
        bool running = _sound.BeatPosition >= 0;
        // Guests take the foreground: the motif steps back while one plays (plan 3-4), less as the guest fades out after
        // a combo break (not in fever: fever's guest does not fade).
        float guest = _sound.FeverActive ? 1f : _sound.GuestPresence;
        float motif = MotifAlpha * (_sound.FeatureSounding ? 1f - 0.5f * guest : 1f);
        // Danger drains colour: cached line colours must be rewritten only when the drain moves.
        _drainChanged = Mathf.Abs(_stage.AppliedDesaturate - _lastDesaturate) > 0.01f || Mathf.Abs(_stage.AppliedDim - _lastDim) > 0.01f;
        if (_drainChanged)
        {
            _lastDesaturate = _stage.AppliedDesaturate;
            _lastDim = _stage.AppliedDim;
        }

        // Fever: ring shapes give way to the rainbow ring, motifs come forward (still under the fever guest).
        _fever = _stage.Fever;
        float shape = 1f - _fever;
        if (_fever > 0f)
            motif = Mathf.Max(motif, Mathf.Min(FeverMotifCeiling, motif * (1f + 2.5f * _fever)));
        else
            _gridFeverKey = _rayFeverKey = _stripeFeverKey = -1;   // the next fever rewrites its rainbow

        DrawBeads(_weight[SoundManager.StyleLatin] * shape, beat, running);
        DrawSegments(_weight[SoundManager.StyleFunk] * shape, beat, running);
        DrawDreamRing(_weight[SoundManager.StyleDreamy] * shape, beat);
        DrawGrid(_weight[SoundManager.StyleSynthpop] * motif, running);
        DrawRays(_weight[SoundManager.StyleLatin] * motif, beat, running);
        DrawStripes(_weight[SoundManager.StyleFunk] * motif, beat);
        DrawMotes(_weight[SoundManager.StyleDreamy] * motif * 1.5f);
        DrawRockChunks(_weight[SoundManager.StyleRock] * shape, beat, running);
        DrawEqualiser(_weight[SoundManager.StyleRock] * motif * 1.2f, beat, running);
        DrawGrooves(_weight[SoundManager.StyleLofi] * shape, beat);
        DrawConfetti(_weight[SoundManager.StyleLatin] * _fever);
        DrawMirrorSpots(_weight[SoundManager.StyleFunk] * _fever * Mathf.Max(motif, MotifAlpha) * 4f, beat);
        DrawDust(_weight[SoundManager.StyleLofi] * motif * 2f, beat, running);
    }

    // Beats since the last of these hits in the bar (99 if none yet).
    static float SinceHit(float inBar, float[] hits)
    {
        for (int i = hits.Length - 1; i >= 0; i--)
            if (inBar >= hits[i])
                return inBar - hits[i];
        return 99f;
    }

    // Beats since the snare on 2 or 4 (99 if none yet in this bar).
    static float SinceSnare(float inBar) => inBar >= 3f ? inBar - 3f : inBar >= 1f ? inBar - 1f : 99f;

    // Beats into the heard phrase (for the phrase-opening crash).
    float PhraseBeat(double beat)
    {
        double phraseStartBeat = (_sound.NextPhraseStep - SoundManager.StepsPerPhrase) / (double)SoundManager.StepsPerBeat;
        return (float)(beat - phraseStartBeat);
    }

    // ---- Ring shapes ----
    // Performance: line geometry is written once in Init and moved with a parent transform (scale / rotation /
    // offset), colours are written only when they change, and a hidden group is skipped after hiding it once.
    // Every LineRenderer property write rebuilds that line's mesh, which showed up as frame spikes.

    void DrawBeads(float weight, double beat, bool running)
    {
        if (!SetGroup(_beads, ref _beadsShown, weight > 0.01f))
            return;
        float claveAge = 99f;
        int claveIndex = -1;
        if (running)
        {
            float inTwoBars = (float)(beat % 8.0);
            for (int i = Clave.Length - 1; i >= 0; i--)
                if (inTwoBars >= Clave[i])
                {
                    claveIndex = i;
                    claveAge = inTwoBars - Clave[i];
                    break;
                }
        }
        float radius = _stage.RingRadius;
        for (int i = 0; i < Beads; i++)
        {
            var bead = _beads[i];
            float a = Mathf.PI * 0.5f - i * (2f * Mathf.PI / Beads);
            // Each clave hit swells the beads around its own fifth of the circle.
            float swell = 0f;
            if (claveIndex >= 0)
            {
                float centre = claveIndex * (Beads / (float)Clave.Length);
                float d = Mathf.Abs(Mathf.DeltaAngle(i * 360f / Beads, centre * 360f / Beads)) / (360f / Beads);
                swell = Mathf.Exp(-6f * claveAge) * Mathf.Clamp01(1f - d / 3f);
            }
            bead.transform.localPosition = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
            bead.transform.localScale = Vector3.one * (0.11f + 0.05f * _stage.BeatImpact + 0.12f * swell);
            var c = _stage.Drain(Color.Lerp(BeadColor, Color.white, swell * 0.5f));
            c.a = weight * (0.75f + 0.25f * swell);
            bead.color = c;
        }
    }

    void DrawSegments(float weight, double beat, bool running)
    {
        if (!SetGroup(_segments, ref _segmentsShown, weight > 0.01f))
            return;
        float inBar = (float)(beat % SoundManager.BeatsPerBar);
        int lit = Mathf.FloorToInt(inBar * 4f) % Segments;
        float litAge = inBar * 4f - Mathf.Floor(inBar * 4f);
        // Clean guitar chops on beats 2 and 4 from Intensity 2 (bed_style.py funk), as much as that layer (ladder rung 2)
        // is heard: a combo break fades them on the sound's curve (fever has its own arrangement: not scaled).
        float chop = 0f;
        if (running && _sound.ArrangementIntensity >= 2)
        {
            int beatInBar = Mathf.FloorToInt(inBar);
            if (beatInBar % 2 == 1)
                chop = Mathf.Exp(-10f * (inBar - beatInBar)) * (_sound.FeverActive ? 1f : _sound.LayerPresence(2));
        }
        // The segments sit on a unit circle; the root follows the ring's pulse.
        float radius = _stage.RingRadius;
        _segmentRoot.localScale = new Vector3(radius, radius, 1f);
        for (int k = 0; k < Segments; k++)
        {
            // Quantised so a segment is only rebuilt when its look really changes.
            float glow = Mathf.Round(Mathf.Max(k == lit ? 1f - litAge : 0f, chop) * 12f) / 12f;
            var c = _stage.Drain(Color.Lerp(FunkPurple, FunkOrange, glow));
            c.a = Mathf.Round(weight * (0.55f + 0.45f * glow) * 40f) / 40f;
            var seg = _segments[k];
            if (seg.startColor != c)
            {
                seg.startColor = seg.endColor = c;
                seg.startWidth = seg.endWidth = 0.045f + 0.02f * glow;
            }
        }
    }

    void DrawDreamRing(float weight, double beat)
    {
        bool on = weight > 0.01f;
        if (_dreamRing.gameObject.activeSelf != on)
            _dreamRing.gameObject.SetActive(on);
        if (!on)
            return;
        // One slow breath per bar, like the choir chords.
        float breath = 0.5f - 0.5f * Mathf.Cos((float)(beat % SoundManager.BeatsPerBar) / SoundManager.BeatsPerBar * 2f * Mathf.PI);
        float r = _stage.RingRadius * (1.06f + 0.02f * breath);
        _dreamRing.transform.localScale = new Vector3(r, r, 1f);
        _dreamRing.startWidth = _dreamRing.endWidth = 0.07f + 0.04f * breath;
        var c = _stage.Drain(DreamColor);
        c.a = weight * (0.15f + 0.15f * breath);
        _dreamRing.startColor = _dreamRing.endColor = c;
    }

    // ---- Motifs in the bands beside the arena ----

    float BandInner => _stage.BaseRadius + 0.4f;
    bool HasBands => _baseHalfWidth > BandInner + 0.3f;

    void DrawGrid(float alpha, bool running)
    {
        // Each kick moves the lines one half-spacing down, eased, so the grid seems to come towards you.
        int beat = _sound.CurrentBeat;
        if (running && beat != _lastKickBeat && _sound.KickOn(beat))
        {
            _lastKickBeat = beat;
            // Fever: a whole row per kick, twice the usual rush.
            _gridOffset += 0.5f + 0.5f * _fever;
        }
        if (!SetGroup(_grid, ref _gridShown, alpha > 0.002f && HasBands))
            return;
        // Rows are laid out once (one spare row); scrolling just moves the root by less than one spacing.
        float shown = Mathf.Repeat(_gridOffset - 0.5f * _stage.BeatImpact, 1f);
        _gridRoot.localPosition = new Vector3(0f, -shown * _gridSpacing, 0f);
        if (_fever > 0.01f)
            SetRainbow(_grid, GridLines + 2, GridColor, alpha * 0.7f, ref _gridFeverKey, ref _gridAlpha);
        else
            SetColors(_grid, GridColor, alpha * 0.7f, ref _gridAlpha);
    }

    void DrawRays(float alpha, double beat, bool running)
    {
        if (running)
        {
            int clave = -1;
            float inTwoBars = (float)(beat % 8.0);
            for (int i = Clave.Length - 1; i >= 0; i--)
                if (inTwoBars >= Clave[i]) { clave = i; break; }
            if (clave != _lastClave)
            {
                _lastClave = clave;
                _sunAngle += 360f / Rays / 2f * (1f + _fever);   // half a ray per clave hit (fever: a whole one)
                if (_fever > 0.5f && _weight[SoundManager.StyleLatin] > 0.5f)
                    DropConfetti(5);
            }
        }
        if (!SetGroup(_rays, ref _raysShown, alpha > 0.002f))
            return;
        _rayRoot.localRotation = Quaternion.Euler(0f, 0f, _sunAngle);
        if (_fever > 0.01f)
        {
            SetRainbow(_rays, Rays, SunColor, alpha, ref _rayFeverKey, ref _rayAlpha, fadeTips: true);
            return;
        }
        // Rays fade towards their tips, so only the start colour carries the alpha.
        float a = Mathf.Round(alpha * 400f) / 400f;
        if (Mathf.Abs(a - _rayAlpha) < 0.0001f && !_drainChanged)
            return;
        _rayAlpha = a;
        var c = _stage.Drain(SunColor);
        c.a = a;
        var tip = c;
        tip.a = 0f;
        foreach (var ray in _rays)
        {
            ray.startColor = c;
            ray.endColor = tip;
        }
    }

    void DrawStripes(float alpha, double beat)
    {
        if (!SetGroup(_stripes, ref _stripesShown, alpha > 0.002f && HasBands))
            return;
        float band = _baseHalfWidth - BandInner;
        float spacing = band / Stripes * 2f;
        int sixteenth = Mathf.FloorToInt((float)(beat * 4.0));
        // Positions change only on a 16th, so rebuild the lines then and not every frame.
        if (sixteenth != _lastStripeStep)
        {
            _lastStripeStep = sixteenth;
            float slide = sixteenth * spacing * 0.25f;
            float h = _baseHalfHeight * 1.1f + 0.5f;
            for (int i = 0; i < _stripes.Count; i++)
            {
                int side = i < Stripes ? -1 : 1;
                int k = i % Stripes;
                float x = BandInner + Mathf.Repeat(k * spacing + slide, band + spacing) - spacing * 0.5f;
                _stripes[i].SetPosition(0, new Vector3(side * Mathf.Max(BandInner, x - 0.8f), -h, 0f));
                _stripes[i].SetPosition(1, new Vector3(side * Mathf.Max(BandInner, x + 0.8f), h, 0f));
            }
        }
        if (_fever > 0.01f)
        {
            SetRainbow(_stripes, Stripes, FunkPurple, alpha * 0.7f, ref _stripeFeverKey, ref _stripeAlpha);   // thick lines: softer
            return;
        }
        float a = Mathf.Round(alpha * 400f) / 400f;
        if (Mathf.Abs(a - _stripeAlpha) < 0.0001f && !_drainChanged)
            return;
        _stripeAlpha = a;
        for (int i = 0; i < _stripes.Count; i++)
        {
            var c = _stage.Drain((i % Stripes) % 2 == 0 ? FunkPurple : FunkOrange);
            c.a = a;
            _stripes[i].startColor = _stripes[i].endColor = c;
        }
    }

    void DrawMotes(float alpha)
    {
        if (!SetGroup(_motes, ref _motesShown, alpha > 0.002f && HasBands))
            return;
        float band = _baseHalfWidth - BandInner;
        float t = Time.time * 0.08f;
        for (int i = 0; i < Motes; i++)
        {
            var mote = _motes[i];
            float seed = _moteSeed[i];
            int side = i % 2 == 0 ? -1 : 1;
            float rise = Mathf.Repeat(seed + t * (0.6f + seed * 0.5f), 1f);
            float x = side * (BandInner + band * Mathf.Repeat(seed * 7.3f + Mathf.Sin(t * 3f + seed * 10f) * 0.05f, 1f));
            mote.transform.localPosition = new Vector3(x, Mathf.Lerp(-_baseHalfHeight, _baseHalfHeight, rise), 0f);
            mote.transform.localScale = Vector3.one * (0.12f + 0.1f * seed);
            var c = _stage.Drain(DreamColor);
            c.a = alpha * Mathf.Sin(rise * Mathf.PI) * 3f;
            mote.color = c;
        }
    }

    // ---- Rock ----

    void DrawRockChunks(float weight, double beat, bool running)
    {
        if (!SetGroup(_chunks, ref _chunksShown, weight > 0.01f))
            return;
        float inBar = (float)(beat % SoundManager.BeatsPerBar);
        float kick = running ? Mathf.Exp(-10f * SinceHit(inBar, RockKicks)) : 0f;
        float snare = running ? Mathf.Exp(-12f * SinceSnare(inBar)) : 0f;
        float phrase = PhraseBeat(beat);
        float crash = running && phrase >= 0f && phrase < 2f ? 1f - phrase / 2f : 0f;
        float radius = _stage.RingRadius;
        _rockRoot.localScale = new Vector3(radius, radius, 1f);
        // The snare punches every chunk outwards (the chunks sit on a unit circle under the scaled root).
        float push = 0.09f * snare / Mathf.Max(0.5f, radius);
        for (int k = 0; k < RockChunks; k++)
            _chunks[k].transform.localPosition = _chunkDirection[k] * push;
        // Colour and width only when their quantised look changes (each write rebuilds the line).
        float glow = Mathf.Round(Mathf.Max(snare, Mathf.Max(0.6f * kick, crash)) * 12f) / 12f;
        float alpha = Mathf.Round(weight * 40f) / 40f;
        if (Mathf.Abs(glow - _chunkGlow) < 0.0001f && Mathf.Abs(alpha - _chunkAlpha) < 0.0001f && !_drainChanged)
            return;
        _chunkGlow = glow;
        _chunkAlpha = alpha;
        var c = _stage.Drain(Color.Lerp(RockRed, RockHot, glow));
        c.a = alpha * (0.6f + 0.4f * glow);
        foreach (var chunk in _chunks)
        {
            chunk.startColor = chunk.endColor = c;
            chunk.startWidth = chunk.endWidth = 0.07f + 0.045f * glow;
        }
    }

    void DrawEqualiser(float alpha, double beat, bool running)
    {
        float fall = Time.deltaTime * 2.2f;
        for (int i = 0; i < _eqLevel.Length; i++)
            _eqLevel[i] = Mathf.Max(0f, _eqLevel[i] - fall);
        if (running)
        {
            int eighth = Mathf.FloorToInt((float)(beat * 2.0));
            if (eighth != _lastRockEighth)
            {
                _lastRockEighth = eighth;
                int inBar = ((eighth % 8) + 8) % 8;
                bool kick = inBar == 0 || inBar == 4 || inBar == 5;
                bool snare = inBar == 2 || inBar == 6;
                float phrase = PhraseBeat(beat);
                bool crash = phrase >= 0f && phrase < 0.5f;
                for (int i = 0; i < _eqLevel.Length; i++)
                {
                    // Column 0 is next to the arena (lows: the kick), the outer ones are the highs (hats).
                    int column = i % EqColumns;
                    float hit = column >= EqColumns - 2 ? Random.Range(0.25f, 0.45f) : 0f;
                    if (kick && column <= 2)
                        hit = Mathf.Max(hit, column == 2 ? Random.Range(0.35f, 0.5f) : Random.Range(0.65f, 1f));
                    if (snare)
                        hit = Mathf.Max(hit, Random.Range(0.45f, 0.85f) + 0.25f * _fever);
                    if (crash)
                        hit = 1f;
                    // Fever: flames, everything leaps higher.
                    hit = Mathf.Min(1f, hit * (1f + 0.4f * _fever));
                    _eqLevel[i] = Mathf.Max(_eqLevel[i], hit);
                }
            }
        }
        if (!SetGroup(_eq, ref _eqShown, alpha > 0.002f && HasBands))
            return;
        float spacing = (_baseHalfWidth - BandInner) / EqColumns;
        float maxHeight = _baseHalfHeight * (1.1f + 0.5f * _fever);
        var low = _stage.Drain(RockRed);
        var high = _stage.Drain(Color.Lerp(RockHot, FlameTop, _fever));
        for (int i = 0; i < _eq.Count; i++)
        {
            int side = i < EqColumns ? -1 : 1;
            int column = i % EqColumns;
            float level = _eqLevel[i];
            // Flames flicker.
            if (_fever > 0f)
                level *= 1f + 0.08f * _fever * Mathf.Sin(Time.time * 37f + i * 1.7f);
            var tr = _eq[i].transform;
            tr.localPosition = new Vector3(side * (BandInner + (column + 0.5f) * spacing), -_baseHalfHeight, 0f);
            tr.localScale = new Vector3(spacing * 0.55f, Mathf.Max(0.03f, level * maxHeight), 1f);
            var c = Color.Lerp(low, high, level * (0.5f + 0.5f * _fever));
            c.a = Mathf.Min(1f, alpha * (0.6f + 0.4f * level) * (1f + 0.8f * _fever));
            _eq[i].color = c;
        }
    }

    // ---- Lo-fi ----

    void DrawGrooves(float weight, double beat)
    {
        if (!SetGroup(_grooves, ref _groovesShown, weight > 0.01f))
            return;
        float radius = _stage.RingRadius;
        _grooveRoot.localScale = new Vector3(radius, radius, 1f);
        // Like a record turning: the glints go round once every two bars.
        _grooveRoot.localRotation = Quaternion.Euler(0f, 0f, -(float)(beat / 8.0 % 1.0) * 360f);
        float a = Mathf.Round(weight * 40f) / 40f;
        if (Mathf.Abs(a - _grooveAlpha) < 0.0001f && !_drainChanged)
            return;
        _grooveAlpha = a;
        var c = _stage.Drain(LofiAmber);
        _grooveColors[0] = new GradientColorKey(c, 0f);
        _grooveColors[1] = new GradientColorKey(c, 1f);
        float dim = 0.18f * a, glint = 0.95f * a;
        _grooveAlphas[0] = new GradientAlphaKey(dim, 0f);
        _grooveAlphas[1] = new GradientAlphaKey(dim, 0.1f);
        _grooveAlphas[2] = new GradientAlphaKey(glint, 0.15f);
        _grooveAlphas[3] = new GradientAlphaKey(dim, 0.2f);
        _grooveAlphas[4] = new GradientAlphaKey(dim, 0.6f);
        _grooveAlphas[5] = new GradientAlphaKey(glint * 0.7f, 0.65f);
        _grooveAlphas[6] = new GradientAlphaKey(dim, 0.7f);
        _grooveAlphas[7] = new GradientAlphaKey(dim, 1f);
        _grooveGradient.SetKeys(_grooveColors, _grooveAlphas);
        foreach (var groove in _grooves)
            groove.colorGradient = _grooveGradient;
    }

    const float ScratchSeconds = 0.14f;

    void DrawDust(float alpha, double beat, bool running)
    {
        float dt = Time.deltaTime;
        for (int i = 0; i < DustSpecks; i++)
            _dustAge[i] += dt;
        for (int i = 0; i < Scratches; i++)
            _scratchAge[i] += dt;
        bool visible = alpha > 0.002f && HasBands;
        float band = _baseHalfWidth - BandInner;
        if (running && visible)
        {
            // New specks on every 8th hat; a scratch line now and then on the snare.
            int eighth = Mathf.FloorToInt((float)(beat * 2.0));
            if (eighth != _lastLofiEighth)
            {
                _lastLofiEighth = eighth;
                for (int n = 0; n < 2; n++)
                {
                    int k = _nextSpeck;
                    _nextSpeck = (k + 1) % DustSpecks;
                    _dustAge[k] = 0f;
                    float side = Random.value < 0.5f ? -1f : 1f;
                    var tr = _dust[k].transform;
                    tr.localPosition = new Vector3(side * (BandInner + band * Random.value),
                        Random.Range(-_baseHalfHeight, _baseHalfHeight), 0f);
                    tr.localScale = Vector3.one * Random.Range(0.05f, 0.11f);
                }
                int inBar = ((eighth % 8) + 8) % 8;
                if ((inBar == 2 || inBar == 6) && Random.value < 0.35f)
                {
                    int k = _scratchAge[0] >= ScratchSeconds ? 0 : 1;
                    _scratchAge[k] = 0f;
                    float side = Random.value < 0.5f ? -1f : 1f;
                    float x = side * (BandInner + band * Random.value);
                    float y = Random.Range(-_baseHalfHeight, _baseHalfHeight * 0.3f);
                    float length = _baseHalfHeight * Random.Range(0.4f, 1f);
                    _scratches[k].SetPosition(0, new Vector3(x, y, 0f));
                    _scratches[k].SetPosition(1, new Vector3(x + Random.Range(-0.05f, 0.05f), y + length, 0f));
                }
            }
        }
        for (int i = 0; i < Scratches; i++)
        {
            var scratch = _scratches[i];
            bool on = visible && _scratchAge[i] < ScratchSeconds;
            if (scratch.gameObject.activeSelf != on)
                scratch.gameObject.SetActive(on);
            if (!on)
                continue;
            var c = _stage.Drain(LofiDust);
            c.a = Mathf.Min(1f, alpha * 2.5f) * (1f - _scratchAge[i] / ScratchSeconds);
            scratch.startColor = scratch.endColor = c;
        }
        if (!SetGroup(_dust, ref _dustShown, visible))
            return;
        var dust = _stage.Drain(LofiDust);
        for (int i = 0; i < DustSpecks; i++)
        {
            var c = dust;
            c.a = Mathf.Min(1f, alpha * 3f) * Mathf.Exp(-4f * _dustAge[i]);
            _dust[i].color = c;
        }
    }

    // ---- Fever modes ----

    /// <summary>
    /// Fever colours for a group of lines: each line its own hue (index within its side), the wheel turned one step a
    /// beat. Written only when the beat, the quantised alpha or the drain changes; the flat colour path is told to
    /// rewrite (lastAlpha reset) so leaving fever restores it.
    /// </summary>
    void SetRainbow(List<LineRenderer> lines, int perSide, Color baseColor, float alpha, ref int lastKey, ref float lastAlpha,
        bool fadeTips = false)
    {
        float a = Mathf.Round(alpha * 400f) / 400f;
        float f = Mathf.Round(_fever * 20f) / 20f;
        int key = Mathf.FloorToInt(_stage.FeverBeat) * 100000 + Mathf.RoundToInt(a * 400f) * 100 + Mathf.RoundToInt(f * 20f);
        lastAlpha = -1f;
        if (key == lastKey && !_drainChanged)
            return;
        lastKey = key;
        for (int i = 0; i < lines.Count; i++)
        {
            float hue = Mathf.Repeat((i % perSide) / (float)perSide + _stage.FeverHue, 1f);
            var c = _stage.Drain(Color.Lerp(baseColor, Color.HSVToRGB(hue, 0.7f, 1f), f));
            c.a = a;
            var end = c;
            if (fadeTips)
                end.a = 0f;
            lines[i].startColor = c;
            lines[i].endColor = end;
        }
    }

    // Latin fever: a few pieces of confetti fall into the side bands on every clave hit.
    void DropConfetti(int count)
    {
        if (!HasBands)
            return;
        float band = _baseHalfWidth - BandInner;
        for (int n = 0; n < count; n++)
        {
            int i = _nextConfetti;
            _nextConfetti = (i + 1) % Confetti;
            _confettiAge[i] = 0f;
            float side = Random.value < 0.5f ? -1f : 1f;
            var tr = _confetti[i].transform;
            tr.localPosition = new Vector3(side * (BandInner + band * Random.value), _baseHalfHeight + Random.Range(0.1f, 0.6f), 0f);
            tr.localScale = new Vector3(0.14f, 0.08f, 1f);
            tr.localRotation = Quaternion.Euler(0f, 0f, Random.value * 360f);
            _confettiVelocity[i] = new Vector3(Random.Range(-0.3f, 0.3f), -Random.Range(1.6f, 2.6f), 0f);
            _confettiSpin[i] = Random.Range(-400f, 400f);
            _confettiColor[i] = Color.HSVToRGB(Random.value, 0.65f, 1f);
        }
    }

    void DrawConfetti(float weight)
    {
        bool any = false;
        for (int i = 0; i < Confetti; i++)
            any |= _confettiAge[i] < ConfettiSeconds;
        if (!SetGroup(_confetti, ref _confettiShown, any && weight > 0.01f))
            return;
        float dt = Time.deltaTime;
        for (int i = 0; i < Confetti; i++)
        {
            var piece = _confetti[i];
            if (_confettiAge[i] >= ConfettiSeconds)
            {
                if (piece.color.a > 0f)
                    piece.color = Color.clear;
                continue;
            }
            _confettiAge[i] += dt;
            float t = _confettiAge[i] / ConfettiSeconds;
            var tr = piece.transform;
            // Flutters: sideways wobble while it falls, flipping (thin and wide) as it spins.
            var v = _confettiVelocity[i];
            tr.localPosition += new Vector3(v.x + 0.6f * Mathf.Sin(_confettiAge[i] * 6f + i), v.y, 0f) * dt;
            tr.localRotation *= Quaternion.Euler(0f, 0f, _confettiSpin[i] * dt);
            tr.localScale = new Vector3(0.14f, 0.08f * Mathf.Abs(Mathf.Cos(_confettiAge[i] * 9f + i)) + 0.02f, 1f);
            var c = _stage.Drain(_confettiColor[i]);
            c.a = 0.85f * weight * (1f - t * t);
            piece.color = c;
        }
    }

    // Funk fever: mirror-ball spots sweep through the side bands, outwards, two passes a bar.
    void DrawMirrorSpots(float alpha, double beat)
    {
        if (!SetGroup(_spots, ref _spotsShown, alpha > 0.005f && HasBands))
            return;
        float band = _baseHalfWidth - BandInner;
        float sweep = (float)(beat % SoundManager.BeatsPerBar) / SoundManager.BeatsPerBar * 2f;
        for (int i = 0; i < MirrorSpots; i++)
        {
            float seed = _spotSeed[i];
            float side = i % 2 == 0 ? -1f : 1f;
            float along = Mathf.Repeat(seed * 3.7f + sweep * (0.8f + 0.4f * seed), 1f);
            float y = Mathf.Lerp(-_baseHalfHeight * 0.9f, _baseHalfHeight * 0.9f, Mathf.Repeat(seed * 7.1f, 1f));
            var tr = _spots[i].transform;
            tr.localPosition = new Vector3(side * (BandInner + band * along), y, 0f);
            tr.localScale = Vector3.one * (0.24f + 0.12f * seed);
            float hue = Mathf.Repeat(seed + _stage.FeverHue, 1f);
            var c = _stage.Drain(Color.Lerp(Color.white, Color.HSVToRGB(hue, 0.6f, 1f), 0.35f));
            c.a = Mathf.Min(1f, alpha * 1.3f) * Mathf.Sin(along * Mathf.PI);
            _spots[i].color = c;
        }
    }

    /// <summary>Shows or hides a whole group, touching GameObjects only when the state flips.</summary>
    static bool SetGroup<T>(List<T> items, ref bool shown, bool on) where T : Component
    {
        if (on != shown)
        {
            shown = on;
            foreach (var item in items)
                item.gameObject.SetActive(on);
        }
        return on;
    }

    /// <summary>Writes one flat colour to a group of lines, only when its (quantised) alpha or the drain changed.</summary>
    void SetColors(List<LineRenderer> lines, Color color, float alpha, ref float lastAlpha)
    {
        float a = Mathf.Round(alpha * 400f) / 400f;
        if (Mathf.Abs(a - lastAlpha) < 0.0001f && !_drainChanged)
            return;
        lastAlpha = a;
        var c = _stage.Drain(color);
        c.a = a;
        foreach (var line in lines)
            line.startColor = line.endColor = c;
    }

    // ---- Helpers ----

    Transform Root(string objectName)
    {
        var root = new GameObject(objectName).transform;
        root.SetParent(transform, false);
        return root;
    }

    LineRenderer Line(string objectName, int points, int order, Transform parent = null)
    {
        var line = new GameObject(objectName).AddComponent<LineRenderer>();
        line.transform.SetParent(parent != null ? parent : transform, false);
        line.useWorldSpace = false;
        line.positionCount = points;
        line.sharedMaterial = _material;
        line.sortingOrder = order;
        line.numCapVertices = 2;
        line.gameObject.SetActive(false);
        return line;
    }

    SpriteRenderer MakeSprite(string objectName, int order)
    {
        var sprite = new GameObject(objectName).AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(transform, false);
        sprite.sprite = _dot;
        sprite.sortingOrder = order;
        sprite.gameObject.SetActive(false);
        return sprite;
    }

    void OnDestroy()
    {
        DotSprite.Destroy(_dot);
        if (_square != null)
            Destroy(_square);
    }
}
