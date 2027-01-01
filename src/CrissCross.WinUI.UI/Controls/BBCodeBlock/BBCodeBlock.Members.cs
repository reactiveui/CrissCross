// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.System;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
using CrissCross.WinUI.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class BBCodeBlock
{
    /// <inheritdoc/>
    public FontTypography FontTypography
    {
        get => (FontTypography)GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <inheritdoc/>
    public TextColor Appearance
    {
        get => (TextColor)GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Gets or sets the plain text.</summary>
    public string Text
    {
        get => _text.Text;
        set
        {
            // The same value must still replace content that was set another way.
            if (string.Equals((string)GetValue(TextProperty), value, StringComparison.Ordinal))
            {
                OnTextChanged(value);
                return;
            }

            SetValue(TextProperty, value);
        }
    }

    /// <summary>Gets or sets how the text wraps.</summary>
    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    /// <summary>Gets or sets how text that does not fit is cut off.</summary>
    public TextTrimming TextTrimming
    {
        get => (TextTrimming)GetValue(TextTrimmingProperty);
        set => SetValue(TextTrimmingProperty, value);
    }

    /// <summary>Gets or sets the horizontal alignment of the text.</summary>
    public TextAlignment TextAlignment
    {
        get => (TextAlignment)GetValue(TextAlignmentProperty);
        set => SetValue(TextAlignmentProperty, value);
    }

    /// <summary>Gets or sets the lines drawn on the text.</summary>
    public TextDecorations TextDecorations
    {
        get => (TextDecorations)GetValue(TextDecorationsProperty);
        set => SetValue(TextDecorationsProperty, value);
    }

    /// <summary>Gets or sets the height of each line.</summary>
    public double LineHeight
    {
        get => (double)GetValue(LineHeightProperty);
        set => SetValue(LineHeightProperty, value);
    }

    /// <summary>Gets or sets how the height of a line is chosen.</summary>
    public LineStackingStrategy LineStackingStrategy
    {
        get => (LineStackingStrategy)GetValue(LineStackingStrategyProperty);
        set => SetValue(LineStackingStrategyProperty, value);
    }

    /// <summary>Gets or sets the largest number of lines, or zero for no limit.</summary>
    public int MaxLines
    {
        get => (int)GetValue(MaxLinesProperty);
        set => SetValue(MaxLinesProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can select the text.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the inlines that the block shows.</summary>
    public virtual InlineCollection Inlines => _paragraph.Inlines;
}
