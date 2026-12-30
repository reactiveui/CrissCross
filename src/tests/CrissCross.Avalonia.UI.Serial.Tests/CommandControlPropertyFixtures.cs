// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the command control tests share.</summary>
internal static class CommandControlPropertyFixtures
{
    /// <summary>The most items or pages generated.</summary>
    internal const int Most = 6;

    /// <summary>The page size a pager uses without any state.</summary>
    internal const int UsualPageSize = 20;

    /// <summary>The commands a range picker has.</summary>
    internal const int PickerCommands = 2;

    /// <summary>The days back the week preset reaches.</summary>
    internal const int Week = -7;

    /// <summary>The kind of step which cannot be entered.</summary>
    internal const int Unavailable = 1;

    /// <summary>The kind of step with a command.</summary>
    internal const int Commanded = 2;

    /// <summary>Checks one page command.</summary>
    /// <param name="pager">The pager.</param>
    /// <param name="command">The command.</param>
    /// <param name="can">Whether it should run.</param>
    /// <param name="page">The page it should ask for.</param>
    /// <returns><see langword="true"/> when it does as expected.</returns>
    internal static bool Moves(DataPager pager, ICommand command, bool can, int page)
    {
        if (command.CanExecute(null) != can)
        {
            return false;
        }

        if (!can)
        {
            return true;
        }

        command.Execute(null);
        return pager.CurrentRequest is { } request && request.PageIndex == page && request.SortDescending == pager.SortDescending;
    }

    /// <summary>Asks a stepper for steps and checks which it enters.</summary>
    /// <param name="kinds">For each step: available, unavailable, or available with a command.</param>
    /// <param name="current">The step it starts on.</param>
    /// <param name="asked">The step asked for, which may not exist.</param>
    /// <returns><see langword="true"/> when only available steps are entered.</returns>
    internal static bool Enters(int[] kinds, int current, int asked)
    {
        List<object?> entered = [];
        List<object?> requested = [];
        var list = new StepDescriptor[kinds.Length];
        for (var i = 0; i < kinds.Length; i++)
        {
            var options = new StepDescriptorOptions { IsEnabled = kinds[i] != Unavailable, EnterCommand = kinds[i] == Commanded ? new Recording(entered) : null };
            list[i] = new($"step{i}", $"Step {i}", options);
        }

        var stepper = new ExposedStepper { StepRequestedCommand = new Recording(requested), State = new(list, $"step{current}") };
        var isFilled = stepper.Items.Count == kinds.Length && stepper.CurrentKey == $"step{current}" && stepper.Key == typeof(Stepper);
        var kind = asked < kinds.Length ? kinds[asked] : Unavailable;
        var isAvailable = kind != Unavailable;
        List<object?> changes = [];
        stepper.JumpToStepCommand.CanExecuteChanged += (sender, _) => changes.Add(sender);
        var canJump = asked >= kinds.Length || stepper.JumpToStepCommand.CanExecute(list[asked]) == isAvailable;
        stepper.JumpToStepCommand.Execute($" step{asked} ");
        stepper.RequestStep(null);
        var isLanded = Every.One(
            stepper.CurrentKey == $"step{(isAvailable ? asked : current)}",
            requested.Count == (isAvailable ? 1 : 0),
            entered.Count == (kind == Commanded ? 1 : 0));
        stepper.State = new(list, $"step{current}");
        return Every.One(isFilled, canJump, changes.Count == 1, isLanded, StepsAside(stepper, kinds, current), stepper.Changes > 0);
    }

    /// <summary>Checks the neighbour commands of a stepper.</summary>
    /// <param name="stepper">The stepper, on the current step.</param>
    /// <param name="kinds">The kinds of step.</param>
    /// <param name="current">The current step.</param>
    /// <returns><see langword="true"/> when they move only to available steps.</returns>
    internal static bool StepsAside(Stepper stepper, int[] kinds, int current)
    {
        var canBack = current > 0 && kinds[current - 1] != Unavailable;
        var canForward = current < kinds.Length - 1 && kinds[current + 1] != Unavailable;
        var isAllowed = stepper.PreviousStepCommand.CanExecute(null) == canBack && stepper.NextStepCommand.CanExecute(null) == canForward;
        if (canForward)
        {
            stepper.NextStepCommand.Execute(null);
        }

        var isMoved = !canForward || stepper.CurrentKey == $"step{current + 1}";
        stepper.CurrentKey = $"step{current}";
        stepper.State = new(stepper.State!.Steps, $"step{current}");
        if (canBack)
        {
            stepper.PreviousStepCommand.Execute(null);
        }

        return Every.One(isAllowed, isMoved, !canBack || stepper.CurrentKey == $"step{current - 1}");
    }

    /// <summary>A command which records each parameter it runs with.</summary>
    /// <param name="runs">The parameters.</param>
    [System.Diagnostics.DebuggerDisplay("Recording: {runs.Count}")]
    internal sealed class Recording(List<object?> runs) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => runs.Add(parameter);
    }

    /// <summary>A clock stopped at one time.</summary>
    /// <param name="now">The time.</param>
    [System.Diagnostics.DebuggerDisplay("Clock: {LocalTimeZone}")]
    internal sealed class Clock(DateTimeOffset now) : TimeProvider
    {
        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override DateTimeOffset GetUtcNow() => now;
    }

    /// <summary>A pager which counts changes of its state.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPager")]
    internal sealed class ExposedPager : DataPager
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == PaginationStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A filter panel which counts changes of its state.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPanel")]
    internal sealed class ExposedPanel : DataFilterPanel
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == FilterStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A property grid which counts changes of its state.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedGrid")]
    internal sealed class ExposedGrid : PropertyGridLite
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == InspectorStateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A range picker which counts changes of its ends.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedPicker")]
    internal sealed class ExposedPicker : DateTimeRangePicker
    {
        /// <summary>Gets the changes of the ends.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == StartProperty || change.Property == EndProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }

    /// <summary>A stepper which counts changes of its state and shows its theme key.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedStepper")]
    internal sealed class ExposedStepper : Stepper
    {
        /// <summary>Gets the changes of state.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets the key its theme is found by.</summary>
        internal Type Key => StyleKeyOverride;

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == StateProperty)
            {
                Changes++;
            }

            base.OnPropertyChanged(change);
        }
    }
}
