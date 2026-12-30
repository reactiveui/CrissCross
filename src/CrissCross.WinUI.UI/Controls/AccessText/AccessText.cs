// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Windows.UI.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays text whose access key is the character after an underscore, such as "_File". The key is underlined while the user holds Alt.</summary>
/// <remarks>The control around the text gets the access key, unless it already has one. The <see cref="TextBlock.Text"/> property returns the text without the underscore.</remarks>
[ContentProperty(Name = nameof(Inlines))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = TypographyTexts.PartTextHost, Type = typeof(ContentPresenter))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Primary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Secondary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Tertiary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Disabled))]
public partial class AccessText : Control, ITypographyTextHost
{
    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly DependencyProperty FontTypographyProperty = DependencyProperty.Register(
        nameof(FontTypography),
        typeof(FontTypography),
        typeof(AccessText),
        new(FontTypography.Body, static (d, _) => ((AccessText)d).ApplyTypography()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(TextColor),
        typeof(AccessText),
        new(TextColor.Primary, static (d, e) => TypographyTexts.UpdateAppearanceState((Control)d, (TextColor)e.NewValue)));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(AccessText),
        new(string.Empty, static (d, e) => ((AccessText)d).OnTextChanged((string?)e.NewValue ?? string.Empty)));

    /// <summary>Property for <see cref="TextWrapping"/>.</summary>
    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping),
        typeof(TextWrapping),
        typeof(AccessText),
        TypographyTexts.TextWrappingMetadata());

    /// <summary>Property for <see cref="TextTrimming"/>.</summary>
    public static readonly DependencyProperty TextTrimmingProperty = DependencyProperty.Register(
        nameof(TextTrimming),
        typeof(TextTrimming),
        typeof(AccessText),
        TypographyTexts.TextTrimmingMetadata());

    /// <summary>Property for <see cref="TextAlignment"/>.</summary>
    public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
        nameof(TextAlignment),
        typeof(TextAlignment),
        typeof(AccessText),
        TypographyTexts.TextAlignmentMetadata());

    /// <summary>Property for <see cref="TextDecorations"/>.</summary>
    public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register(
        nameof(TextDecorations),
        typeof(TextDecorations),
        typeof(AccessText),
        TypographyTexts.TextDecorationsMetadata());

    /// <summary>Property for <see cref="LineHeight"/>.</summary>
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        nameof(LineHeight),
        typeof(double),
        typeof(AccessText),
        TypographyTexts.LineHeightMetadata());

    /// <summary>Property for <see cref="LineStackingStrategy"/>.</summary>
    public static readonly DependencyProperty LineStackingStrategyProperty = DependencyProperty.Register(
        nameof(LineStackingStrategy),
        typeof(LineStackingStrategy),
        typeof(AccessText),
        TypographyTexts.LineStackingStrategyMetadata());

    /// <summary>Property for <see cref="MaxLines"/>.</summary>
    public static readonly DependencyProperty MaxLinesProperty = DependencyProperty.Register(
        nameof(MaxLines),
        typeof(int),
        typeof(AccessText),
        TypographyTexts.MaxLinesMetadata());

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(AccessText),
        TypographyTexts.IsTextSelectionEnabledMetadata());

    /// <summary>The element that carries the typography style and the plain text.</summary>
    private readonly Microsoft.UI.Xaml.Controls.TextBlock _text = TypographyTexts.CreateText();

    /// <summary>The part of the template that holds the text.</summary>
    private ContentPresenter? _presenter;

    /// <summary>The values that change.</summary>
    private AccessTextState _state = new() { Key = string.Empty };

    /// <summary>Initializes a new instance of the <see cref="AccessText"/> class.</summary>
    public AccessText()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AccessText));
        DependencyPropertyChangedCallback fontChanged = TypographyTexts.OnFontChanged;
        _ = RegisterPropertyChangedCallback(FontSizeProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontWeightProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontFamilyProperty, fontChanged);
        _ = RegisterPropertyChangedCallback(FontStyleProperty, fontChanged);
        Loaded += static (sender, _) =>
        {
            var text = (AccessText)sender;
            text.DetachKey();
            text.AttachKey();
        };
        Unloaded += UnloadedEvents.Create<AccessText>(static element => element.DetachKey());
    }

    /// <summary>Gets the inlines of the text.</summary>
    public virtual InlineCollection Inlines => _text.Inlines;

    /// <summary>Gets the element that the template shows.</summary>
    protected virtual FrameworkElement TextElement => _text;

    /// <summary>Gets the element that carries the typography style.</summary>
    private protected Microsoft.UI.Xaml.Controls.TextBlock StyledText => _text;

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

    /// <summary>Shows new text and reads the access key from it.</summary>
    /// <param name="text">The text, with an underscore before the key.</param>
    protected virtual void OnTextChanged(string text)
    {
        DetachKey();
        Inlines.Clear();
        _state = _state with { KeyRun = null };

        var parts = AccessTextParts.Parse(text);
        _state = _state with { Key = parts.Key };
        if (parts.KeyIndex < 0)
        {
            StyledText.Text = parts.Text;
            return;
        }

        var index = parts.KeyIndex;
        Run? keyRun = new() { Text = parts.Text.Substring(index, 1) };
        _state = _state with { KeyRun = keyRun };
        if (index > 0)
        {
            Inlines.Add(new Run { Text = parts.Text[..index] });
        }

        Inlines.Add(_state.KeyRun);
        if (index + 1 < parts.Text.Length)
        {
            Inlines.Add(new Run { Text = parts.Text[(index + 1)..] });
        }

        if (!IsLoaded)
        {
            return;
        }

        AttachKey();
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        TypographyTexts.Attach(this, GetTemplateChild(TypographyTexts.PartTextHost) as ContentPresenter);
        ApplyTypography();
        TypographyTexts.UpdateAppearanceState(this, Appearance);
    }

    /// <summary>Gives the text element the font that was set on the control.</summary>
    protected virtual void ApplyFont() => TypographyTexts.CopyFont(this, _text);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void ITypographyTextHost.ApplyFont() => ApplyFont();

    /// <summary>Applies the typography style to the text.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyTypography() => TypographyTexts.ApplyTypography(this, this, FontTypographyProperty);

    /// <summary>Gives the access key to the control around the text.</summary>
    private void AttachKey()
    {
        if (_state.Key.Length == 0 || _state.KeyOwner is not null)
        {
            return;
        }

        var parent = VisualTreeHelper.GetParent(this);
        while (parent is not null and not Control)
        {
            parent = VisualTreeHelper.GetParent(parent);
        }

        if (parent is not Control owner || !string.IsNullOrEmpty(owner.AccessKey))
        {
            return;
        }

        owner.AccessKey = _state.Key;
        owner.AccessKeyDisplayRequested += OnAccessKeyDisplayRequested;
        owner.AccessKeyDisplayDismissed += OnAccessKeyDisplayDismissed;
        _state = _state with { KeyOwner = owner };
    }

    /// <summary>Takes the access key away from the control around the text.</summary>
    private void DetachKey()
    {
        if (_state.KeyOwner is not { } owner)
        {
            return;
        }

        owner.AccessKeyDisplayRequested -= OnAccessKeyDisplayRequested;
        owner.AccessKeyDisplayDismissed -= OnAccessKeyDisplayDismissed;
        owner.ClearValue(AccessKeyProperty);
        _state = _state with { KeyOwner = null };
        SetKeyUnderline(TextDecorations.None);
    }

    /// <summary>Underlines the access key.</summary>
    /// <param name="sender">The control with the access key.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAccessKeyDisplayRequested(UIElement sender, AccessKeyDisplayRequestedEventArgs args) => SetKeyUnderline(TextDecorations.Underline);

    /// <summary>Removes the underline from the access key.</summary>
    /// <param name="sender">The control with the access key.</param>
    /// <param name="args">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnAccessKeyDisplayDismissed(UIElement sender, AccessKeyDisplayDismissedEventArgs args) => SetKeyUnderline(TextDecorations.None);

    /// <summary>Sets the line under the access key.</summary>
    /// <param name="decorations">The line.</param>
    private void SetKeyUnderline(TextDecorations decorations)
    {
        // Only a text with a key attaches an owner, and only an owner leads here.
        _state.KeyRun!.TextDecorations = decorations;
    }
}
