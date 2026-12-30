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

/// <summary>Checks the members of <c>PropertyGridLite</c>.</summary>
public sealed class PropertyGridLitePropertyTests
{
    /// <summary>Verifies InspectorState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InspectorState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new PropertyGridLite(),
            PropertyGridLite.InspectorStateProperty,
            static owner => owner.InspectorState)).IsTrue();

    /// <summary>Verifies SearchText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PropertyGridLite(),
            PropertyGridLite.SearchTextProperty,
            UiValues.Text,
            static (owner, value) => owner.SearchText = value,
            static owner => owner.SearchText!)).IsTrue();

    /// <summary>Verifies CommitChangesCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommitChangesCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PropertyGridLite(),
            PropertyGridLite.CommitChangesCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.CommitChangesCommand = value,
            static owner => owner.CommitChangesCommand!)).IsTrue();

    /// <summary>Verifies ResetChangesCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetChangesCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new PropertyGridLite(),
            PropertyGridLite.ResetChangesCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ResetChangesCommand = value,
            static owner => owner.ResetChangesCommand!)).IsTrue();

    /// <summary>Commit and reset commands that refuse, or are missing, are not run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommitAndReset_DoNotRunARefusingCommand()
    {
        var runs = 0;
        var grid = new PropertyGridLite();
        grid.CommitChanges();
        grid.ResetChanges();
        var refusing = new RefusingCommand(() => runs++);
        grid.CommitChangesCommand = refusing;
        grid.ResetChangesCommand = refusing;
        grid.CommitChanges();
        grid.ResetChanges();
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
