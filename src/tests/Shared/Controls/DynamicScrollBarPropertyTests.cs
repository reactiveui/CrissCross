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

/// <summary>Checks the members of <c>DynamicScrollBar</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class DynamicScrollBarPropertyTests
#else
public sealed partial class DynamicScrollBarPropertyTests
#endif
{
    /// <summary>Verifies IsScrolling keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsScrolling_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollBar(),
            DynamicScrollBar.IsScrollingProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsScrolling = value,
            static owner => owner.IsScrolling)).IsTrue();

    /// <summary>Verifies IsInteracted keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsInteracted_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollBar(),
            DynamicScrollBar.IsInteractedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsInteracted = value,
            static owner => owner.IsInteracted)).IsTrue();

    /// <summary>Verifies Timeout keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timeout_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollBar(),
            DynamicScrollBar.TimeoutProperty,
            UiValues.Count,
            static (owner, value) => owner.Timeout = value,
            static owner => owner.Timeout)).IsTrue();
}
