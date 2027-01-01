// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An icon drawn from a glyph, which is a character shape, in a chosen font. The glyph is centred in the control.</summary>
[System.Diagnostics.DebuggerDisplay("FontIcon: {FontFamily}")]
public class FontIcon : Control, IIconElement
{
    /// <summary>Identifies the <see cref="Foreground"/> styled property, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<FontIcon>();

    /// <summary>Identifies the <see cref="FontFamily"/> styled property.</summary>
    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        AvaloniaProperty.Register<FontIcon, FontFamily>(nameof(FontFamily), FontFamily.Default);

    /// <summary>Identifies the <see cref="FontSize"/> styled property.</summary>
    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<FontIcon, double>(nameof(FontSize), 20.0);

    /// <summary>Identifies the <see cref="FontStyle"/> styled property.</summary>
    public static readonly StyledProperty<FontStyle> FontStyleProperty =
        AvaloniaProperty.Register<FontIcon, FontStyle>(nameof(FontStyle), FontStyle.Normal);

    /// <summary>Identifies the <see cref="FontWeight"/> styled property.</summary>
    public static readonly StyledProperty<FontWeight> FontWeightProperty =
        AvaloniaProperty.Register<FontIcon, FontWeight>(nameof(FontWeight), FontWeight.Normal);

    /// <summary>Identifies the <see cref="Glyph"/> styled property.</summary>
    public static readonly StyledProperty<string?> GlyphProperty =
        AvaloniaProperty.Register<FontIcon, string?>(nameof(Glyph), string.Empty);

    /// <summary>The laid out glyph, kept for the passes that follow.</summary>
    private GlyphText _glyphText;

    /// <summary>Initializes static members of the <see cref="FontIcon"/> class. It stops icons from taking keyboard focus and redraws them when their look changes.</summary>
    static FontIcon()
    {
        FocusableProperty.OverrideDefaultValue<FontIcon>(false);
        AffectsRender<FontIcon>(
            ForegroundProperty,
            FontFamilyProperty,
            FontSizeProperty,
            FontStyleProperty,
            FontWeightProperty,
            GlyphProperty);
    }

    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets the font family used to draw the glyph. The default is the platform font family.</summary>
    public FontFamily FontFamily
    {
        get => GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>Gets or sets the font size of the glyph, in device-independent pixels. The default is 20.</summary>
    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>Gets or sets the font style of the glyph, such as italic. The default is normal.</summary>
    public FontStyle FontStyle
    {
        get => GetValue(FontStyleProperty);
        set => SetValue(FontStyleProperty, value);
    }

    /// <summary>Gets or sets the font weight of the glyph, such as bold. The default is normal.</summary>
    public FontWeight FontWeight
    {
        get => GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>Gets or sets the character or characters that identify the icon glyph in the font.</summary>
    /// <value>The text to draw. The default is an empty string. Nothing is drawn if it is null or empty.</value>
    public string? Glyph
    {
        get => GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <summary>Gets how the glyph looks.</summary>
    private GlyphAppearance Look => new(Glyph, FontFamily, FontStyle, FontWeight, FontSize, Foreground);

    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        base.Render(context);
        GlyphIconOperations.Draw(context, Bounds.Size, Look, ref _glyphText);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize) => GlyphIconOperations.Measure(Look, ref _glyphText);
}
