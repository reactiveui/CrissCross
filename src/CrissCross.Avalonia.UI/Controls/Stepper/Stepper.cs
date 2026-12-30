// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Data;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a workflow stepper or wizard-progress surface. A stepper shows the steps of a task and lets the user move between them.</summary>
[System.Diagnostics.DebuggerDisplay("Stepper: {State}")]
public class Stepper : global::Avalonia.Controls.ItemsControl
{
    /// <summary>Identifies the <see cref="State"/> styled property.</summary>
    public static readonly StyledProperty<StepperState?> StateProperty = AvaloniaProperty.Register<
        Stepper,
        StepperState?
    >(nameof(State));

    /// <summary>Identifies the <see cref="CurrentKey"/> styled property. It binds two ways by default.</summary>
    public static readonly StyledProperty<string?> CurrentKeyProperty = AvaloniaProperty.Register<Stepper, string?>(
        nameof(CurrentKey),
        defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="StepRequestedCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> StepRequestedCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(StepRequestedCommand));

    /// <summary>Identifies the <see cref="FinishCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> FinishCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(FinishCommand));

    /// <summary>Identifies the <see cref="CancelCommand"/> styled property.</summary>
    public static readonly StyledProperty<ICommand?> CancelCommandProperty = AvaloniaProperty.Register<
        Stepper,
        ICommand?
    >(nameof(CancelCommand));

    /// <summary>The command behind <see cref="PreviousStepCommand"/>.</summary>
    private readonly StateCommand _previousStepCommand;

    /// <summary>The command behind <see cref="NextStepCommand"/>.</summary>
    private readonly StateCommand _nextStepCommand;

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
        var commands = StepTransitions.CreateCommands(() => State, RequestStep);
        _previousStepCommand = commands.Previous;
        _nextStepCommand = commands.Next;
        JumpToStepCommand = new StepRequestCommand(RequestStep);
    }

    /// <summary>Gets or sets the shared stepper state that the control displays.</summary>
    /// <remarks>Setting this property also sets <see cref="CurrentKey"/> and the items source from the new state.</remarks>
    public StepperState? State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the currently requested step key. A step key is the text that identifies a step.</summary>
    public string? CurrentKey
    {
        get => GetValue(CurrentKeyProperty);
        set => SetValue(CurrentKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when the control requests a step transition. The command parameter is the step key.</summary>
    public ICommand? StepRequestedCommand
    {
        get => GetValue(StepRequestedCommandProperty);
        set => SetValue(StepRequestedCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to finish the workflow.</summary>
    public ICommand? FinishCommand
    {
        get => GetValue(FinishCommandProperty);
        set => SetValue(FinishCommandProperty, value);
    }

    /// <summary>Gets or sets the command invoked by consumers to cancel the workflow.</summary>
    public ICommand? CancelCommand
    {
        get => GetValue(CancelCommandProperty);
        set => SetValue(CancelCommandProperty, value);
    }

    /// <summary>Gets the command that requests the previous step. It can run only when the state allows a move back.</summary>
    public ICommand PreviousStepCommand => _previousStepCommand;

    /// <summary>Gets the command that requests the next step. It can run only when the state allows a move forward.</summary>
    public ICommand NextStepCommand => _nextStepCommand;

    /// <summary>Gets the command that requests a specific step key or descriptor. The parameter is a step key or a <see cref="StepDescriptor"/>.</summary>
    public ICommand JumpToStepCommand { get; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Stepper);

    /// <summary>Requests navigation to the specified step key.</summary>
    /// <param name="stepKey">
    /// The stable step key. Spaces at each end are ignored. Nothing happens when it is <see langword="null"/> or blank,
    /// when <see cref="State"/> has no such step, when the step is not available, or when it is another step and the
    /// current step may not be left.
    /// </param>
    /// <remarks>
    /// The method sets <see cref="CurrentKey"/>, runs the leave command of the step being left, then the enter command
    /// of the new step and <see cref="StepRequestedCommand"/>. Each command runs when it can.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RequestStep(string? stepKey) =>
        StepTransitions.Choose(State, CurrentKey, stepKey, key => CurrentKey = key, StepRequestedCommand);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property != StateProperty)
        {
            return;
        }

        var state = change.GetNewValue<StepperState?>();
        CurrentKey = state?.CurrentKey;
        ItemsSource = state?.Steps;
        StateCommand.RaiseAll(_previousStepCommand, _nextStepCommand);
    }
}
