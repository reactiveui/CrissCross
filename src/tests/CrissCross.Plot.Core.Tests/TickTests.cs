// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using static CrissCross.Plot.Core.Tests.TickGeneratorCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Tick</c>.</summary>
public sealed class TickTests
{
    /// <summary>Checks log minor ticks sit at even steps between two powers of ten.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogMinorTicks_AreEvenBetweenPowers()
    {
        const double LogBase = 10;
        const int Decimals = 6;
        List<double> values = [];
        foreach (var position in new LogMinorTickGenerator().GetMinorTicks([0, 1], new(0, 1)))
        {
            if (position is > 0 and < 1)
            {
                values.Add(Math.Round(Math.Pow(LogBase, position), Decimals));
            }
        }

        await Assert.That(values.ToArray().SequenceEqual(LogSteps)).IsTrue();
    }

    /// <summary>Checks log minor ticks need two different major ticks in order.</summary>
    /// <param name="first">The first major tick.</param>
    /// <param name="second">The second major tick.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, 1)]
    [Arguments(2, 1)]
    public async Task LogMinorTicks_NeedRisingMajorTicks(double first, double second)
    {
        LogMinorTickGenerator generator = new();

        await Assert.That(generator.GetMinorTicks([first, second], new(0, 1)).GetEnumerator().MoveNext()).IsFalse();
        await Assert.That(generator.GetMinorTicks([first], new(0, 1)).GetEnumerator().MoveNext()).IsFalse();
        await Assert.That(static () => new LogMinorTickGenerator { Divisions = 0 }.GetMinorTicks([0, 1], new(0, 1))).Throws<ArgumentOutOfRangeException>();
    }
}
