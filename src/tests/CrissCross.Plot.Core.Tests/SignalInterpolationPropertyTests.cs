// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalInterpolation</c>.</summary>
public sealed class SignalInterpolationPropertyTests
{
    /// <summary>Checks a line that leaves the data area is carried just past the edge it leaves by.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_AreCarriedPastTheEdges()
    {
        var number = Gen.Int[1, DataSourceContractCases.Largest];
        var checks = PropertyCheck.Holds(Gen.Select(number, number, Gen.Int[0, DataSourceContractCases.Two], Drawn.Of), static input =>
        {
            var (first, step, style) = input;
            var connect = (ConnectStyle)style;
            using var plot = new Plot();
            using SKBitmap bitmap = new(DataSourceContractCases.Size, DataSourceContractCases.Size);
            using SKCanvas canvas = new(bitmap);
            PixelRect figure = new(0, DataSourceContractCases.Size, DataSourceContractCases.Size, 0);
            using var pack = new RenderPack(plot, figure, canvas);
            pack.CalculateLayout();
            var data = pack.DataRect;
            Pixel[] pixels = [default, new(first, first), new(first + step, first + step), default];
            SignalInterpolation.InterpolateBeforeX(pack, pixels, connect);
            var left = DataSourceContractCases.Near(pixels[0].X, data.Left - 1);
            SignalInterpolation.InterpolateAfterX(pack, pixels, connect);
            var right = DataSourceContractCases.Near(pixels[^1].X, data.Right + 1);
            Pixel[] upright = [default, new(first, first), new(first + step, first + step), default];
            SignalInterpolation.InterpolateBeforeY(pack, upright, connect);
            SignalInterpolation.InterpolateAfterY(pack, upright, connect);
            return left && right && Math.Abs(upright[0].Y - (data.Bottom + 1)) < 1 && Math.Abs(upright[^1].Y - (data.Top - 1)) < 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
