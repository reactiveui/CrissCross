// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="GlyphIconOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class GlyphIconOperationsPropertyTests
{
    /// <summary>The side of the drawn surface.</summary>
    private static readonly PixelSize Surface = new(64, 64);

    /// <summary>Any glyph at any size can be drawn and measures at least that size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Measure_AndDraw_HandleAnyGlyph() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["ab12"], 1, 4], Gen.Double[1, 32], Drawn.Of).Sample(
            static (glyph, size) =>
            {
                Draw(Appearance(glyph, size));
                var measured = Measure(Appearance(glyph, size));
                return measured.Width >= size && measured.Height >= size;
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>Measures a glyph with nothing held from before.</summary>
    /// <param name="appearance">The appearance.</param>
    /// <returns>The size.</returns>
    private static global::Avalonia.Size Measure(in GlyphAppearance appearance)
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
