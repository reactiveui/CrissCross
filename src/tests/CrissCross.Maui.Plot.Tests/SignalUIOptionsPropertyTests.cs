// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="SignalUIOptions"/>.</summary>
public sealed class SignalUIOptionsPropertyTests
{
    /// <summary>Checks each option keeps what it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepWhatTheyAreSetTo()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (autoScale, manualScale, ticks, hasFixed, hasCount) =>
        {
            using var fixedPoints = new Signal<bool>();
            using var count = new Signal<int>();
            var options = new SignalUIOptions
            {
                AutoScale = autoScale,
                ManualScale = manualScale,
                Ticks = ticks,
                FixedPoints = hasFixed ? fixedPoints : null,
                NumberPointsPlotted = hasCount ? count : null,
            };
            return options.AutoScale == autoScale && options.ManualScale == manualScale && options.Ticks == ticks
                && ReferenceEquals(options.FixedPoints, hasFixed ? fixedPoints : null)
                && ReferenceEquals(options.NumberPointsPlotted, hasCount ? count : null);
        });

        var usual = new SignalUIOptions();
        await Assert.That(usual.AutoScale).IsTrue();
        await Assert.That(usual.Ticks).IsTrue();
        await Assert.That(usual.ManualScale).IsFalse();
        await Assert.That(usual.FixedPoints).IsNull();
        await Assert.That(usual.NumberPointsPlotted).IsNull();
    }
}
