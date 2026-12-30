// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>MarkerStyle</c>.</summary>
public sealed class MarkerStyleTests
{
    /// <summary>Checks a marker made only of lines starts with no fill, and the usual marker is a filled circle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarkerStyle_SuitsItsShape()
    {
        foreach (var shape in Enum.GetValues<MarkerShape>())
        {
            var style = new MarkerStyle(shape, PrimitiveValueCases.Maximum);

            await Assert.That(style.Shape).IsEqualTo(shape);
            if (!shape.IsLineOnly())
            {
                continue;
            }

            await Assert.That(style.FillColor).IsEqualTo(Colors.Transparent);
            await Assert.That(style.LineWidth).IsGreaterThan(0);
        }

        await Assert.That(MarkerStyle.Default.Shape).IsEqualTo(MarkerShape.FilledCircle);
    }
}
