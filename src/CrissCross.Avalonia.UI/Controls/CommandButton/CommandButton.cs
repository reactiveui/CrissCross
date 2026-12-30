// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using Avalonia;
using Avalonia.Media;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a command-aware button that can project execution state, progress, and error content.</summary>
[System.Diagnostics.DebuggerDisplay("CommandButton: {State}")]
public partial class CommandButton : global::Avalonia.Controls.Button, IInteractiveButton, ICommandStateButton
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly StyledProperty<CommandButtonState> StateProperty = AvaloniaProperty.Register<
        CommandButton,
        CommandButtonState
    >(nameof(State), CommandButtonState.Idle);

    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly StyledProperty<bool> IsExecutingProperty = AvaloniaProperty.Register<CommandButton, bool>(
        nameof(IsExecuting));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly StyledProperty<double?> ProgressProperty = AvaloniaProperty.Register<CommandButton, double?>(
        nameof(Progress));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly StyledProperty<object?> ExecutingContentProperty = AvaloniaProperty.Register<
        CommandButton,
        object?
    >(nameof(ExecutingContent), "Working...");

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly StyledProperty<object?> ErrorContentProperty = AvaloniaProperty.Register<
        CommandButton,
        object?
    >(nameof(ErrorContent));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = Button.IconProperty.AddOwner<CommandButton>(new(coerce: IconElement.Coerce));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = Button.AppearanceProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBackgroundProperty = Button.MouseOverBackgroundProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBorderBrushProperty = Button.MouseOverBorderBrushProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="MouseOverForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverForegroundProperty = Button.MouseOverForegroundProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedForegroundProperty = Button.PressedForegroundProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty = Button.PressedBackgroundProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty = Button.PressedBorderBrushProperty.AddOwner<CommandButton>();

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty = Button.CornerRadiusProperty.AddOwner<CommandButton>();
}
