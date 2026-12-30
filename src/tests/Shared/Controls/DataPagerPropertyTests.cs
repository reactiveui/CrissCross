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

/// <summary>Checks the members of <c>DataPager</c>.</summary>
public sealed partial class DataPagerPropertyTests
{
    /// <summary>Verifies PaginationState reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaginationState_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DataPager(),
            DataPager.PaginationStateProperty,
            static owner => owner.PaginationState)).IsTrue();

    /// <summary>Verifies CurrentRequest reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentRequest_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DataPager(),
            DataPager.CurrentRequestProperty,
            static owner => owner.CurrentRequest)).IsTrue();

    /// <summary>Verifies PageRequestCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageRequestCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataPager(),
            DataPager.PageRequestCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.PageRequestCommand = value,
            static owner => owner.PageRequestCommand!)).IsTrue();

    /// <summary>Verifies SortKey keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortKey_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataPager(),
            DataPager.SortKeyProperty,
            UiValues.Text,
            static (owner, value) => owner.SortKey = value,
            static owner => owner.SortKey!)).IsTrue();

    /// <summary>Verifies SortDescending keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortDescending_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataPager(),
            DataPager.SortDescendingProperty,
            UiValues.Flag,
            static (owner, value) => owner.SortDescending = value,
            static owner => owner.SortDescending)).IsTrue();

    /// <summary>Verifies QueryState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DataPager(),
            DataPager.QueryStateProperty,
            ObjectValues.Queries,
            static (owner, value) => owner.QueryState = value,
            static owner => owner.QueryState)).IsTrue();
}
