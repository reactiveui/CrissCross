// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ProgressRing = CrissCross.Reactive.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ProgressRing = CrissCross.WinUI.UI.Controls.ProgressRing;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ProgressRing</c>.</summary>
public sealed class ProgressRingPropertyTests
{
    /// <summary>Verifies progress past either end draws a whole circle or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_OutsideItsRangeDrawsAWholeOrNoArc()
    {
        const double Below = -10D;
        const double Above = 150D;
        const double Full = 100D;
        var ring = new ProgressRing { Progress = Above };
        var above = ring.EngAngle;
        ring.Progress = Full;
        var full = ring.EngAngle;
        ring.Progress = Below;
        const double Tolerance = 0.001D;
        await Assert.That(Math.Abs(above - full) < Tolerance && full > 0 && Math.Abs(ring.EngAngle) < Tolerance).IsTrue();
    }

    /// <summary>Verifies Progress keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProgressRing(),
            ProgressRing.ProgressProperty,
            UiValues.Number,
            static (owner, value) => owner.Progress = value,
            static owner => owner.Progress)).IsTrue();

    /// <summary>Verifies IsIndeterminate keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsIndeterminate_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProgressRing(),
            ProgressRing.IsIndeterminateProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsIndeterminate = value,
            static owner => owner.IsIndeterminate)).IsTrue();

    /// <summary>Verifies IsActive keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProgressRing(),
            ProgressRing.IsActiveProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsActive = value,
            static owner => owner.IsActive)).IsTrue();

    /// <summary>Verifies EngAngle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EngAngle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProgressRing(),
            ProgressRing.EngAngleProperty,
            UiValues.Number,
            static (owner, value) => owner.EngAngle = value,
            static owner => owner.EngAngle)).IsTrue();

    /// <summary>Verifies progress changes leave the indeterminate arc's fixed angle alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndeterminateAngle_DoesNotFollowTheProgress() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProgressRing(),
            Gen.Select(UiValues.Number, UiValues.Flag, static (progress, indeterminate) => new RingState(progress, indeterminate)),
            static (owner, state) =>
            {
                var before = owner.IndeterminateAngle;
                owner.Progress = state.Progress;
                owner.IsIndeterminate = state.Indeterminate;
                const double Tolerance = 1e-9;
                return Math.Abs(owner.IndeterminateAngle - before) < Tolerance
                    && owner.GetValue(ProgressRing.IndeterminateAngleProperty) is double stored
                    && Math.Abs(stored - before) < Tolerance;
            })).IsTrue();

    /// <summary>Verifies CoverRingVisibility keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoverRingVisibility_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProgressRing(),
            ProgressRing.CoverRingVisibilityProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.CoverRingVisibility = value,
            static owner => owner.CoverRingVisibility)).IsTrue();

    /// <summary>The values given to a ring.</summary>
    /// <param name="Progress">The progress.</param>
    /// <param name="Indeterminate">Whether the ring spins.</param>
    private readonly record struct RingState(double Progress, bool Indeterminate);
}
