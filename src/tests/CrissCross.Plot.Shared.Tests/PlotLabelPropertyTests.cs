// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using PlotModel = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="PlotLabel"/>.</summary>
public sealed class PlotLabelPropertyTests
{
    /// <summary>Checks the record holds the marker and text it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Marker_Text_AreTheOnesGiven()
    {
        static void Check() => Gen.Select(Gen.Double, Gen.Double, Gen.String, Drawn.Of).Sample(
            static (x, y, content) =>
            {
                using var plot = new PlotModel();
                var marker = plot.Add.Marker(x, y);
                var text = plot.Add.Text(content, x, y);
                PlotLabel label = new(marker, text);
                return ReferenceEquals(label.Marker, marker) && ReferenceEquals(label.Text, text);
            });

        await Assert.That(Check).ThrowsNothing();
    }
}
