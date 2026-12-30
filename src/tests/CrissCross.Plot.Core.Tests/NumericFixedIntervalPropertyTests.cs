// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CsCheck;
using static CrissCross.Plot.Core.Tests.TickGeneratorCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NumericFixedInterval</c>.</summary>
public sealed partial class NumericFixedIntervalPropertyTests
{
    /// <summary>Checks a fixed interval gives every multiple in view, from either end of the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumericInterval_GivesEveryMultipleInView() =>
        await Assert.That(static () => Gen.Select(TickGeneratorCases.Positions, TickGeneratorCases.Positions, Gen.Int[1, TickGeneratorCases.MaximumSteps], Drawn.Of).Sample(static input =>
        {
            var (start, end, interval) = input;
            var positions = GetPositions(new NumericFixedInterval(interval), new(start, end));
            Array.Sort(positions);
            List<double> expected = [];
            for (var position = Math.Min(start, end); position <= Math.Max(start, end); position++)
            {
                if (position % interval == 0)
                {
                    expected.Add(position);
                }
            }

            return positions.AsSpan().SequenceEqual(expected.ToArray());
        })).ThrowsNothing();
}
