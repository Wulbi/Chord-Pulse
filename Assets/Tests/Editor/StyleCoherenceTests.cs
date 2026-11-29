using NUnit.Framework;

/// <summary>
/// Guests and fever follow the bed style (2026-11-29): a loop plays only over the styles it fits
/// (pattern_feature.py LOOP_STYLES), and fever keeps the style it starts from with a fitting variant and guest.
/// </summary>
public class StyleCoherenceTests
{
    static readonly int[] RotatingStyles =
    {
        SoundManager.StyleSynthpop, SoundManager.StyleLatin, SoundManager.StyleFunk, SoundManager.StyleRock,
    };

    [Test]
    public void EveryLoop_FitsSomeStyle_AndItsClipsPlayOnlyThere()
    {
        foreach (var loop in FeatureLoopNotes.Loops)
        {
            Assert.AreNotEqual(0, loop.StyleMask, $"loop {loop.Id} fits no style");
            Assert.IsFalse(loop.Fits(SoundManager.StyleDreamy), $"loop {loop.Id}: breath phrases have no guest");
            foreach (var c in PatternTable.Clips)
                if (c.FeatureLoop == loop.Id)
                    Assert.AreEqual(loop.StyleMask & c.StyleMask, c.StyleMask, $"loop {loop.Id} clip plays outside its styles");
        }
    }

    [Test]
    public void EveryStyle_HasOrdinaryGuests_AndFeverGuests()
    {
        foreach (int style in RotatingStyles)
        {
            int ordinary = 0, fever = 0;
            foreach (var loop in FeatureLoopNotes.Loops)
                if (loop.Fits(style))
                {
                    if (loop.Fever) fever++;
                    else ordinary++;
                }
            Assert.GreaterOrEqual(ordinary, 6, $"style {style}: too few guests");
            Assert.GreaterOrEqual(fever, 2, $"style {style}: too few fever guests");
        }
    }

    [Test]
    public void FeatureSelector_PicksOnlyLoopsThatFitTheStyle()
    {
        foreach (int style in RotatingStyles)
        {
            var s = new FeatureSelector(11 + style);
            var phrase = new SectionSelector.Phrase { Section = 1 };
            for (int i = 0; i < 200; i++)
            {
                var next = s.Advance(phrase, 2, allowed: true, rung: 6, style: style);
                if (next != null)
                    Assert.IsTrue(next.Fits(style), $"style {style}: picked loop {next.Id}");
            }
        }
    }

    [Test]
    public void FeverSelector_VariantAndGuestFitTheStyle()
    {
        foreach (int style in RotatingStyles)
        {
            var f = new FeverSelector(5 + style);
            for (int i = 0; i < 100; i++)
            {
                f.Choose(style);
                Assert.IsTrue(FeverSelector.Fits(f.Variant, style), $"style {style}: variant {f.Variant}");
                if (f.Guest != null)
                    Assert.IsTrue(f.Guest.Fits(style), $"style {style}: fever guest {f.Guest.Id}");
            }
        }
    }
}
