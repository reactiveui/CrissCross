// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays text using the typography and color styles from the active theme.</summary>
[ContentProperty(Name = nameof(Inlines))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = TypographyTexts.PartTextHost, Type = typeof(ContentPresenter))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Primary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Secondary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Tertiary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Disabled))]
public partial class TextBlock : Control, ITypographyTextHost
{
    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly DependencyProperty FontTypographyProperty = DependencyProperty.Register(
        nameof(FontTypography),
        typeof(FontTypography),
        typeof(TextBlock),
        new(FontTypography.Body, static (d, _) => ((TextBlock)d).ApplyTypography()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(TextColor),
        typeof(TextBlock),
        new(TextColor.Primary, static (d, e) => TypographyTexts.UpdateAppearanceState((Control)d, (TextColor)e.NewValue)));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(TextBlock),
        new(string.Empty, static (d, e) => ((TextBlock)d).OnTextChanged((string?)e.NewValue ?? string.Empty)));

    /// <summary>Property for <see cref="TextWrapping"/>.</summary>
    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping),
        typeof(TextWrapping),
        typeof(TextBlock),
        TypographyTexts.TextWrappingMetadata());

    /// <summary>Property for <see cref="TextTrimming"/>.</summary>
    public static readonly DependencyProperty TextTrimmingProperty = DependencyProperty.Register(
        nameof(TextTrimming),
        typeof(TextTrimming),
        typeof(TextBlock),
        TypographyTexts.TextTrimmingMetadata());

    /// <summary>Property for <see cref="TextAlignment"/>.</summary>
    public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
        nameof(TextAlignment),
        typeof(TextAlignment),
        typeof(TextBlock),
        TypographyTexts.TextAlignmentMetadata());

    /// <summary>Property for <see cref="TextDecorations"/>.</summary>
    public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register(
        nameof(TextDecorations),
        typeof(TextDecorations),
        typeof(TextBlock),
        TypographyTexts.TextDecorationsMetadata());

    /// <summary>Property for <see cref="LineHeight"/>.</summary>
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        nameof(LineHeight),
        typeof(double),
        typeof(TextBlock),
        TypographyTexts.LineHeightMetadata());

    /// <summary>Property for <see cref="LineStackingStrategy"/>.</summary>
    public static readonly DependencyProperty LineStackingStrategyProperty = DependencyProperty.Register(
        nameof(LineStackingStrategy),
        typeof(LineStackingStrategy),
        typeof(TextBlock),
        TypographyTexts.LineStackingStrategyMetadata());

    /// <summary>Property for <see cref="MaxLines"/>.</summary>
    public static readonly DependencyProperty MaxLinesProperty = DependencyProperty.Register(
        nameof(MaxLines),
        typeof(int),
        typeof(TextBlock),
        TypographyTexts.MaxLinesMetadata());

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(TextBlock),
        TypographyTexts.IsTextSelectionEnabledMetadata());

    /// <summary>The element that carries the typography style and the plain text.</summary>
    private readonly Microsoft.UI.Xaml.Controls.TextBlock _text = TypographyTexts.CreateText();

    /// <summary>The part of the template that holds the text.</summary>
    private ContentPresenter? _presenter;

    /// <summary>Initializes a new instance of the <see cref="TextBlock"/> class.</summary>
    public TextBlock()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TextBlock));
        DependencyPropertyChangedCallback fontChanged = TypographyTexts.OnFontChanged;
        _ = RegisterPropertyChangedCallback(FontSizeProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontWeightProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontFamilyProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontStyleProperty, fontChanged);
    }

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

    /// <summary>Gets the inlines of the text.</summary>
    public virtual InlineCollection Inlines => _text.Inlines;

    /// <summary>Gets the element that the template shows.</summary>
    protected virtual FrameworkElement TextElement => _text;

    /// <inheritdoc/>
    Microsoft.UI.Xaml.Controls.TextBlock ITypographyTextHost.StyledText => _text;

    /// <inheritdoc/>
    FrameworkElement ITypographyTextHost.TextElement => TextElement;

    /// <inheritdoc/>
    ContentPresenter? ITypographyTextHost.TextPresenter
    {
        get => _presenter;
        set => _presenter = value;
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        TypographyTexts.Attach(this, GetTemplateChild(TypographyTexts.PartTextHost) as ContentPresenter);
        ApplyTypography();
        TypographyTexts.UpdateAppearanceState(this, Appearance);
    }

    /// <summary>Shows new plain text.</summary>
    /// <param name="text">The text.</param>
    protected virtual void OnTextChanged(string text) => _text.Text = text;

    /// <summary>Gives the text element the font that was set on the control.</summary>
    protected virtual void ApplyFont() => TypographyTexts.CopyFont(this, _text);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void ITypographyTextHost.ApplyFont() => ApplyFont();

    /// <summary>Applies the typography style to the text.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyTypography() => TypographyTexts.ApplyTypography(this, this, FontTypographyProperty);
}
