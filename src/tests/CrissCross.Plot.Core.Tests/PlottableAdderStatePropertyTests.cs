// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="PlottableAdderState"/> through the adder that holds it.</summary>
public sealed class PlottableAdderStatePropertyTests
{
    /// <summary>The most colors taken.</summary>
    private const int Most = 30;

    /// <summary>Checks colors come in palette order while the plot holds items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNextColor_GoesThroughThePalette()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static count =>
        {
            using var plot = new Plot();
            _ = plot.Add.Marker(0, 0);
            var state = new PlottableAdderState(1);
            for (var index = 0; index < count; index++)
            {
                if (plot.Add.GetNextColor() != plot.Add.Palette.GetColor(state.NextColorIndex))
                {
                    return false;
                }

                state = new(state.NextColorIndex + 1);
            }

            return true;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
