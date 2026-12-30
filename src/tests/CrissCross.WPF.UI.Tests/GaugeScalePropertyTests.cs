// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Reactive.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks where the ticks of a gauge dial go.</summary>
/// <remarks>
/// The ticks are listed one at a time and no test takes more than one past the limit, so a broken limit fails a test
/// rather than hanging it.
/// </remarks>
public sealed class GaugeScalePropertyTests
{
    /// <summary>The largest generated tick limit.</summary>
    private const int TickLimit = 100;

    /// <summary>The decimal places of the labels.</summary>
    private const int Precision = 5;

    /// <summary>The most generated major divisions.</summary>
    private const int MostMajor = 30;

    /// <summary>The most generated minor divisions.</summary>
    private const int MostMinor = 10;

    /// <summary>The difference allowed between two angles or readings.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>Any number, including the ones a scale cannot be made of.</summary>
    private static readonly Gen<double> Numbers = Gen.OneOf(
        Gen.Const(0D),
        Gen.Const(-1D),
        Gen.Const(double.NaN),
        Gen.Const(double.PositiveInfinity),
        Gen.Const(double.NegativeInfinity),
        Gen.Const(1e-300),
        Gen.Const(1e-12),
        Gen.Const(1e300),
        Gen.Double[1, 400]);

    /// <summary>Verifies no settings give more ticks than the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_AnySettings_StayWithinTheLimit() =>
        await Assert.That(static () => Gen.Select(
            Gen.Select(Numbers, Numbers, Numbers, Numbers, Drawn.Of<double, double, double, double>),
            Gen.Select(Numbers, Numbers, Gen.Int[1, TickLimit], Drawn.Of<double, double, int>),
            Drawn.Of).Sample(static (scale, divisions) =>
        {
            var settings = new GaugeScaleSettings(
                scale.First,
                scale.Second,
                scale.Third,
                scale.Fourth,
                divisions.First,
                divisions.Second,
                Precision,
                divisions.Third);
            var count = 0;
            foreach (var tick in GaugeScale.Ticks(settings))
            {
                count++;
                if (count > settings.MostTicks)
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Verifies whole divisions put a major tick at each division, ends included, with minor ticks between.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_WholeDivisions_FillTheSweep() =>
        await Assert.That(static () => Gen.Select(
            Gen.Int[1, MostMajor],
            Gen.Int[1, MostMinor],
            Gen.Double[1, 360],
            Gen.Double[0, 360],
            Drawn.Of).Sample(static (major, minor, sweep, start) =>
        {
            var maximum = major * MostMinor;
            var most = (major * minor) + 1;
            List<GaugeTick> ticks = [.. GaugeScale.Ticks(new(start, sweep, 0, maximum, major, minor, Precision, most + 1))];
            var even = ticks.Count == most;
            for (var i = 0; even && i < ticks.Count; i++)
            {
                even = Math.Abs(ticks[i].Angle - start - (i * sweep / (major * minor))) < Tolerance
                    && ticks[i].IsMajor == (i % minor == 0);
            }

            return even && Math.Abs(ticks[^1].Value - maximum) < Tolerance;
        })).ThrowsNothing();
}
