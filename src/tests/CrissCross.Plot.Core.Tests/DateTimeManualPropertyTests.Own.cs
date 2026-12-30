// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DateTimeManual</c>.</summary>
public sealed partial class DateTimeManualPropertyTests
{
    /// <summary>Checks a minor tick is held at the date's number without a label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddMinor_AddsAShortTickAtTheDate()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var ticks = new DateTimeManual();
            var date = new DateTimeOffset(Ten * Reach * Two, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(input);
            ticks.AddMinor(date);
            using var paint = Paint.NewDisposablePaint();
            ticks.Regenerate(new(date.DateTime.ToOADate() - 1, date.DateTime.ToOADate() + 1), Edge.Bottom, new(PictureSide), paint, new());
            return ticks.Ticks.Length == 1 && !ticks.Ticks[0].IsMajor && Exactly.Same(ticks.Ticks[0].Position, date.DateTime.ToOADate());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
