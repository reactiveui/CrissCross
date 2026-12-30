// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a command button intended for cancellation-aware asynchronous command execution.</summary>
[System.Diagnostics.DebuggerDisplay("AsyncCommandButton: {State}")]
public partial class AsyncCommandButton : global::Avalonia.Controls.Button, IInteractiveButton, ICommandStateButton
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly StyledProperty<CommandButtonState> StateProperty = CommandButton.StateProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly StyledProperty<bool> IsExecutingProperty = CommandButton.IsExecutingProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly StyledProperty<double?> ProgressProperty = CommandButton.ProgressProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly StyledProperty<object?> ExecutingContentProperty = CommandButton.ExecutingContentProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly StyledProperty<object?> ErrorContentProperty = CommandButton.ErrorContentProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = Button.IconProperty.AddOwner<AsyncCommandButton>(new(coerce: IconElement.Coerce));

    /// <summary>Property for <see cref="Appearance"/>.</summary>
    public static readonly StyledProperty<ControlAppearance> AppearanceProperty = Button.AppearanceProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="MouseOverBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBackgroundProperty = Button.MouseOverBackgroundProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="MouseOverBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverBorderBrushProperty = Button.MouseOverBorderBrushProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="MouseOverForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> MouseOverForegroundProperty = Button.MouseOverForegroundProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="PressedForeground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedForegroundProperty = Button.PressedForegroundProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="PressedBackground"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBackgroundProperty = Button.PressedBackgroundProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="PressedBorderBrush"/>.</summary>
    public static readonly StyledProperty<IBrush?> PressedBorderBrushProperty = Button.PressedBorderBrushProperty.AddOwner<AsyncCommandButton>();

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static new readonly StyledProperty<CornerRadius> CornerRadiusProperty = Button.CornerRadiusProperty.AddOwner<AsyncCommandButton>();
}
