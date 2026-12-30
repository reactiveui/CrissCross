// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.StyleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FillStyle</c>.</summary>
public sealed partial class FillStylePropertyTests
{
    /// <summary>Checks a fill keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Fills_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            if (Subject(plot, input.Subject) is not IHasFill item)
            {
                return true;
            }

            var style = new FillStyle();
            var hatch = new Hatches.Striped();
            item.FillStyle = style;
            item.FillColor = StyleCases.SampleColors[input.First];
            item.FillHatchColor = StyleCases.SampleColors[input.Second];
            item.FillHatch = hatch;
            return ReferenceEquals(item.FillStyle, style) && item.FillColor.Equals(StyleCases.SampleColors[input.First]) && style.Color.Equals(StyleCases.SampleColors[input.First])
                && item.FillHatchColor.Equals(StyleCases.SampleColors[input.Second]) && ReferenceEquals(item.FillHatch, hatch) && ReferenceEquals(style.Hatch, hatch);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a fill paints only when it can be seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fills_PaintOnlyWhenSeen()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (visible, colored) = input;
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            FillStyle fill = new() { IsVisible = visible, Color = colored ? Colors.Red : Colors.Transparent };
            PixelRect area = new(0, ValueCases.Side, ValueCases.Side, 0);
            using SKBitmap bitmap = new(ValueCases.Side, ValueCases.Side);
            bitmap.Erase(SKColors.Transparent);
            using (SKCanvas canvas = new(bitmap))
            {
                fill.ApplyToPaint(paint, area);
                fill.Render(canvas, area, paint);
                using RenderPack pack = new(plot, area, canvas);
                fill.Render(pack, area);
            }

            var painted = bitmap.GetPixel(ValueCases.Side / ValueCases.Half, ValueCases.Side / ValueCases.Half) == SKColors.Red;
            return fill.HasValue == colored && fill.CanBeRendered == (visible && colored) && painted == (visible && colored);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
