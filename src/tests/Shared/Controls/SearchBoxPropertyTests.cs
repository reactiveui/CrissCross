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

/// <summary>Checks the members of <c>SearchBox</c>.</summary>
public sealed class SearchBoxPropertyTests
{
    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SearchBox(),
            SearchBox.TextProperty,
            UiValues.Text,
            static (owner, value) => owner.Text = value,
            static owner => owner.Text!)).IsTrue();

    /// <summary>Verifies PlaceholderText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SearchBox(),
            SearchBox.PlaceholderTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PlaceholderText = value,
            static owner => owner.PlaceholderText!)).IsTrue();

    /// <summary>Verifies QueryState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SearchBox(),
            SearchBox.QueryStateProperty,
            ObjectValues.Queries,
            static (owner, value) => owner.QueryState = value,
            static owner => owner.QueryState)).IsTrue();

    /// <summary>Verifies SearchCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SearchBox(),
            SearchBox.SearchCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.SearchCommand = value,
            static owner => owner.SearchCommand!)).IsTrue();

    /// <summary>Verifies ClearCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SearchBox(),
            SearchBox.ClearCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.ClearCommand = value,
            static owner => owner.ClearCommand!)).IsTrue();
}
