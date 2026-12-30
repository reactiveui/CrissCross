// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class Stepper
{
    /// <summary>Property for <see cref="State"/>.</summary>
    public static readonly DependencyProperty StateProperty = DependencyProperty.Register(
        nameof(State),
        typeof(StepperState),
        typeof(Stepper),
        new(null, OnStateChanged));

    /// <summary>Property for <see cref="StepRequestedCommand"/>.</summary>
    public static readonly DependencyProperty StepRequestedCommandProperty = DependencyProperty.Register(
        nameof(StepRequestedCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>Property for <see cref="FinishCommand"/>.</summary>
    public static readonly DependencyProperty FinishCommandProperty = DependencyProperty.Register(
        nameof(FinishCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>Property for <see cref="CancelCommand"/>.</summary>
    public static readonly DependencyProperty CancelCommandProperty = DependencyProperty.Register(
        nameof(CancelCommand),
        typeof(ICommand),
        typeof(Stepper),
        new(null));

    /// <summary>The command behind <see cref="PreviousStepCommand"/>.</summary>
    private readonly StateCommand _previousStepCommand;

    /// <summary>The command behind <see cref="NextStepCommand"/>.</summary>
    private readonly StateCommand _nextStepCommand;

    /// <summary>Gets or sets the shared stepper state projected by the control.</summary>
    public StepperState? State
    {
        get => (StepperState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the currently requested step key.</summary>
    public string? CurrentKey
    {
        get => (string?)GetValue(CurrentKeyProperty);
        set => SetValue(CurrentKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when the control requests a step transition.</summary>
    public ICommand? StepRequestedCommand
    {
        get => (ICommand?)GetValue(StepRequestedCommandProperty);
        set => SetValue(StepRequestedCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to finish the workflow.</summary>
    public ICommand? FinishCommand
    {
        get => (ICommand?)GetValue(FinishCommandProperty);
        set => SetValue(FinishCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to cancel the workflow.</summary>
    public ICommand? CancelCommand
    {
        get => (ICommand?)GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    /// <summary>Gets the command that requests the previous step.</summary>
    public ICommand PreviousStepCommand => _previousStepCommand;

    /// <summary>Gets the command that requests the next step.</summary>
    public ICommand NextStepCommand => _nextStepCommand;

    /// <summary>Gets the command that requests a specific step key or descriptor.</summary>
    public ICommand JumpToStepCommand { get; }

    /// <summary>Moves to an available step, running the leave, enter and step requested commands.</summary>
    /// <param name="stepper">The stepper that received the request.</param>
    /// <param name="stepKey">The stable step key. Spaces around it are ignored.</param>
    /// <param name="store">How the platform stores a value the control sets itself.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ChooseStep(Stepper stepper, string? stepKey, Action<DependencyObject, DependencyProperty, object> store) =>
        StepTransitions.Choose(stepper.State, stepper.CurrentKey, stepKey, key => store(stepper, CurrentKeyProperty, key), stepper.StepRequestedCommand);
}
