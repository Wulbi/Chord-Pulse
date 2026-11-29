using System;
using System.Collections.Generic;

/// <summary>
/// Picks what each fever sounds like: one fever bed variant (PatternTable.FeverVariantCount, pattern_fever.py VARIANTS)
/// and usually one fever guest loop (<see cref="FeatureSelector.Loop.Fever"/>). Chosen once, when fever is queued, so
/// the whole fever phrase is one arrangement. Never the same variant or the same guest twice in a row.
/// </summary>
public sealed class FeverSelector
{
    /// <summary>Names of the fever bed variants, by id (keep in step with pattern_fever.py VARIANT_NAMES).</summary>
    public static readonly string[] VariantNames = { "Fever Classic", "Disco Drive", "Anthem", "Arp Rush", "Band Lift" };

    // Bed styles each variant fits (2026-11-29; bit per style: 0 synthpop, 1 latin, 2 funk, 4 rock, 5 lo-fi). Fever keeps
    // the style it starts from, so the synth lead variants stay with the electronic styles; Band Lift (no fever lead,
    // shaker or bass fifths: the style's own bed at full intensity) carries latin, rock and lo-fi.
    static readonly int[] VariantStyles =
    {
        1 << 0,                                 // Classic
        (1 << 0) | (1 << 2),                    // Disco Drive
        (1 << 0) | (1 << 2) | (1 << 4),         // Anthem
        (1 << 0) | (1 << 5),                    // Arp Rush
        (1 << 1) | (1 << 2) | (1 << 4) | (1 << 5),   // Band Lift
    };

    // Most fevers bring a guest; now and then the bed variant gets the stage to itself.
    const double GuestChance = 0.85;

    readonly Random _random;
    readonly List<FeatureSelector.Loop> _guests = new List<FeatureSelector.Loop>();
    int _lastVariant = -1;
    int _lastGuest;

    public FeverSelector(int seed)
    {
        // Own stream so fever choices do not change the section or feature-loop order for a given seed.
        _random = seed == 0 ? new Random() : new Random(unchecked(seed * 104729 + 3));
        foreach (var loop in FeatureLoopNotes.Loops)
        {
            if (loop.Fever)
                _guests.Add(loop);
        }
    }

    /// <summary>Variant of the fever last chosen (0 before any).</summary>
    public int Variant { get; private set; }
    /// <summary>Guest loop of the fever last chosen (null = none).</summary>
    public FeatureSelector.Loop Guest { get; private set; }

    public static string VariantName(int variant) =>
        variant >= 0 && variant < VariantNames.Length ? VariantNames[variant] : "Fever";

    /// <summary>Chooses the next fever's variant and guest for the bed style the fever keeps (-1: any style).</summary>
    public void Choose(int style = -1)
    {
        int count = Math.Max(1, PatternTable.FeverVariantCount);
        _pool.Clear();
        for (int v = 0; v < count; v++)
            if (Fits(v, style) && (v != _lastVariant || CountFitting(count, style) == 1))
                _pool.Add(v);
        int variant = _pool.Count > 0 ? _pool[_random.Next(_pool.Count)] : 0;
        Variant = _lastVariant = variant;

        Guest = null;
        _fitting.Clear();
        foreach (var g in _guests)
            if (style < 0 || g.Fits(style))
                _fitting.Add(g);
        if (_fitting.Count > 0 && _random.NextDouble() < GuestChance)
        {
            int i = _random.Next(_fitting.Count);
            if (_fitting.Count > 1 && _fitting[i].Id == _lastGuest)
                i = (i + 1 + _random.Next(_fitting.Count - 1)) % _fitting.Count;
            Guest = _fitting[i];
        }
        _lastGuest = Guest != null ? Guest.Id : 0;
    }

    readonly List<int> _pool = new List<int>();
    readonly List<FeatureSelector.Loop> _fitting = new List<FeatureSelector.Loop>();

    public static bool Fits(int variant, int style) =>
        style < 0 || variant >= VariantStyles.Length || (VariantStyles[variant] & (1 << style)) != 0;

    static int CountFitting(int count, int style)
    {
        int n = 0;
        for (int v = 0; v < count; v++)
            if (Fits(v, style))
                n++;
        return n;
    }
}
