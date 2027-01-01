// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class AsyncCommandButton
{
    /// <summary>Gets or sets the command state of the button. The default is <see cref="CommandButtonState.Idle"/>.</summary>
    public CommandButtonState State
    {
        get => (CommandButtonState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the command is running. The default is <see langword="false"/>.</summary>
    /// <remarks>Setting <see langword="true"/> changes <see cref="State"/> to executing. Setting <see langword="false"/> changes an executing state back to idle.
    /// Other states stay as they are.</remarks>
    public bool IsExecuting
    {
        get => (bool)GetValue(IsExecutingProperty);
        set => SetValue(IsExecutingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets how much of the command is done, from 0.0 to 1.0, or <see langword="null"/> when unknown.</summary>
    public double? Progress
    {
        get => (double?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    /// <summary>Gets or sets the text for templates to show while a command runs. The default is "Working...".</summary>
    public string? ExecutingText
    {
        get => (string?)GetValue(ExecutingTextProperty);
        set => SetValue(ExecutingTextProperty, value);
    }

    /// <summary>Gets or sets the text for templates to show when a command fails, or <see langword="null"/> for none.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }
}
