// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The behavior the font icons share.</summary>
internal static class FontIcons
{
    /// <summary>The metadata of the font family.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata FontFamilyMetadata() => new(
        SystemFonts.MessageFontFamily,
        static (d, e) => SetOnGlyphs(d, TextBlock.FontFamilyProperty, e.NewValue));

    /// <summary>The metadata of the font size, which children inherit.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata FontSizeMetadata() => new(
        SystemFonts.MessageFontSize,
        FrameworkPropertyMetadataOptions.Inherits,
        static (d, e) => SetOnGlyphs(d, TextBlock.FontSizeProperty, e.NewValue));

    /// <summary>The metadata of the font style.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata FontStyleMetadata() => new(
        FontStyles.Normal,
        static (d, e) => SetOnGlyphs(d, TextBlock.FontStyleProperty, e.NewValue));

    /// <summary>The metadata of the font weight.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata FontWeightMetadata() => new(
        FontWeights.Normal,
        static (d, e) => SetOnGlyphs(d, TextBlock.FontWeightProperty, e.NewValue));

    /// <summary>The metadata of the character.</summary>
    /// <returns>New metadata.</returns>
    internal static FrameworkPropertyMetadata GlyphMetadata() => new(
        string.Empty,
        static (d, e) => SetOnGlyphs(d, TextBlock.TextProperty, e.NewValue));

    /// <summary>Makes the block that draws an icon's character.</summary>
    /// <param name="icon">The icon element.</param>
    /// <param name="font">The icon's font values.</param>
    /// <returns>The block.</returns>
    internal static TextBlock CreateGlyphs(FrameworkElement icon, IFontIcon font)
    {
        if (DoubleComparison.AreClose(font.FontSize, SystemFonts.MessageFontSize))
        {
            icon.SetResourceReference(TextElement.FontSizeProperty, "DefaultIconFontSize");

            // A default size follows the parent's.
            var parent = VisualTreeHelper.GetParent(icon);
            if (parent is not null && !DoubleComparison.AreClose(TextElement.GetFontSize(parent), SystemFonts.MessageFontSize))
            {
                icon.SetCurrentValue(TextElement.FontSizeProperty, TextElement.GetFontSize(parent));
            }
        }

        icon.Focusable = false;
        return new()
        {
            Style = null,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            FontFamily = font.FontFamily,
            FontSize = font.FontSize,
            FontStyle = font.FontStyle,
            FontWeight = font.FontWeight,
            Text = font.Glyph,
            Visibility = Visibility.Visible,
            Focusable = false,
        };
    }

    /// <summary>Copies a changed value to the block that draws the character, when it exists.</summary>
    /// <param name="d">The icon.</param>
    /// <param name="property">The block's property.</param>
    /// <param name="value">The new value.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void SetOnGlyphs(DependencyObject d, DependencyProperty property, object value) =>
        ((IFontIconHost)d).Glyphs?.SetCurrentValue(property, value);
}
