// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>The model of the navigation history used by the property tests.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>How much more often an operation that keeps the shell running is chosen than one that ends it.</summary>
    private const int RunningWeight = 30;

    /// <summary>Generates a view contract, including none and an empty one.</summary>
    private static readonly Gen<string?> _contract = Gen.OneOf(
        Gen.Const(static () => (string?)null),
        Gen.String[Gen.Char.AlphaNumeric, 0, 12].Select(static text => (string?)text));

    /// <summary>The operations the history model applies.</summary>
    private enum Operation
    {
        /// <summary>Navigate with a compile time typed view model.</summary>
        NavigateTyped = 0,

        /// <summary>Navigate with a view model typed only at run time.</summary>
        NavigateRuntime = 1,

        /// <summary>Navigate with a resolved view.</summary>
        NavigateResolved = 2,

        /// <summary>Reset with a compile time typed view model.</summary>
        ResetTyped = 3,

        /// <summary>Reset with a view model typed only at run time.</summary>
        ResetRuntime = 4,

        /// <summary>Reset with a resolved view.</summary>
        ResetResolved = 5,

        /// <summary>Navigate back.</summary>
        GoBack = 6,

        /// <summary>Refresh the shell.</summary>
        Refresh = 7,

        /// <summary>Clear the history.</summary>
        Clear = 8,

        /// <summary>Turn back navigation on or off.</summary>
        ToggleBack = 9,

        /// <summary>Set the shell up again.</summary>
        Setup = 10,

        /// <summary>Dispose the shell.</summary>
        Dispose = 11,

        /// <summary>Call the protected release method with managed resources.</summary>
        ReleaseManaged = 12,

        /// <summary>Call the protected release method without managed resources.</summary>
        ReleaseUnmanaged = 13,
    }

    /// <summary>Generates one operation with its arguments. Operations that end the shell are rare, so most sequences run on.</summary>
    /// <returns>The generator.</returns>
    private static Gen<Step> Steps()
    {
        var operation = Weighted.Choose(
            Weighted.Of(RunningWeight, Gen.Int[(int)Operation.NavigateTyped, (int)Operation.Setup].Select(static value => (Operation)value)),
            Weighted.Of(1, Gen.Int[(int)Operation.Dispose, (int)Operation.ReleaseUnmanaged].Select(static value => (Operation)value)));
        return Gen.Select(operation, _contract, _parameter, Gen.Bool, static (kind, contract, parameter, other) => new Step(kind, contract, parameter, other));
    }

    /// <summary>One operation and the arguments it is given.</summary>
    /// <param name="Kind">The operation.</param>
    /// <param name="Contract">The view contract.</param>
    /// <param name="Parameter">The navigation parameter.</param>
    /// <param name="UseOtherViewModel">Whether to navigate to the second view model kind.</param>
    private readonly record struct Step(Operation Kind, string? Contract, object? Parameter, bool UseOtherViewModel);

    /// <summary>Drives a shell and a list of view models with the same operations.</summary>
    private sealed class HistoryModel
    {
        /// <summary>The expected history, oldest first.</summary>
        private readonly List<RecordingViewModel> _expected = [];

        /// <summary>The view models the shell reported as current.</summary>
        private readonly List<INotifiyRoutableViewModel> _current = [];

        /// <summary>The view models expected to have been reported.</summary>
        private readonly List<INotifiyRoutableViewModel> _expectedCurrent = [];

        /// <summary>The contracts the view locator is expected to have been asked for.</summary>
        private readonly List<string?> _expectedContracts = [];

        /// <summary>The view locator of the shell.</summary>
        private readonly RecordingViewLocator _locator = new();

        /// <summary>The name of the shell.</summary>
        private readonly string _name = ShellHarness.NewShellName();

        /// <summary>The last back state the shell published.</summary>
        private bool? _published;

        /// <summary>The target of the latest accepted request.</summary>
        private IRxObject? _requested;

        /// <summary>The view model on screen, which clearing the history does not remove.</summary>
        private RecordingViewModel? _shown;

        /// <summary>Whether the shell has been disposed.</summary>
        private bool _ended;

        /// <summary>Runs the operations against a new shell.</summary>
        /// <param name="steps">The operations.</param>
        /// <returns>Whether the shell always agreed with the list.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool RunOnNewShell(Step[] steps) => new HistoryModel().Run(steps);

        /// <summary>Runs the operations and compares the shell with the list after each one.</summary>
        /// <param name="steps">The operations.</param>
        /// <returns>Whether the shell always agreed with the list.</returns>
        private bool Run(Step[] steps)
        {
            using var shell = new NavigationShellProbe { Name = _name, ViewLocator = _locator };
            shell.Setup();
            using var back = shell.CanNavigateBackObservable.Subscribe(value => _published = value);
            using var targets = shell.CurrentViewModel.Subscribe(_current.Add);
            foreach (var step in steps)
            {
                if (!Apply(shell, step) || !Matches(shell))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Compares everything the shell exposes with the list.</summary>
        /// <param name="shell">The shell.</param>
        /// <returns>Whether they agree.</returns>
        private bool Matches(NavigationShell shell)
        {
            var types = new List<Type?>(_expected.Count);
            foreach (var item in _expected)
            {
                types.Add(item.GetType());
            }

            return ShellHarness.History(shell) == ShellHarness.Describe(types)
                && _current.SequenceEqual(_expectedCurrent)
                && _locator.Contracts.SequenceEqual(_expectedContracts)
                && ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(_name) != _ended;
        }

        /// <summary>Applies one operation to the shell and the list.</summary>
        /// <param name="shell">The shell.</param>
        /// <param name="step">The operation.</param>
        /// <returns>Whether the direct results of the operation were as expected.</returns>
        private bool Apply(NavigationShellProbe shell, in Step step)
        {
            switch (step.Kind)
            {
                case <= Operation.ResetResolved:
                    return Forward(shell, step);
                case Operation.GoBack:
                    return GoBack(shell, step.Parameter);
                case Operation.Refresh:
                    {
                        shell.Refresh();
                        if (!_ended && shell.NavigateBackIsEnabled == false && _expected.Count > 1)
                        {
                            _expected.RemoveRange(0, _expected.Count - 1);
                        }

                        return true;
                    }

                case Operation.Clear:
                    {
                        shell.ClearHistory();
                        _expected.Clear();
                        return true;
                    }

                case Operation.ToggleBack:
                    {
                        shell.NavigateBackIsEnabled = shell.NavigateBackIsEnabled != true;
                        return true;
                    }

                case Operation.Setup:
                    return SetUp(shell);
                default:
                    {
                        End(shell, step.Kind);
                        return true;
                    }
            }
        }

        /// <summary>Sets the shell up again, which a disposed shell refuses.</summary>
        /// <param name="shell">The shell.</param>
        /// <returns>Whether the shell refused exactly when it was disposed.</returns>
        private bool SetUp(NavigationShell shell)
        {
            try
            {
                shell.Setup();
                return !_ended;
            }
            catch (ObjectDisposedException)
            {
                return _ended;
            }
        }

        /// <summary>Disposes or releases the shell.</summary>
        /// <param name="shell">The shell.</param>
        /// <param name="operation">Which way to do it.</param>
        private void End(NavigationShellProbe shell, Operation operation)
        {
            if (operation == Operation.Dispose)
            {
                shell.Dispose();
            }
            else
            {
                shell.Release(operation == Operation.ReleaseManaged);
            }

            if (operation == Operation.ReleaseUnmanaged)
            {
                return;
            }

            _ended = true;
            _requested = null;
        }

        /// <summary>Makes a forward or reset request and checks what the view models and back state received.</summary>
        /// <param name="shell">The shell.</param>
        /// <param name="step">The request.</param>
        /// <returns>Whether the results are as expected.</returns>
        private bool Forward(NavigationShell shell, in Step step)
        {
            RecordingViewModel viewModel = step.UseOtherViewModel ? new OtherViewModel() : new TestViewModel();
            switch (step.Kind)
            {
                case Operation.NavigateTyped:
                    {
                        shell.Navigate(viewModel, step.Contract, step.Parameter);
                        _expectedContracts.Add(step.Contract);
                        break;
                    }

                case Operation.NavigateRuntime:
                    {
                        shell.Navigate((IRxObject)viewModel, step.Contract, step.Parameter);
                        _expectedContracts.Add(step.Contract);
                        break;
                    }

                case Operation.NavigateResolved:
                    {
                        shell.Navigate(new(viewModel, new PlainView(), step.Contract, step.Parameter, NavigationType.New));
                        break;
                    }

                case Operation.ResetTyped:
                    {
                        shell.NavigateAndReset(viewModel, step.Contract, step.Parameter);
                        _expectedContracts.Add(step.Contract);
                        break;
                    }

                case Operation.ResetRuntime:
                    {
                        shell.NavigateAndReset((IRxObject)viewModel, step.Contract, step.Parameter);
                        _expectedContracts.Add(step.Contract);
                        break;
                    }

                default:
                    {
                        shell.NavigateAndReset(new(viewModel, new PlainView(), step.Contract, step.Parameter, NavigationType.New));
                        break;
                    }
            }

            if (_ended)
            {
                return viewModel.Arrivals.Count == 0;
            }

            if (step.Kind >= Operation.ResetTyped)
            {
                _expected.Clear();
            }

            _expected.Add(viewModel);
            return Arrived(shell, viewModel, step.Parameter);
        }

        /// <summary>Asks the shell to go back and predicts the result.</summary>
        /// <param name="shell">The shell.</param>
        /// <param name="parameter">The navigation parameter.</param>
        /// <returns>Whether the returned view model, the parameter and the back state are as expected.</returns>
        private bool GoBack(NavigationShell shell, object? parameter)
        {
            if (_ended || shell.NavigateBackIsEnabled != true || _expected.Count <= 1)
            {
                return ReferenceEquals(shell.NavigateBack(parameter), _requested) && (_ended || BackStateMatches(shell));
            }

            _expected.RemoveAt(_expected.Count - 1);
            var target = _expected[_expected.Count - 1];
            var returned = shell.NavigateBack(parameter);
            return ReferenceEquals(returned, target) && Arrived(shell, target, parameter);
        }

        /// <summary>Records an accepted request and checks both view models received its parameter.</summary>
        /// <param name="shell">The shell.</param>
        /// <param name="target">The view model now on screen.</param>
        /// <param name="parameter">The navigation parameter.</param>
        /// <returns>Whether the results are as expected.</returns>
        private bool Arrived(NavigationShell shell, RecordingViewModel target, object? parameter)
        {
            var left = _shown;
            _shown = target;
            _requested = target;
            _expectedCurrent.Add(target);
            return target.Arrivals.Count > 0
                && ReferenceEquals(target.Arrivals[target.Arrivals.Count - 1], parameter)
                && (left is null || (left.Departures.Count > 0 && ReferenceEquals(left.Departures[left.Departures.Count - 1], parameter)))
                && BackStateMatches(shell);
        }

        /// <summary>Checks the property and the published value against the list.</summary>
        /// <param name="shell">The shell.</param>
        /// <returns>Whether both report whether an earlier entry exists.</returns>
        private bool BackStateMatches(NavigationShell shell) =>
            shell.CanNavigateBack == _expected.Count > 1 && _published == _expected.Count > 1;
    }
}
