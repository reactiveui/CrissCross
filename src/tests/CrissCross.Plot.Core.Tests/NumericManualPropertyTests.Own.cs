// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NumericManual</c>.</summary>
public sealed partial class NumericManualPropertyTests
{
    /// <summary>Checks each added tick is major, at its place, with its label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddMajor_AddsALabelledTick()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var ticks = new CrissCross.Plot.TickGenerators.NumericManual();
            ticks.AddMajor(input, "t");
            using var paint = Paint.NewDisposablePaint();
            ticks.Regenerate(new(input - 1, input + 1), Edge.Bottom, new(PictureSide), paint, new());
            return ticks.Ticks.Length == 1 && ticks.Ticks[0].IsMajor && ticks.Ticks[0].Label == "t" && Exactly.Same(ticks.Ticks[0].Position, input);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
