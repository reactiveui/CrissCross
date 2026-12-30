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
    internal static void Draw(DrawingContext context, Size bounds, in GlyphAppearance appearance)
    {
        if (string.IsNullOrEmpty(appearance.Glyph))
        {
            return;
        }

        var text = Format(in appearance);
        const double half = 2.0;
        context.DrawText(text, new((bounds.Width - text.Width) / half, (bounds.Height - text.Height) / half));
    }

    /// <summary>Gets the size the glyph asks for, which is at least a square of the font size.</summary>
    /// <param name="appearance">How the glyph looks.</param>
    /// <returns>The size, or zero when there is no glyph.</returns>
    internal static Size Measure(in GlyphAppearance appearance)
    {
        if (string.IsNullOrEmpty(appearance.Glyph))
        {
            return default;
        }

        var text = Format(in appearance);
        return new(Math.Max(text.Width, appearance.Size), Math.Max(text.Height, appearance.Size));
    }

    /// <summary>Lays the glyph out.</summary>
    /// <param name="appearance">How the glyph looks. It has a glyph.</param>
    /// <returns>The laid out text.</returns>
    private static FormattedText Format(in GlyphAppearance appearance) =>
        new(
            appearance.Glyph!,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(appearance.Family, appearance.Style, appearance.Weight),
            appearance.Size,
            appearance.Foreground);
}
