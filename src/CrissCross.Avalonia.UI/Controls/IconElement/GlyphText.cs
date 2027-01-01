// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A laid out glyph, with what it was made from.</summary>
/// <param name="Appearance">How the glyph looks.</param>
/// <param name="Culture">The culture it was laid out for.</param>
/// <param name="Text">The laid out text, or <see langword="null"/> before the first layout.</param>
internal readonly record struct GlyphText(GlyphAppearance Appearance, CultureInfo? Culture, FormattedText? Text)
{
    /// <summary>Gets the layout of a glyph, reusing this one while the look and the culture stay the same.</summary>
    /// <param name="appearance">How the glyph looks. It has a glyph.</param>
    /// <returns>The layout and its inputs.</returns>
    internal GlyphText For(in GlyphAppearance appearance)
    {
        var culture = CultureInfo.CurrentCulture;
        if (Text is not null && ReferenceEquals(Culture, culture) && Appearance == appearance)
        {
            return this;
        }

        var text = new FormattedText(
            appearance.Glyph!,
            culture,
            FlowDirection.LeftToRight,
            new Typeface(appearance.Family, appearance.Style, appearance.Weight),
            appearance.Size,
            appearance.Foreground);
        return new(appearance, culture, text);
    }
}
