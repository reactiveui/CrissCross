// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.Statistics;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>SampleData</c>.</summary>
public sealed class SampleDataTests
{
    /// <summary>Checks constructors and builders fill in the values left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_ShortFormsFillInTheRest()
    {
        string[] hex = ["#FF0000"];
        List<OHLC> candles = [.. Generate.Financial.RandomWalk(SharedShortFormCases.Size)];

        await Assert.That(new Palettes.Custom(hex).Colors[0]).IsEqualTo(Colors.Red);
        await Assert.That(new Palettes.Custom(hex, "mine").Name).IsEqualTo("mine");
        await Assert.That(new Color(1F, 0F, 0F)).IsEqualTo(Colors.Red);
        await Assert.That(new CoordinateLine(0, SharedShortFormCases.Value, 1, Higher).X()).IsEqualTo(new CoordinateLine(0, SharedShortFormCases.Value, 1, Higher).X(0));
        await Assert.That(new CoordinateLine(0, SharedShortFormCases.Value, 1, Higher).Y()).IsEqualTo(new CoordinateLine(0, SharedShortFormCases.Value, 1, Higher).Y(0));
        await Assert.That(new PixelLine(0, 1, SharedShortFormCases.Twice, SharedShortFormCases.Pixels).X()).IsEqualTo(new PixelLine(
            0,
            1,
            SharedShortFormCases.Twice,
            SharedShortFormCases.Pixels).X(0));
        await Assert.That(new PixelLine(0, 1, SharedShortFormCases.Twice, SharedShortFormCases.Pixels).Y()).IsEqualTo(new PixelLine(
            0,
            1,
            SharedShortFormCases.Twice,
            SharedShortFormCases.Pixels).Y(0));
        PixelRect cellArea = new(0, SharedShortFormCases.Size, SharedShortFormCases.Size, 0);
        await Assert.That(new GridCell(0, 0, SharedShortFormCases.Count, SharedShortFormCases.Count, SharedShortFormCases.Twice).GetRect(cellArea)).IsEqualTo(new GridCell(
            0,
            0,
            SharedShortFormCases.Count,
            SharedShortFormCases.Count,
            SharedShortFormCases.Twice,
            1).GetRect(cellArea));
        await Assert.That(TriangularAxisEdge.Right()).IsNotNull();
        await Assert.That(TriangularAxisEdge.Bottom()).IsNotNull();
        await Assert.That(SampleData.MaleHeights().Length).IsEqualTo(SampleData.FemaleHeights().Length);
        await Assert.That(new LinearRegression(SharedShortFormCases.SampleValues, SharedShortFormCases.Value).Slope).IsEqualTo(new LinearRegression(
            SharedShortFormCases.SampleValues,
            SharedShortFormCases.Value,
            1).Slope);
        await Assert.That(new Finance.BollingerBands(candles, SharedShortFormCases.Count).Means.Count).IsEqualTo(candles.Count - SharedShortFormCases.Count + 1);
        await Assert.That(new FractionalAutoScaler(SharedShortFormCases.Value).TopFraction).IsEqualTo(new FractionalAutoScaler().TopFraction);
        await Assert.That(new ProbabilityDensity(SharedShortFormCases.SampleValues).GetYs(SharedShortFormCases.SampleValues).Length).IsEqualTo(SharedShortFormCases.SampleValues.Length);
    }
}
