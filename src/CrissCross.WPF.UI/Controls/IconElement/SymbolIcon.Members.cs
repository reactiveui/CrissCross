// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class SymbolIcon
{
    /// <summary>Gets or sets the font the character comes from.</summary>
    public FontFamily FontFamily
    {
        get => (FontFamily)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>Gets or sets the size of the character.</summary>
    [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>Gets or sets the style of the character.</summary>
    public FontStyle FontStyle
    {
        get => (FontStyle)GetValue(FontStyleProperty);
        set => SetValue(FontStyleProperty, value);
    }

    /// <summary>Gets or sets the weight of the character.</summary>
    public FontWeight FontWeight
    {
        get => (FontWeight)GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>Gets or sets the character.</summary>
    public string? Glyph
    {
        get => (string?)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    /// <inheritdoc />
    TextBlock? IFontIconHost.Glyphs => _state.TextBlock;

    /// <summary>Gets or sets the brush that colors the icon.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Appearance")]
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>Gets or sets the block that draws the character.</summary>
    protected TextBlock? TextBlock
    {
        get => _state.TextBlock;
        set => _state = _state with { TextBlock = value };
    }

    /// <inheritdoc />
    protected override int VisualChildrenCount => 1;

    /// <inheritdoc />
    protected override Visual GetVisualChild(int index)
    {
        IconElements.RequireFirstChild(index);
        return EnsureLayoutRoot();
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => IconElements.Measure(EnsureLayoutRoot(), availableSize);

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize) => IconElements.Arrange(EnsureLayoutRoot(), finalSize);

    /// <summary>Creates the block that draws the character.</summary>
    /// <returns>The block.</returns>
    protected virtual UIElement InitializeChildren()
    {
        var glyphs = FontIcons.CreateGlyphs(this, this);
        _state = _state with { TextBlock = glyphs };
        return glyphs;
    }

    /// <summary>Runs when the foreground changes.</summary>
    /// <param name="args">The change.</param>
    protected virtual void OnForegroundChanged(DependencyPropertyChangedEventArgs args)
    {
    }
}
