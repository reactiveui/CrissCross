// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the members of <c>FilterBar</c>.</summary>
public sealed class FilterBarPropertyTests
{
    /// <summary>Verifies QueryState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FilterBar(),
            FilterBar.QueryStateProperty,
            ObjectValues.Queries,
            static (owner, value) => owner.QueryState = value,
            static owner => owner.QueryState)).IsTrue();

    /// <summary>Verifies RemoveFilterCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFilterCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FilterBar(),
            FilterBar.RemoveFilterCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.RemoveFilterCommand = value,
            static owner => owner.RemoveFilterCommand!)).IsTrue();

    /// <summary>Verifies ClearAllCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearAllCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FilterBar(),
            FilterBar.ClearAllCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ClearAllCommand = value,
            static owner => owner.ClearAllCommand!)).IsTrue();

    /// <summary>A filter bar accepts its query being cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryState_CanBeCleared()
    {
        var bar = new FilterBar { QueryState = new("query") };
        bar.QueryState = null;
        await Assert.That(bar.QueryState is null).IsTrue();
    }
}
