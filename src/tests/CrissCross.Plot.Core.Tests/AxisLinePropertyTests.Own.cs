// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisLine</c>.</summary>
public sealed partial class AxisLinePropertyTests
{
    /// <summary>Checks a line a user derives is given its last pass after all plottables have drawn, those added after it too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderLast_RunsAfterEveryPlottable()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, Five], static input =>
        {
            using var plot = new Plot();
            var line = new RecordingLine();
            _ = plot.Add.Plottable(line);
            for (var i = 0; i < input; i++)
            {
                _ = plot.Add.Plottable(new RecordingLine { Calls = line.Calls });
            }

            _ = OwnCases.Bytes(plot);
            var calls = line.Calls;
            var block = (input + 1) * Two;
            var right = calls.Count >= block && calls.Count % block == 0;
            for (var i = 0; right && i < calls.Count; i++)
            {
                right = calls[i] == (i % block > input);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A line a user might add, which records the passes it is asked to draw.</summary>
    private sealed class RecordingLine : AxisLine
    {
        /// <summary>Gets the passes drawn: false for the first and true for the last.</summary>
        public List<bool> Calls { get; init; } = [];

        /// <inheritdoc/>
        public override bool IsUnderMouse(CoordinateRect rect) => false;

        /// <inheritdoc/>
        public override AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public override void Render(RenderPack rp) => Calls.Add(false);

        /// <inheritdoc/>
        public override void RenderLast(RenderPack rp) => Calls.Add(true);
    }
}
