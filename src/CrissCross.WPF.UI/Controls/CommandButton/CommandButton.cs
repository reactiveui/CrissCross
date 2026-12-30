// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a command's state, progress, and error content on a button.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class CommandButton : System.Windows.Controls.Button, IStyledButton, ICommandStateControl
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(CommandButtonState),
        typeof(CommandButton),
        new(CommandButtonState.Idle));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress),
        typeof(double?),
        typeof(CommandButton),
        new(null));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly DependencyProperty ExecutingContentProperty = DependencyProperty.Register(
        nameof(ExecutingContent),
        typeof(object),
        typeof(CommandButton),
        new("Working..."));

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly DependencyProperty ErrorContentProperty = DependencyProperty.Register(
        nameof(ErrorContent),
        typeof(object),
        typeof(CommandButton),
        new(null));

    /// <summary>Switches the button to the executing state when execution starts, and back to idle when it stops.</summary>
    /// <param name="dependencyObject">The object that received the change. The callback acts only on command buttons.</param>
    /// <param name="args">The property change data that indicates whether the command is executing.</param>
    private static void OnIsExecutingChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var button = (CommandButton)dependencyObject;
        button.SetCurrentValue(StateProperty, CommandButtonTransitions.Next((bool)args.NewValue, button.State));
    }
}
