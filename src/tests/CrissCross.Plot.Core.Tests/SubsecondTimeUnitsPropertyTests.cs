// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators.TimeUnits;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the snapping of times to parts of a second.</summary>
public sealed class SubsecondTimeUnitsPropertyTests
{
    /// <summary>The milliseconds in a centisecond.</summary>
    private const int Centisecond = 10;

    /// <summary>The milliseconds in a decisecond.</summary>
    private const int Decisecond = 100;

    /// <summary>A snapped time is the last whole unit at or before the time, within the same second.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubsecondSnap_RoundsDownWithinTheSecond() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.DateTime, Gen.OneOf(Centisecond, Decisecond), Drawn.Of), static input =>
        {
            var (time, unit) = input;
            var snapped = SubsecondTimeUnits.Snap(time, unit);
            var cut = time.Ticks - snapped.Ticks;
            return snapped.Millisecond % unit == 0 && cut >= 0 && cut < unit * TimeSpan.TicksPerMillisecond;
        })).IsGreaterThan(0);
}
