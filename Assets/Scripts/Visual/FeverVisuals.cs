using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fever's own effects that are not the ring or the background (Docs/MusicVisualsPlan.md 2-8):
/// <list type="bullet">
/// <item>kick waves: on every fever kick a thin ring leaves the boundary and spreads to the screen edges, in this
///       beat's hue, never inside the arena; they thin out over the outro bar</item>
/// <item>kill sparks: an enemy a fever pulse killed bursts into sparks of its colour when its kill chord sounds;
///       many kills at once give smaller bursts</item>
/// </list>
/// The rainbow ring, the hue turn of the background and the countdown belong to <see cref="MusicReactiveVisuals"/>;
/// this reads the fever state it publishes on <see cref="ArenaStage"/>. Runs after it, like the other overlays.
/// </summary>
[DefaultExecutionOrder(100), DisallowMultipleComponent]
public sealed class FeverVisuals : MonoBehaviour
{
    const int Waves = 5;
    const int WavePoints = 72;
    const float WaveSeconds = 0.9f;
    const float WaveAlpha = 0.55f;
    const int WaveOrder = -3;   // above the style motifs, below the ring shapes
    const int SparkOrder = 15;  // above enemies, below the MISS pop-ups
    const float SparkSeconds = 0.5f;
    const int SparksPerBurst = 10;
    const int SparksWhenBusy = 5;
    const int BusyBursts = 6;   // more bursts than this inside SparkSeconds: the next ones come out smaller

    sealed class Spark
    {
        public SpriteRenderer Renderer;
        public Vector3 Velocity;
        public Color Color;
        public float Size;
        public float Age;
        public bool Active;
    }

    SoundManager _sound;
    ArenaStage _stage;
    Material _material;
    Sprite _dot;
    float _outerRadius;

    readonly LineRenderer[] _waves = new LineRenderer[Waves];
    readonly float[] _waveAge = new float[Waves];
    readonly float[] _waveStrength = new float[Waves];
    readonly Color[] _waveColor = new Color[Waves];
    int _nextWave;
    int _lastKickBeat = -1;

    readonly List<Spark> _sparks = new List<Spark>();
    readonly float[] _burstTimes = new float[BusyBursts];
    int _nextBurst;

    public void Init(Camera playCamera, ArenaStage stage, Material material)
    {
        _sound = SoundManager.Instance;
        _stage = stage;
        _material = material;
        _dot = DotSprite.Create("Fever Spark");
        float h = playCamera.orthographicSize;
        float w = h * playCamera.aspect;
        _outerRadius = Mathf.Sqrt(w * w + h * h) * 1.05f;
        for (int i = 0; i < Waves; i++)
            _waves[i] = MakeWave();
        for (int i = 0; i < SparksPerBurst * BusyBursts; i++)
            Hide(MakeSpark());
        ResetVisuals();
    }

    public void ResetVisuals()
    {
        for (int i = 0; i < Waves; i++)
        {
            _waveAge[i] = -1f;
            _waves[i].gameObject.SetActive(false);
        }
        foreach (var spark in _sparks)
            Hide(spark);
        for (int i = 0; i < _burstTimes.Length; i++)
            _burstTimes[i] = float.NegativeInfinity;
        _lastKickBeat = -1;
    }

    /// <summary>A fever kill bursting (on its kill chord): sparks of its colour fly out from there.</summary>
    public void Burst(Vector3 position, Color color)
    {
        int busy = 0;
        foreach (float t in _burstTimes)
            if (Time.time - t < SparkSeconds)
                busy++;
        _burstTimes[_nextBurst] = Time.time;
        _nextBurst = (_nextBurst + 1) % _burstTimes.Length;
        bool small = busy >= BusyBursts;
        int count = small ? SparksWhenBusy : SparksPerBurst;
        float turn = Random.value * Mathf.PI * 2f;
        for (int i = 0; i < count; i++)
        {
            var spark = Take();
            float a = turn + i * (2f * Mathf.PI / count) + Random.Range(-0.2f, 0.2f);
            spark.Velocity = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * Random.Range(2.5f, 4.5f) * (small ? 0.7f : 1f);
            spark.Color = Color.Lerp(color, Color.white, 0.3f);
            spark.Size = Random.Range(0.2f, 0.28f) * (small ? 0.7f : 1f);
            spark.Age = 0f;
            spark.Active = true;
            spark.Renderer.transform.position = new Vector3(position.x, position.y, 0f);
            spark.Renderer.gameObject.SetActive(true);
        }
    }

