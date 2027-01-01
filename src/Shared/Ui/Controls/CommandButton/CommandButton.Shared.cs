// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class CommandButton
{
    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly DependencyProperty IsExecutingProperty = DependencyProperty.Register(
        nameof(IsExecuting),
        typeof(bool),
        typeof(CommandButton),
        new(false, OnIsExecutingChanged));

    /// <summary>Gets or sets the command execution state displayed by the button.</summary>
    /// <value>The displayed state. The default is idle.</value>
    public CommandButtonState State
    {
        get => (CommandButtonState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the command is executing.</summary>
    /// <remarks>Changing this property to true sets the displayed state to executing. Changing it to false does not reset the displayed state.</remarks>
    public bool IsExecuting
    {
        get => (bool)GetValue(IsExecutingProperty);
        set => SetValue(IsExecutingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the fraction of work completed.</summary>
    /// <value>A fraction from 0 to 1, or null when no progress value is available.</value>
    public double? Progress
    {
        get => (double?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Gets or sets the content shown while the command is executing.</summary>
    /// <value>The content to display during execution. The default is <c>Working...</c>.</value>
    public object? ExecutingContent
    {
        get => GetValue(ExecutingContentProperty);
        set => SetValue(ExecutingContentProperty, value);
    }

    /// <summary>Gets or sets the content shown for a failed command.</summary>
    /// <value>The failure content, or null to leave it unset.</value>
    public object? ErrorContent
    {
        get => GetValue(ErrorContentProperty);
        set => SetValue(ErrorContentProperty, value);
    }
}
