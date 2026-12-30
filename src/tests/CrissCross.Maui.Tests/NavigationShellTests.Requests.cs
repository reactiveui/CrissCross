// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Exercises the routed navigation requests of the MAUI navigation shell.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>Verifies a reset to a view model that no view is registered for preserves the history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateAndReset_WithUnresolvedViewModel_PreservesExistingHistory()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var viewModel = new UnregisteredViewModel();
        shell.NavigationStack.Add(typeof(NavigationShell));
        shell.NavigationStack.Add(typeof(NavigationShellTests));

        shell.NavigateAndReset(viewModel, contract: null, parameter: null);

        await Assert.That(ShellHarness.History(shell))
            .IsEqualTo(ShellHarness.Describe([typeof(NavigationShell), typeof(NavigationShellTests)]));
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(shell.CanNavigateBack).IsFalse();
    }
}
