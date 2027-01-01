// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using CrissCross.WPF.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays lightweight, theme-aware rich content expressed as BBCode.</summary>
[ContentProperty(nameof(BBCode))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class BBCodeBlock : System.Windows.Controls.TextBlock, ICommandSource
{
    /// <summary>Identifies the <see cref="BBCode"/> dependency property.</summary>
    public static readonly DependencyProperty BBCodeProperty = DependencyProperty.Register(
        nameof(BBCode),
        typeof(string),
        typeof(BBCodeBlock),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsMeasure, OnBBCodeChanged));

    /// <summary>Identifies the <see cref="Command"/> dependency property.</summary>
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command),
        typeof(ICommand),
        typeof(BBCodeBlock));

    /// <summary>Identifies the <see cref="CommandParameter"/> dependency property.</summary>
    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        nameof(CommandParameter),
        typeof(object),
        typeof(BBCodeBlock));

    /// <summary>Identifies the <see cref="CommandTarget"/> dependency property.</summary>
    public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register(
        nameof(CommandTarget),
        typeof(IInputElement),
        typeof(BBCodeBlock));

    /// <summary>Identifies the <see cref="OpenExternalLinks"/> dependency property.</summary>
    public static readonly DependencyProperty OpenExternalLinksProperty = DependencyProperty.Register(
        nameof(OpenExternalLinks),
        typeof(bool),
        typeof(BBCodeBlock),
        new(true));

    /// <summary>Identifies <see cref="AllowRemoteImages"/>, whether image tags may load from the web.</summary>
    public static readonly DependencyProperty AllowRemoteImagesProperty = DependencyProperty.Register(
        nameof(AllowRemoteImages),
        typeof(bool),
        typeof(BBCodeBlock),
        new(false, OnSettingChanged));

    /// <summary>Identifies <see cref="ResourceLimits"/>, the limits on the markup and its images.</summary>
    public static readonly DependencyProperty ResourceLimitsProperty = DependencyProperty.Register(
        nameof(ResourceLimits),
        typeof(ControlResourceLimits),
        typeof(BBCodeBlock),
        new(null, OnSettingChanged));

    /// <summary>Initializes static members of the <see cref="BBCodeBlock"/> class.</summary>
    static BBCodeBlock() =>
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(BBCodeBlock),
            new FrameworkPropertyMetadata(typeof(BBCodeBlock)));

    /// <summary>Initializes a new instance of the <see cref="BBCodeBlock"/> class.</summary>
    public BBCodeBlock() =>
        AddHandler(Hyperlink.RequestNavigateEvent, new RequestNavigateEventHandler(OnRequestNavigate));

    /// <summary>Occurs when an allowed external link is requested.</summary>
    public event EventHandler<BBCodeExternalLinkRequestedEventArgs>? ExternalLinkRequested;

    /// <summary>Gets or sets the BBCode source.</summary>
    /// <value>The BBCode source to render.</value>
    public string BBCode
    {
        get => (string)GetValue(BBCodeProperty);
        set => SetValue(BBCodeProperty, value);
    }

    /// <summary>Gets or sets the command invoked by a <c>cmd:</c> hyperlink.</summary>
    /// <value>The hyperlink command.</value>
    [Bindable(true)]
    [Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the parameter passed to <see cref="Command"/>.</summary>
    /// <value>The most recent <c>cmd:</c> link payload.</value>
    [Bindable(true)]
    [Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the target for a routed <see cref="Command"/>.</summary>
    /// <value>The routed command target.</value>
    [Bindable(true)]
    [Category("Action")]
    public IInputElement? CommandTarget
    {
        get => (IInputElement?)GetValue(CommandTargetProperty);
        set => SetValue(CommandTargetProperty, value);
    }

    /// <summary>Gets or sets whether HTTP, HTTPS, and mail links may open through the shell.</summary>
    /// <value><see langword="true"/> to open allowed external links; otherwise, <see langword="false"/>.</value>
    public bool OpenExternalLinks
    {
        get => (bool)GetValue(OpenExternalLinksProperty);
        set => SetValue(OpenExternalLinksProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether image tags may load from HTTP and HTTPS addresses.</summary>
    /// <value>False by default, so only the app's own resources are shown.</value>
    public bool AllowRemoteImages
    {
        get => (bool)GetValue(AllowRemoteImagesProperty);
        set => SetValue(AllowRemoteImagesProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the limits on the markup and its downloaded images.</summary>
    /// <value>Null, the default, follows <see cref="ControlResourceLimits.Default"/>.</value>
    public ControlResourceLimits? ResourceLimits
    {
        get => (ControlResourceLimits?)GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Updates rendered content when the source property changes.</summary>
    /// <param name="dependencyObject">The changed control.</param>
    /// <param name="eventArgs">The property change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnBBCodeChanged(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs eventArgs) =>
        ((BBCodeBlock)dependencyObject).UpdateContent((string?)eventArgs.NewValue);

    /// <summary>Renders again when a setting of the content changes.</summary>
    /// <param name="dependencyObject">The changed control.</param>
    /// <param name="eventArgs">The property change.</param>
    private static void OnSettingChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
    {
        var block = (BBCodeBlock)dependencyObject;
        block.UpdateContent(block.BBCode);
    }

    /// <summary>Handles navigation from rendered hyperlinks.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="eventArgs">The navigation request.</param>
    private void OnRequestNavigate(object sender, RequestNavigateEventArgs eventArgs)
    {
        eventArgs.Handled = true;
        if (BbCodeTags.CommandParameter(eventArgs.Uri) is { } parameter)
        {
            ExecuteCommand(parameter);
            return;
        }

        if (!OpenExternalLinks || !BbCodeTags.IsExternalLink(eventArgs.Uri))
        {
            return;
        }

        ExternalLinkRequested?.Invoke(this, new BBCodeExternalLinkRequestedEventArgs(eventArgs.Uri));
    }

    /// <summary>Executes the command attached to the control.</summary>
    /// <param name="parameter">The command-link payload.</param>
    private void ExecuteCommand(string parameter)
    {
        CommandParameter = parameter;
        if (Command is RoutedCommand routedCommand)
        {
            var target = CommandTarget ?? this;
            if (routedCommand.CanExecute(parameter, target))
            {
                routedCommand.Execute(parameter, target);
            }

            return;
        }

        _ = CommandExecution.TryExecute(Command, parameter);
    }

    /// <summary>Parses and renders new BBCode content.</summary>
    /// <param name="source">The new BBCode source.</param>
    private void UpdateContent(string? source)
    {
        Inlines.Clear();
        if (string.IsNullOrEmpty(source))
        {
            return;
        }

        var limits = ResourceLimits ?? ControlResourceLimits.Default;
        var document = new BbCodeParser(source, limits).Parse();
        Inlines.Add(new BbCodeRenderer(this, limits).Render(document));
    }
}
