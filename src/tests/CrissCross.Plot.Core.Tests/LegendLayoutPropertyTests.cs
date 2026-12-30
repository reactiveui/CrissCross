// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.IO;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LegendLayout</c>.</summary>
public sealed partial class LegendLayoutPropertyTests
{
    /// <summary>Checks the style, layout and file types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StylesAndLayouts_CompareEveryPart()
    {
        var checks = ValueEqualityCases.Compares(
            ValueEqualityCases.Fifth,
            static p => new Color((byte)p[0], (byte)p[1], (byte)p[ValueEqualityCases.Third], (byte)p[Fourth]),
            static (
            a,
            b) => a == b,
            static (a, b) => a != b)
            + ValueEqualityCases.Compares(
                Fourth,
                static p => new LinePattern(ValueEqualityCases.Numbers[p[0]], p[1], p[ValueEqualityCases.Third].ToString()),
                static (a, b) => a == b,
                static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new Layout(new(p[0], 1F), new(p[1], 1F), [], []), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(Sixth, CreateText, static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, CreateLegend, static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new BitmapHeader(p[0] + 1, p[1] + 1), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(default(LegendLayout).GetHashCode()).IsEqualTo(default(LegendLayout).GetHashCode());
        await Assert.That(default(LinePattern) == default).IsTrue();
        await Assert.That(default(LinePattern).GetHashCode()).IsEqualTo(default(LinePattern).GetHashCode());
        await Assert.That(default(MeasuredText).GetHashCode()).IsEqualTo(default(MeasuredText).GetHashCode());
        await Assert.That(default(Tick).GetHashCode()).IsEqualTo(default(Tick).GetHashCode());
        await Assert.That(default(PixelPath).GetHashCode()).IsEqualTo(default(PixelPath).GetHashCode());
        await Assert.That(default(CoordinatePath).GetHashCode()).IsEqualTo(default(CoordinatePath).GetHashCode());
    }
}
