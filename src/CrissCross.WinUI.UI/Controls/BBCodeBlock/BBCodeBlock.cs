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

/// <summary>Displays lightweight, theme-aware rich content expressed as BBCode.</summary>
[ContentProperty(Name = nameof(BBCode))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = TypographyTexts.PartTextHost, Type = typeof(ContentPresenter))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Primary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Secondary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Tertiary))]
[TemplateVisualState(GroupName = "AppearanceStates", Name = nameof(TextColor.Disabled))]
public partial class BBCodeBlock : Control, ITypographyTextHost
{
    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly DependencyProperty FontTypographyProperty = DependencyProperty.Register(
        nameof(FontTypography),
        typeof(FontTypography),
        typeof(BBCodeBlock),
        new(FontTypography.Body, static (d, _) => ((BBCodeBlock)d).ApplyTypography()));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly DependencyProperty AppearanceProperty = DependencyProperty.Register(
        nameof(Appearance),
        typeof(TextColor),
        typeof(BBCodeBlock),
        new(TextColor.Primary, static (d, e) => TypographyTexts.UpdateAppearanceState((Control)d, (TextColor)e.NewValue)));

    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(BBCodeBlock),
        new(string.Empty, static (d, e) => ((BBCodeBlock)d).OnTextChanged((string?)e.NewValue ?? string.Empty)));

    /// <summary>Property for <see cref="TextWrapping"/>.</summary>
    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping),
        typeof(TextWrapping),
        typeof(BBCodeBlock),
        TypographyTexts.TextWrappingMetadata());

    /// <summary>Property for <see cref="TextTrimming"/>.</summary>
    public static readonly DependencyProperty TextTrimmingProperty = DependencyProperty.Register(
        nameof(TextTrimming),
        typeof(TextTrimming),
        typeof(BBCodeBlock),
        TypographyTexts.TextTrimmingMetadata());

    /// <summary>Property for <see cref="TextAlignment"/>.</summary>
    public static readonly DependencyProperty TextAlignmentProperty = DependencyProperty.Register(
        nameof(TextAlignment),
        typeof(TextAlignment),
        typeof(BBCodeBlock),
        TypographyTexts.TextAlignmentMetadata());

    /// <summary>Property for <see cref="TextDecorations"/>.</summary>
    public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register(
        nameof(TextDecorations),
        typeof(TextDecorations),
        typeof(BBCodeBlock),
        TypographyTexts.TextDecorationsMetadata());

    /// <summary>Property for <see cref="LineHeight"/>.</summary>
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        nameof(LineHeight),
        typeof(double),
        typeof(BBCodeBlock),
        TypographyTexts.LineHeightMetadata());

    /// <summary>Property for <see cref="LineStackingStrategy"/>.</summary>
    public static readonly DependencyProperty LineStackingStrategyProperty = DependencyProperty.Register(
        nameof(LineStackingStrategy),
        typeof(LineStackingStrategy),
        typeof(BBCodeBlock),
        TypographyTexts.LineStackingStrategyMetadata());

    /// <summary>Property for <see cref="MaxLines"/>.</summary>
    public static readonly DependencyProperty MaxLinesProperty = DependencyProperty.Register(
        nameof(MaxLines),
        typeof(int),
        typeof(BBCodeBlock),
        TypographyTexts.MaxLinesMetadata());

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(BBCodeBlock),
        TypographyTexts.IsTextSelectionEnabledMetadata());

    /// <summary>Identifies the <see cref="BBCode"/> dependency property.</summary>
    public static readonly DependencyProperty BBCodeProperty = DependencyProperty.Register(
        nameof(BBCode),
        typeof(string),
        typeof(BBCodeBlock),
        new(string.Empty, static (d, e) => ((BBCodeBlock)d).UpdateContent((string?)e.NewValue)));

    /// <summary>Identifies the <see cref="Command"/> dependency property.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(BBCodeBlock),
        new(null));

    /// <summary>Identifies the <see cref="CommandParameter"/> dependency property.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(BBCodeBlock),
        new(null));

    /// <summary>Identifies the <see cref="OpenExternalLinks"/> dependency property.</summary>
    public static readonly DependencyProperty OpenExternalLinksProperty = DependencyProperty.Register(
        nameof(OpenExternalLinks),
        typeof(bool),
        typeof(BBCodeBlock),
        new(true));

    /// <summary>Identifies the <see cref="LinkForeground"/> dependency property.</summary>
    public static readonly DependencyProperty LinkForegroundProperty = DependencyProperty.Register(
        nameof(LinkForeground),
        typeof(Brush),
        typeof(BBCodeBlock),
        new(null, static (d, _) => ((BBCodeBlock)d).Render()));

    /// <summary>Identifies the <see cref="AllowRemoteImages"/> dependency property.</summary>
    public static readonly DependencyProperty AllowRemoteImagesProperty = DependencyProperty.Register(
        nameof(AllowRemoteImages),
        typeof(bool),
        typeof(BBCodeBlock),
        new(false, static (d, _) => ((BBCodeBlock)d).Render()));

    /// <summary>Identifies the <see cref="ResourceLimits"/> dependency property.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.Register(
        nameof(ResourceLimits),
        typeof(ControlResourceLimits),
        typeof(BBCodeBlock),
        new(null, static (d, _) => ((BBCodeBlock)d).UpdateContent(((BBCodeBlock)d).BBCode)));

    /// <summary>Passes a changed font on to the text elements.</summary>
    private static readonly DependencyPropertyChangedCallback FontChanged = TypographyTexts.OnFontChanged;

    /// <summary>The element that carries the typography style and the plain text.</summary>
    private readonly Microsoft.UI.Xaml.Controls.TextBlock _text = TypographyTexts.CreateText();

    /// <summary>The element that lays out and draws the content.</summary>
    private readonly RichTextBlock _view = new() { Style = new(typeof(RichTextBlock)), IsTextSelectionEnabled = false };

    /// <summary>The paragraph that holds the content.</summary>
    private readonly Paragraph _paragraph = new();

    /// <summary>The part of the template that holds the text.</summary>
    private ContentPresenter? _presenter;

    /// <summary>The values that change.</summary>
    private BBCodeBlockState _state = new() { RemoteImageLoad = Task.CompletedTask };

    /// <summary>Initializes a new instance of the <see cref="BBCodeBlock"/> class.</summary>
    public BBCodeBlock()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(BBCodeBlock));
        _ = RegisterPropertyChangedCallback(FontSizeProperty, FontChanged);
        _ = RegisterPropertyChangedCallback(FontWeightProperty, FontChanged);
        _ = RegisterPropertyChangedCallback(FontFamilyProperty, FontChanged);
        _ = RegisterPropertyChangedCallback(FontStyleProperty, FontChanged);
        _view.Blocks.Add(_paragraph);
        _ = RegisterPropertyChangedCallback(TextWrappingProperty, static (d, _) => ((BBCodeBlock)d)._view.TextWrapping = ((BBCodeBlock)d).TextWrapping);
        _ = RegisterPropertyChangedCallback(TextTrimmingProperty, static (d, _) => ((BBCodeBlock)d)._view.TextTrimming = ((BBCodeBlock)d).TextTrimming);
        _ = RegisterPropertyChangedCallback(TextAlignmentProperty, static (d, _) => ((BBCodeBlock)d)._view.TextAlignment = ((BBCodeBlock)d).TextAlignment);
        _ = RegisterPropertyChangedCallback(TextDecorationsProperty, static (d, _) => ((BBCodeBlock)d)._view.TextDecorations = ((BBCodeBlock)d).TextDecorations);
        _ = RegisterPropertyChangedCallback(LineHeightProperty, static (d, _) => ((BBCodeBlock)d)._view.LineHeight = ((BBCodeBlock)d).LineHeight);
        _ = RegisterPropertyChangedCallback(LineStackingStrategyProperty, static (d, _) => ((BBCodeBlock)d)._view.LineStackingStrategy = ((BBCodeBlock)d).LineStackingStrategy);
        _ = RegisterPropertyChangedCallback(MaxLinesProperty, static (d, _) => ((BBCodeBlock)d)._view.MaxLines = ((BBCodeBlock)d).MaxLines);
        _ = RegisterPropertyChangedCallback(IsTextSelectionEnabledProperty, static (d, _) => ((BBCodeBlock)d).UpdateSelection());
    }

    /// <summary>Occurs when the user selects a web or mail link. Set <see cref="BBCodeExternalLinkRequestedEventArgs.Handled"/> to stop the control from opening it.</summary>
    public event EventHandler<BBCodeExternalLinkRequestedEventArgs>? ExternalLinkRequested;

    /// <summary>Occurs when Windows cannot open a web or mail link.</summary>
    public event EventHandler<BBCodeNavigationFailedEventArgs>? NavigationFailed;

    /// <summary>Gets or sets the BBCode source to show.</summary>
    public string BBCode
    {
        get => (string)GetValue(BBCodeProperty);
        set => SetValue(BBCodeProperty, value);
    }

    /// <summary>Gets or sets the command that a <c>cmd:</c> link runs.</summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the text after <c>cmd:</c> in the last link that the user selected. The command receives it.</summary>
    public object? CommandParameter
    {
        get => (object?)GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether HTTP, HTTPS and mail links work. The default is <c>true</c>.</summary>
    public bool OpenExternalLinks
    {
        get => (bool)GetValue(OpenExternalLinksProperty);
        set => SetValue(OpenExternalLinksProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the brush for the text of links.</summary>
    public Brush? LinkForeground
    {
        get => (Brush?)GetValue(LinkForegroundProperty);
        set => SetValue(LinkForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether image tags may download pictures from web addresses. The default is
    /// <c>false</c>, so that text from outside the app cannot make it contact a server.
    /// </summary>
    public bool AllowRemoteImages
    {
        get => (bool)GetValue(AllowRemoteImagesProperty);
        set => SetValue(AllowRemoteImagesProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets how large the tags, their nesting and downloaded pictures may be.</summary>
    /// <value>The limits, or null to use <see cref="ControlResourceLimits.Default"/>.</value>
    public ControlResourceLimits? ResourceLimits
    {
        get => (ControlResourceLimits?)GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Gets or sets the load of the web picture rendered last.</summary>
    internal Task RemoteImageLoad
    {
        get => _state.RemoteImageLoad;
        set => _state = _state with { RemoteImageLoad = value };
    }

    /// <summary>Gets the limits that apply to this block.</summary>
    internal ControlResourceLimits EffectiveLimits => ResourceLimits ?? ControlResourceLimits.Default;

    /// <summary>Gets the element that the template shows.</summary>
    protected virtual FrameworkElement TextElement => _view;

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

    /// <summary>Runs the command of a <c>cmd:</c> link, or opens any other link.</summary>
    /// <param name="uri">The address of the link.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void Follow(Uri uri) => Follow(uri, LaunchAsync);

    /// <summary>Runs the command of a <c>cmd:</c> link, or opens any other link with a given opener.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <param name="launch">Opens the link and says whether it was accepted.</param>
    internal void Follow(Uri uri, Func<Uri, Task<bool>> launch)
    {
        if (CrissCross.ControlRules.BbCodeTags.CommandParameter(uri) is { } parameter)
        {
            ExecuteCommand(parameter);
            return;
        }

        if (!OpenExternalLinks || !CrissCross.ControlRules.BbCodeTags.IsExternalLink(uri))
        {
            return;
        }

        BBCodeExternalLinkRequestedEventArgs args = new(uri);
        ExternalLinkRequested?.Invoke(this, args);
        if (args.Handled)
        {
            return;
        }

        _ = OpenAsync(uri, launch);
    }

    /// <summary>Opens a link, and reports a link that is refused.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <param name="launch">Opens the link and says whether it was accepted.</param>
    /// <returns>A task that ends after the link is accepted or refused.</returns>
    internal async Task OpenAsync(Uri uri, Func<Uri, Task<bool>> launch)
    {
        try
        {
            if (!await launch(uri))
            {
                NavigationFailed?.Invoke(this, new(uri, new InvalidOperationException($"Windows did not open the link '{uri}'.")));
            }
        }
        catch (Exception exception)
        {
            NavigationFailed?.Invoke(this, new(uri, exception));
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        TypographyTexts.Attach(this, GetTemplateChild(TypographyTexts.PartTextHost) as ContentPresenter);
        ApplyTypography();
        TypographyTexts.UpdateAppearanceState(this, Appearance);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _state.Renderer?.SetAvailableWidth(availableSize.Width - Padding.Left - Padding.Right);
        return base.MeasureOverride(availableSize);
    }

    /// <summary>Shows plain text in place of the BBCode content.</summary>
    /// <param name="text">The new text.</param>
    protected virtual void OnTextChanged(string text)
    {
        _text.Text = text;
        _state = _state with { Document = null, Renderer = null };
        _paragraph.Inlines.Clear();
        _paragraph.Inlines.Add(new Run { Text = text });
    }

    /// <summary>Gives the text element the font that was set on the control.</summary>
    protected virtual void ApplyFont()
    {
        TypographyTexts.CopyFont(this, _text);
        TypographyTexts.CopyLocalValue(this, FontFamilyProperty, _view, RichTextBlock.FontFamilyProperty);
        TypographyTexts.CopyLocalValue(this, FontStyleProperty, _view, RichTextBlock.FontStyleProperty);
        if (ReadLocalValue(FontTypographyProperty) == DependencyProperty.UnsetValue)
        {
            TypographyTexts.CopyLocalValue(this, FontSizeProperty, _view, RichTextBlock.FontSizeProperty);
            TypographyTexts.CopyLocalValue(this, FontWeightProperty, _view, RichTextBlock.FontWeightProperty);
        }
        else
        {
            _view.FontSize = StyledText.FontSize;
            _view.FontWeight = StyledText.FontWeight;
        }

        Render();
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void ITypographyTextHost.ApplyFont() => ApplyFont();

    /// <summary>Asks Windows to open a link.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <returns>Whether Windows accepted the link.</returns>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Task<bool> LaunchAsync(Uri uri) => Launcher.LaunchUriAsync(uri).AsTask();

    /// <summary>Applies the typography style to the text.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyTypography() => TypographyTexts.ApplyTypography(this, this, FontTypographyProperty);

    /// <summary>Lets the user select text, or stops it.</summary>
    private void UpdateSelection()
    {
        _view.IsTextSelectionEnabled = IsTextSelectionEnabled;
        Render();
    }

    /// <summary>Runs the command with the text of the link.</summary>
    /// <param name="parameter">The text after <c>cmd:</c>.</param>
    private void ExecuteCommand(string parameter)
    {
        CommandParameter = parameter;
        _ = CommandExecution.TryExecute(Command, parameter);
    }

/// <summary>Parses and shows new BBCode content.</summary>
    /// <param name="source">The new BBCode source.</param>
    private void UpdateContent(string? source)
    {
        _state = _state with { Document = null, Renderer = null };
        _paragraph.Inlines.Clear();
        if (string.IsNullOrEmpty(source))
        {
            _text.Text = string.Empty;
            return;
        }

        var document = new BbCodeParser(source, EffectiveLimits).Parse();
        _state = _state with { Document = document };
        _text.Text = _state.Document.GetText();
        Render();
    }

    /// <summary>Shows the parsed BBCode with the current fonts and link color.</summary>
    private void Render()
    {
        if (_state.Document is null)
        {
            return;
        }

        _paragraph.Inlines.Clear();
        BbCodeRenderer? renderer = new(this, _view.FontFamily, _view.FontSize);
        _state = _state with { Renderer = renderer };
        _paragraph.Inlines.Add(_state.Renderer.Render(_state.Document));
        InvalidateMeasure();
    }
}
