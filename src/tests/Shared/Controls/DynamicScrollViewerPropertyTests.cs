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

/// <summary>Checks the members of <c>DynamicScrollViewer</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class DynamicScrollViewerPropertyTests
#else
public sealed partial class DynamicScrollViewerPropertyTests
#endif
{
    /// <summary>Verifies IsScrollingVertically keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsScrollingVertically_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollViewer(),
            DynamicScrollViewer.IsScrollingVerticallyProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsScrollingVertically = value,
            static owner => owner.IsScrollingVertically)).IsTrue();

    /// <summary>Verifies IsScrollingHorizontally keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsScrollingHorizontally_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollViewer(),
            DynamicScrollViewer.IsScrollingHorizontallyProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsScrollingHorizontally = value,
            static owner => owner.IsScrollingHorizontally)).IsTrue();

    /// <summary>Verifies MinimalChange keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinimalChange_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollViewer(),
            DynamicScrollViewer.MinimalChangeProperty,
            UiValues.Number,
            static (owner, value) => owner.MinimalChange = value,
            static owner => owner.MinimalChange)).IsTrue();

    /// <summary>Verifies Timeout keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timeout_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DynamicScrollViewer(),
            DynamicScrollViewer.TimeoutProperty,
            UiValues.Count,
            static (owner, value) => owner.Timeout = value,
            static owner => owner.Timeout)).IsTrue();
}
