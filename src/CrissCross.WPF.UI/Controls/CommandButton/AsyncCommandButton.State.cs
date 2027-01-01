// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The command state, shared with the command button.</content>
public partial class AsyncCommandButton
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = CommandButton.StateProperty.AddOwner(typeof(AsyncCommandButton));

    /// <summary>Property for <see cref="IsExecuting"/>.</summary>
    public static readonly DependencyProperty IsExecutingProperty = CommandButton.IsExecutingProperty.AddOwner(typeof(AsyncCommandButton), new(false, OnIsExecutingChanged));

    /// <summary>Property for <see cref="Progress"/>.</summary>
    public static readonly DependencyProperty ProgressProperty = CommandButton.ProgressProperty.AddOwner(typeof(AsyncCommandButton));

    /// <summary>Property for <see cref="ExecutingContent"/>.</summary>
    public static readonly DependencyProperty ExecutingContentProperty = CommandButton.ExecutingContentProperty.AddOwner(typeof(AsyncCommandButton));

    /// <summary>Property for <see cref="ErrorContent"/>.</summary>
    public static readonly DependencyProperty ErrorContentProperty = CommandButton.ErrorContentProperty.AddOwner(typeof(AsyncCommandButton));

    /// <summary>Gets or sets the state the button shows.</summary>
    public CommandButtonState State
    {
        get => (CommandButtonState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the command is running.</summary>
    public bool IsExecuting
    {
        get => (bool)GetValue(IsExecutingProperty);
        set => SetValue(IsExecutingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the progress from zero to one, or <see langword="null"/> for unknown progress.</summary>
    public double? Progress
    {
        get => (double?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Gets or sets the content shown while the command runs.</summary>
    public object? ExecutingContent
    {
        get => GetValue(ExecutingContentProperty);
        set => SetValue(ExecutingContentProperty, value);
    }

    /// <summary>Gets or sets the content shown after the command failed.</summary>
    public object? ErrorContent
    {
        get => GetValue(ErrorContentProperty);
        set => SetValue(ErrorContentProperty, value);
    }

    /// <summary>Shows the running state when execution starts, and goes back to idle when it stops.</summary>
    /// <param name="dependencyObject">The button.</param>
    /// <param name="args">The change.</param>
    private static void OnIsExecutingChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var button = (AsyncCommandButton)dependencyObject;
        button.SetCurrentValue(StateProperty, CrissCross.ControlRules.CommandButtonTransitions.Next((bool)args.NewValue, button.State));
    }
}
