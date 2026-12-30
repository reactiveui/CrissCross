// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Verifies FilterState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DataFilterPanel(),
            DataFilterPanel.FilterStateProperty,
            static owner => owner.FilterState)).IsTrue();

    /// <summary>Verifies SearchText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.SearchTextProperty,
            UiValues.Text,
            static (owner, value) => owner.SearchText = value,
            static owner => owner.SearchText!)).IsTrue();

    /// <summary>Verifies ResultCount keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResultCount_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.ResultCountProperty,
            UiValues.Count.Nullable(),
            static (owner, value) => owner.ResultCount = value,
            static owner => owner.ResultCount)).IsTrue();

    /// <summary>Verifies SubmittedQueryState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubmittedQueryState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DataFilterPanel(),
            DataFilterPanel.SubmittedQueryStateProperty,
            static owner => owner.SubmittedQueryState)).IsTrue();

    /// <summary>Verifies ApplyFiltersCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFiltersCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.ApplyFiltersCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ApplyFiltersCommand = value,
            static owner => owner.ApplyFiltersCommand!)).IsTrue();

    /// <summary>Verifies ClearFiltersCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearFiltersCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.ClearFiltersCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ClearFiltersCommand = value,
            static owner => owner.ClearFiltersCommand!)).IsTrue();

    /// <summary>Verifies AddFilterCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddFilterCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.AddFilterCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.AddFilterCommand = value,
            static owner => owner.AddFilterCommand!)).IsTrue();

    /// <summary>Verifies RemoveFilterCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFilterCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataFilterPanel(),
            DataFilterPanel.RemoveFilterCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.RemoveFilterCommand = value,
            static owner => owner.RemoveFilterCommand!)).IsTrue();

    /// <summary>A clear command that refuses, or is missing, is not run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearFilters_DoesNotRunARefusingCommand()
    {
        var runs = 0;
        var panel = new DataFilterPanel();
        panel.ClearFilters();
        panel.ClearFiltersCommand = new RefusingCommand(() => runs++);
        panel.ClearFilters();
        await Assert.That(runs == 0).IsTrue();
    }

    /// <summary>A command that never runs.</summary>
    /// <param name="run">Run if the command is executed.</param>
    private sealed class RefusingCommand(Action run) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => false;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => run();
    }
}
