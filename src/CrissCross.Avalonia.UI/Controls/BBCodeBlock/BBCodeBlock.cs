// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Displays lightweight, theme-aware rich content expressed as BBCode.</summary>
[System.Diagnostics.DebuggerDisplay("BBCodeBlock: {BBCode}")]
public class BBCodeBlock : global::Avalonia.Controls.TextBlock, ITypographyTextControl
{
    /// <summary>Identifies the <see cref="BBCode"/> styled property.</summary>
    public static readonly StyledProperty<string> BBCodeProperty = AvaloniaProperty.Register<BBCodeBlock, string>(nameof(BBCode), string.Empty);

    /// <summary>Identifies the <see cref="Command"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty = AvaloniaProperty.Register<BBCodeBlock, ICommand?>(nameof(Command));

    /// <summary>Identifies the <see cref="CommandParameter"/> styled property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty = AvaloniaProperty.Register<BBCodeBlock, object?>(nameof(CommandParameter));

    /// <summary>Identifies the <see cref="OpenExternalLinks"/> styled property.</summary>
    public static readonly StyledProperty<bool> OpenExternalLinksProperty = AvaloniaProperty.Register<BBCodeBlock, bool>(nameof(OpenExternalLinks), true);

    /// <summary>Identifies the <see cref="ResourceLimits"/> styled property.</summary>
    public static readonly StyledProperty<ControlResourceLimits?> ResourceLimitsProperty =
        AvaloniaProperty.Register<BBCodeBlock, ControlResourceLimits?>(nameof(ResourceLimits));

    /// <summary>Property for <see cref="FontTypography"/>.</summary>
    public static readonly StyledProperty<FontTypography> FontTypographyProperty = TextBlock.FontTypographyProperty.AddOwner<BBCodeBlock>();

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<TextColor> AppearanceProperty = TextBlock.AppearanceProperty.AddOwner<BBCodeBlock>();

    /// <summary>Occurs when an allowed external BBCode link is selected.</summary>
    public event EventHandler<BBCodeLinkRequestedEventArgs>? ExternalLinkRequested;

    /// <summary>Gets or sets the BBCode source.</summary>
    public string BBCode
    {
        get => GetValue(BBCodeProperty);
        set => SetValue(BBCodeProperty, value);
    }

    /// <summary>Gets or sets the command invoked by a <c>cmd:</c> hyperlink.</summary>
    [Bindable(true)]
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the parameter passed to <see cref="Command"/>.</summary>
    [Bindable(true)]
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets whether HTTP, HTTPS, and mail links may open through the shell.</summary>
    public bool OpenExternalLinks
    {
        get => GetValue(OpenExternalLinksProperty);
        set => SetValue(OpenExternalLinksProperty, value);
    }

    /// <summary>
    /// Gets or sets the limits of this block, or <see langword="null"/> to follow <see cref="ControlResourceLimits.Default"/>. The
    /// block uses <see cref="ControlResourceLimits.MaximumNestingDepth"/> and <see cref="ControlResourceLimits.MaximumTagLength"/>.
    /// </summary>
    public ControlResourceLimits? ResourceLimits
    {
        get => GetValue(ResourceLimitsProperty);
        set => SetValue(ResourceLimitsProperty, value);
    }

    /// <summary>Gets or sets the font typography.</summary>
    public FontTypography FontTypography
    {
        get => GetValue(FontTypographyProperty);
        set => SetValue(FontTypographyProperty, value);
    }

    /// <summary>Gets or sets the appearance.</summary>
    public TextColor Appearance
    {
        get => GetValue(AppearanceProperty);
        set => SetValue(AppearanceProperty, value);
    }

    /// <summary>Handles a parsed BBCode URI.</summary>
    /// <param name="uri">The selected URI.</param>
    public void Navigate(Uri uri)
    {
        ArgumentExceptionHelper.ThrowIfNull(uri);
        if (CrissCross.ControlRules.BbCodeTags.CommandParameter(uri) is { } parameter)
        {
            ExecuteCommand(parameter);
            return;
        }

        if (!OpenExternalLinks || !CrissCross.ControlRules.BbCodeTags.IsExternalLink(uri))
        {
            return;
        }

        ExternalLinkRequested?.Invoke(this, new BBCodeLinkRequestedEventArgs(uri));
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != BBCodeProperty && change.Property != ResourceLimitsProperty)
        {
            return;
        }

        UpdateContent(BBCode);
    }

    /// <summary>Executes the configured command.</summary>
    /// <param name="parameter">The command-link payload.</param>
    private void ExecuteCommand(string parameter)
    {
        var command = Command;
        CommandParameter = parameter;
        _ = CommandExecution.TryExecute(command, parameter);
    }

    /// <summary>Parses and renders BBCode content.</summary>
    /// <param name="source">The source to render.</param>
    private void UpdateContent(string? source)
    {
        var inlines = Inlines ??= [];
        inlines.Clear();
        if (string.IsNullOrEmpty(source))
        {
            return;
        }

        inlines.Add(new BbCodeRenderer(this).Render(new BbCodeParser(source, ResourceLimits ?? ControlResourceLimits.Default, true).Parse()));
    }
}
