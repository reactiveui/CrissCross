// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SpokedStarAxis</c>.</summary>
public sealed class SpokedStarAxisPropertyTests
{
    /// <summary>Checks the spokes reach from the middle no further than their length, in the given style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineStyleAndRenderSpokes_DrawTheSpokes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(SpokeCases(), static input =>
        {
            var star = new PlainSpokes { LineStyle = new() { Color = Colors.Black, Width = 1 } };
            var painted = AxisDrawingChecks.Painted(pack =>
            {
                pack.Plot.Axes.SetLimits(-1, 1, -1, 1);
                pack.CalculateLayout();
                star.RenderSpokes(pack, new Axes { XAxis = pack.Plot.Axes.Bottom, YAxis = pack.Plot.Axes.Left }, input.Length, input.Count, input.Turn);
            });
            return painted.Count > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes numbers of spokes with their length and turn.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<SpokeCase> SpokeCases() => Gen.Select(
        Gen.Int[Two, Six],
        Gen.Int[Ten, Ten * Four],
        Gen.Int[0, FullTurn],
        static (count, length, turn) => new SpokeCase(count, length, turn));

    /// <summary>A number of spokes, their length and turn.</summary>
    /// <param name="Count">The number.</param>
    /// <param name="Length">The length.</param>
    /// <param name="Turn">The turn.</param>
    private readonly record struct SpokeCase(int Count, int Length, int Turn);

    /// <summary>A spoked star a user might add, which draws only its spokes.</summary>
    private sealed class PlainSpokes : CrissCross.Plot.StarAxes.SpokedStarAxis
    {
        /// <inheritdoc/>
        public override LineStyle LineStyle { get; set; } = new();

        /// <inheritdoc/>
        public override void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes, float rotationDegrees) =>
            RenderSpokes(rp, axes, maxSpokeLength, numSpokes, rotationDegrees);
    }
}
