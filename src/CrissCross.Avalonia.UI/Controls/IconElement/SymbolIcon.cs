// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An icon drawn from the Segoe Fluent Icons font that draws the glyph of a <see cref="SymbolRegular"/> value.</summary>
[System.Diagnostics.DebuggerDisplay("SymbolIcon: {Symbol}")]
public partial class SymbolIcon : Control, IIconElement
{
    /// <summary>Identifies the <see cref="Foreground"/> styled property, which is shared with text elements.</summary>
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        TextElement.ForegroundProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="FontFamily"/> styled property.</summary>
    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        FontIcon.FontFamilyProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="FontSize"/> styled property.</summary>
    public static readonly StyledProperty<double> FontSizeProperty =
        FontIcon.FontSizeProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="FontStyle"/> styled property.</summary>
    public static readonly StyledProperty<FontStyle> FontStyleProperty =
        FontIcon.FontStyleProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="FontWeight"/> styled property.</summary>
    public static readonly StyledProperty<FontWeight> FontWeightProperty =
        FontIcon.FontWeightProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="Glyph"/> styled property.</summary>
    public static readonly StyledProperty<string?> GlyphProperty =
        FontIcon.GlyphProperty.AddOwner<SymbolIcon>();

    /// <summary>Identifies the <see cref="Symbol"/> styled property.</summary>
    public static readonly StyledProperty<SymbolRegular> SymbolProperty =
        AvaloniaProperty.Register<SymbolIcon, SymbolRegular>(nameof(Symbol), SymbolRegular.Empty);

    /// <summary>Identifies the <see cref="Filled"/> styled property.</summary>
    public static readonly StyledProperty<bool> FilledProperty =
        AvaloniaProperty.Register<SymbolIcon, bool>(nameof(Filled), false);

    /// <summary>The font size used by the constructors that do not take one.</summary>
    private const double DefaultFontSize = 14D;

    /// <summary>The laid out glyph, kept for the passes that follow.</summary>
    private GlyphText _glyphText;

    /// <summary>Initializes static members of the <see cref="SymbolIcon"/> class. It updates the glyph when the symbol or fill choice changes.</summary>
    static SymbolIcon()
    {
        FocusableProperty.OverrideDefaultValue<SymbolIcon>(false);
        AffectsRender<SymbolIcon>(
            ForegroundProperty,
            FontFamilyProperty,
            FontSizeProperty,
            FontStyleProperty,
            FontWeightProperty,
            GlyphProperty);
        _ = SymbolProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnGlyphChanged());
        _ = FilledProperty.Changed.AddClassHandler<SymbolIcon>(static (x, _) => x.OnFilledChanged());
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class. It uses the Segoe Fluent Icons font and no symbol.</summary>
    public SymbolIcon()
    {
        FontFamily = new("Segoe Fluent Icons, Segoe MDL2 Assets");

        // Setting the default symbol raises no change, so its glyph is set here.
        OnGlyphChanged();
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class for a symbol, at size 14.</summary>
    /// <param name="symbol">The symbol to draw.</param>
    public SymbolIcon(SymbolRegular symbol)
        : this(symbol, DefaultFontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class for a symbol at a chosen size.</summary>
    /// <param name="symbol">The symbol to draw.</param>
    /// <param name="fontSize">The font size of the glyph, in device-independent pixels.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize)
        : this(symbol, fontSize, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SymbolIcon"/> class for a symbol, size and fill choice.</summary>
    /// <param name="symbol">The symbol to draw.</param>
    /// <param name="fontSize">The font size of the glyph, in device-independent pixels.</param>
    /// <param name="filled">True to draw the filled variant of the symbol.</param>
    public SymbolIcon(SymbolRegular symbol, double fontSize, bool filled)
        : this()
    {
        Symbol = symbol;
        Filled = filled;
        FontSize = fontSize;
    }

    /// <summary>Gets or sets the symbol to draw. The default is <see cref="SymbolRegular.Empty"/>.</summary>
    public SymbolRegular Symbol
    {
        get => GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to draw the filled variant of the symbol. The default is false.</summary>
    public bool Filled
    {
        get => GetValue(FilledProperty);
        set => SetValue(FilledProperty, value);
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

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        OnGlyphChanged();
    }

    /// <summary>Updates the glyph after the fill choice changes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFilledChanged() => OnGlyphChanged();

    /// <summary>Sets the glyph from the symbol, using the filled variant when <see cref="Filled"/> is true.</summary>
    private void OnGlyphChanged()
    {
        if (Filled)
        {
            Glyph = Symbol.Swap().GetString();
        }
        else
        {
            Glyph = Symbol.GetString();
        }
    }
}
