// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>VirtualizingWrapPanel</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>Verifies CacheLength keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CacheLength_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.CacheLengthProperty,
            UiValues.Number,
            static (owner, value) => owner.CacheLength = value,
            static owner => owner.CacheLength)).IsTrue();

    /// <summary>Verifies CacheLengthUnit keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CacheLengthUnit_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.CacheLengthUnitProperty,
            Gen.Enum<VirtualizationCacheLengthUnit>(),
            static (owner, value) => owner.CacheLengthUnit = value,
            static owner => owner.CacheLengthUnit)).IsTrue();

    /// <summary>Verifies IsVirtualizing keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsVirtualizing_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.IsVirtualizingProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsVirtualizing = value,
            static owner => owner.IsVirtualizing)).IsTrue();

    /// <summary>Verifies MouseWheelDelta keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseWheelDelta_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.MouseWheelDeltaProperty,
            UiValues.Number,
            static (owner, value) => owner.MouseWheelDelta = value,
            static owner => owner.MouseWheelDelta)).IsTrue();

    /// <summary>Verifies MouseWheelDeltaItem keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseWheelDeltaItem_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.MouseWheelDeltaItemProperty,
            UiValues.Count,
            static (owner, value) => owner.MouseWheelDeltaItem = value,
            static owner => owner.MouseWheelDeltaItem)).IsTrue();

    /// <summary>Verifies ScrollLineDelta keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollLineDelta_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.ScrollLineDeltaProperty,
            UiValues.Number,
            static (owner, value) => owner.ScrollLineDelta = value,
            static owner => owner.ScrollLineDelta)).IsTrue();

    /// <summary>Verifies ScrollLineDeltaItem keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollLineDeltaItem_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.ScrollLineDeltaItemProperty,
            UiValues.Count,
            static (owner, value) => owner.ScrollLineDeltaItem = value,
            static owner => owner.ScrollLineDeltaItem)).IsTrue();

    /// <summary>Verifies ScrollUnit keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollUnit_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.ScrollUnitProperty,
            Gen.Enum<ScrollUnit>(),
            static (owner, value) => owner.ScrollUnit = value,
            static owner => owner.ScrollUnit)).IsTrue();
}
