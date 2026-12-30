// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a workflow stepper or wizard-progress surface.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Stepper : ItemsControl
{
    /// <summary>Property for <see cref="CurrentKey"/>.</summary>
    public static readonly DependencyProperty CurrentKeyProperty = DependencyProperty.Register(
        nameof(CurrentKey),
        typeof(string),
        typeof(Stepper),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
        var commands = StepTransitions.CreateCommands(() => State, RequestStep);
        _previousStepCommand = commands.Previous;
        _nextStepCommand = commands.Next;
        JumpToStepCommand = new StepRequestCommand(RequestStep);
    }

    /// <summary>Requests navigation to the specified step key.</summary>
    /// <param name="stepKey">The stable step key.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RequestStep(string? stepKey) =>
        ChooseStep(this, stepKey, static (target, property, value) => target.SetCurrentValue(property, value));

    /// <summary>Copies the current key and step list from the new state into the control, or clears them when there is no state.</summary>
    /// <param name="dependencyObject">The stepper whose state changed.</param>
    /// <param name="args">The change data that supplies the new state, if any.</param>
    private static void OnStateChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var stepper = (Stepper)dependencyObject;
        var state = (StepperState?)args.NewValue;
        stepper.SetCurrentValue(CurrentKeyProperty, state?.CurrentKey);
        stepper.SetCurrentValue(ItemsSourceProperty, state?.Steps);
        StateCommand.RaiseAll(stepper._previousStepCommand, stepper._nextStepCommand);
    }
}
