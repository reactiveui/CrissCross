// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Tests;
using CsCheck;
using Slide = CrissCross.Plot.AxisLimitManagers.Slide;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Slide"/>.</summary>
public sealed partial class SlidePropertyTests
{
    /// <summary>The far end of the axes.</summary>
    private const int Far = 10;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Makes a range, which can be empty.</summary>
    private static readonly Gen<CoordinateRange> _ranges =
        Gen.Select(Gen.Int[-Far, Far], Gen.Int[0, Far], static (start, length) => new CoordinateRange(start, start + length));

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Slide(),
                SettingCheck.Of<Slide, double>(
                    nameof(Slide.PaddingFractionY),
                    ValidValues.Number,
                    static (owner, value) => owner.PaddingFractionY = value,
                    static owner => owner.PaddingFractionY)) > 0).IsTrue();

    /// <summary>Checks a sliding view keeps its width and holds the newest point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SlidingView_KeepsItsWidth() =>
        await Assert.That(static () => Gen.Select(_ranges, _ranges, Gen.Double.Unit, Gen.Int[1, Far], Drawn.Of).Sample(static input =>
        {
            var (view, data, padding, width) = input;
            var manager = new Slide { Width = width, PaddingFractionX = padding };
            var x = manager.GetRangeX(view, data);
            var y = manager.GetRangeY(view, data);
            return x.Contains(data.Max) && (x == view || Math.Abs(x.Span - width) < Tolerance) && y.Contains(data.Min) && y.Contains(data.Max);
        })).ThrowsNothing();
}
