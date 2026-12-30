// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Arc</c>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>Verifies StartAngle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartAngle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Arc(),
            Arc.StartAngleProperty,
            UiValues.Number,
            static (owner, value) => owner.StartAngle = value,
            static owner => owner.StartAngle)).IsTrue();

    /// <summary>Verifies EndAngle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndAngle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Arc(),
            Arc.EndAngleProperty,
            UiValues.Number,
            static (owner, value) => owner.EndAngle = value,
            static owner => owner.EndAngle)).IsTrue();

    /// <summary>Verifies SweepDirection keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SweepDirection_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Arc(),
            Arc.SweepDirectionProperty,
            Gen.Enum<SweepDirection>(),
            static (owner, value) => owner.SweepDirection = value,
            static owner => owner.SweepDirection)).IsTrue();
}
