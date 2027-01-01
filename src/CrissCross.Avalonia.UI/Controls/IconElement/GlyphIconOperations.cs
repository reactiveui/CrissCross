// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Measures and draws the glyph icons.</summary>
internal static class GlyphIconOperations
{
    /// <summary>Draws the glyph centred in the bounds. Nothing is drawn when there is no glyph.</summary>
    /// <param name="context">The drawing context.</param>
    /// <param name="bounds">The size of the icon.</param>
    /// <param name="appearance">How the glyph looks.</param>
    /// <param name="held">The layout kept by the icon.</param>
    internal static void Draw(DrawingContext context, Size bounds, in GlyphAppearance appearance, ref GlyphText held)
    {
        if (string.IsNullOrEmpty(appearance.Glyph))
        {
            return;
        }

        held = held.For(in appearance);
        var text = held.Text!;
        const double half = 2.0;
        context.DrawText(text, new((bounds.Width - text.Width) / half, (bounds.Height - text.Height) / half));
    }

    /// <summary>Gets the size the glyph asks for, which is at least a square of the font size.</summary>
    /// <param name="appearance">How the glyph looks.</param>
    /// <param name="held">The layout kept by the icon.</param>
    /// <returns>The size, or zero when there is no glyph.</returns>
    internal static Size Measure(in GlyphAppearance appearance, ref GlyphText held)
    {
        if (string.IsNullOrEmpty(appearance.Glyph))
        {
            return default;
        }

        held = held.For(in appearance);
        var text = held.Text!;
        return new(Math.Max(text.Width, appearance.Size), Math.Max(text.Height, appearance.Size));
    }
}