    void LateUpdate()
    {
        using var profile = VisualProfiler.FeverLate.Auto();
        if (_sound == null || _stage == null)
            return;
        float dt = Time.deltaTime;
        SpawnWave();
        UpdateWaves(dt);
        UpdateSparks(dt);
    }

    void SpawnWave()
    {
        int beat = _sound.CurrentBeat;
        if (!_sound.FeverActive || beat < 0 || beat == _lastKickBeat || !_sound.KickOn(beat))
            return;
        _lastKickBeat = beat;
        int i = _nextWave;
        _nextWave = (i + 1) % Waves;
        _waveAge[i] = 0f;
        // Full strength through the fever, fading over the outro bar with the countdown.
        _waveStrength[i] = 1f - 0.75f * _stage.FeverOutro;
        _waveColor[i] = Color.HSVToRGB(_stage.FeverHue, 0.7f, 1f);
        _waves[i].gameObject.SetActive(true);
    }

    void UpdateWaves(float dt)
    {
        float inner = _stage.RingRadius;
        for (int i = 0; i < Waves; i++)
        {
            if (_waveAge[i] < 0f)
                continue;
            _waveAge[i] += dt;
            float t = _waveAge[i] / WaveSeconds;
            if (t >= 1f)
            {
                _waveAge[i] = -1f;
                _waves[i].gameObject.SetActive(false);
                continue;
            }
            // A unit circle scaled out from the boundary to past the corners, fast first like a speaker cone.
            float ease = 1f - (1f - t) * (1f - t) * (1f - t);
            float r = Mathf.Lerp(inner, _outerRadius, ease);
            var line = _waves[i];
            line.transform.localScale = new Vector3(r, r, 1f);
            line.startWidth = line.endWidth = Mathf.Lerp(0.07f, 0.015f, t);
            var c = _stage.Drain(_waveColor[i]);
            c.a = WaveAlpha * _waveStrength[i] * (1f - t);
            line.startColor = line.endColor = c;
        }
    }

    void UpdateSparks(float dt)
    {
        float drag = Mathf.Exp(-4f * dt);
        foreach (var spark in _sparks)
        {
            if (!spark.Active)
                continue;
            spark.Age += dt;
            float t = spark.Age / SparkSeconds;
            if (t >= 1f)
            {
                Hide(spark);
                continue;
            }
            var tr = spark.Renderer.transform;
            tr.position += spark.Velocity * dt;
            spark.Velocity *= drag;
            tr.localScale = Vector3.one * (spark.Size * (1f - 0.6f * t));
            var c = spark.Color;
            c.a = 1f - t * t;
            spark.Renderer.color = c;
        }
    }

    LineRenderer MakeWave()
    {
        var line = new GameObject("Fever Kick Wave").AddComponent<LineRenderer>();
        line.transform.SetParent(transform, false);
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = WavePoints;
        for (int p = 0; p < WavePoints; p++)
        {
            float a = p * (2f * Mathf.PI / WavePoints);
            line.SetPosition(p, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f));
        }
        line.sharedMaterial = _material;
        line.sortingOrder = WaveOrder;
        line.gameObject.SetActive(false);
        return line;
    }

    Spark Take()
    {
        foreach (var spark in _sparks)
            if (!spark.Active)
                return spark;
        return MakeSpark();
    }

    Spark MakeSpark()
    {
        var sprite = new GameObject("Fever Spark").AddComponent<SpriteRenderer>();
        sprite.transform.SetParent(transform, false);
        sprite.sprite = _dot;
        sprite.sortingOrder = SparkOrder;
        var spark = new Spark { Renderer = sprite };
        _sparks.Add(spark);
        return spark;
    }

    static void Hide(Spark spark)
    {
        spark.Active = false;
        spark.Renderer.gameObject.SetActive(false);
    }

    void OnDestroy() => DotSprite.Destroy(_dot);
}
