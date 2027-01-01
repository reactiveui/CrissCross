// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="GlyphIconOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class GlyphIconOperationsTests
{
    /// <summary>A small font size.</summary>
    private const double Small = 16;

    /// <summary>A large font size.</summary>
    private const double Large = 24;

    /// <summary>The side of the drawn surface.</summary>
    private static readonly PixelSize Surface = new(64, 64);

    /// <summary>No glyph takes no space and draws nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Measure_AndDraw_IgnoreAMissingGlyph()
    {
        await Assert.That(Measure(Appearance(null, Small))).IsEqualTo(default(Size));
        await Assert.That(static () => Draw(Appearance(string.Empty, Small))).ThrowsNothing();
    }

    /// <summary>A glyph takes at least a square of its font size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Measure_TakesAtLeastTheFontSize()
    {
        var size = Measure(Appearance("A", Large));

        await Assert.That(size.Width).IsGreaterThanOrEqualTo(Large);
        await Assert.That(size.Height).IsGreaterThanOrEqualTo(Large);
        await Assert.That(static () => Draw(Appearance("A", Large))).ThrowsNothing();
    }

    /// <summary>Measures a glyph with nothing held from before.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>The size.</returns>
    private static Size Measure(in GlyphAppearance appearance)
    {
        GlyphText held = default;
        return GlyphIconOperations.Measure(in appearance, ref held);
    }

    /// <summary>Makes the appearance of a glyph.</summary>
    /// <param name="glyph">The glyph.</param>
    /// <param name="size">The font size.</param>
    /// <returns>The appearance.</returns>
    private static GlyphAppearance Appearance(string? glyph, double size) =>
        new(glyph, FontFamily.Default, FontStyle.Normal, FontWeight.Normal, size, Brushes.Black);

    /// <summary>Draws a glyph on a surface.</summary>
    /// <param name="appearance">The appearance.</param>
    private static void Draw(in GlyphAppearance appearance)
    {
        using var surface = new RenderTargetBitmap(Surface);
        using var context = surface.CreateDrawingContext();
        GlyphText held = default;
        GlyphIconOperations.Draw(context, new(Surface.Width, Surface.Height), in appearance, ref held);
    }
}
