// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="BackgroundStyle"/>.</summary>
public sealed partial class BackgroundStylePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new BackgroundStyle(),
                SettingCheck.Of<BackgroundStyle, bool>(nameof(BackgroundStyle.AntiAlias), Gen.Bool, static (owner, value) => owner.AntiAlias = value, static owner => owner.AntiAlias),
                SettingCheck.Of<BackgroundStyle, ImagePosition>(
                    nameof(BackgroundStyle.ImagePosition),
                    Gen.Enum<ImagePosition>(),
                    static (owner, value) => owner.ImagePosition = value,
                    static owner => owner.ImagePosition)) > 0).IsTrue();

    /// <summary>Checks a background places its picture and paints its area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Backgrounds_PaintTheirArea()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, ValueCases.Most], static size =>
        {
            using var plot = new Plot();
            using SKBitmap bitmap = new(ValueCases.Side, ValueCases.Side);
            bitmap.Erase(SKColors.Transparent);
            PixelRect target = new(0, ValueCases.Side, ValueCases.Side, 0);
            var ok = true;
            using (SKCanvas canvas = new(bitmap))
            {
                using RenderPack pack = new(plot, target, canvas);
                BackgroundStyle style = new() { Color = Colors.Red };
                ok &= style.FillStyle.Color.Equals(Colors.Red) && style.GetImageRect(target).Equals(PixelRect.Zero);
                style.Render(pack, target);
                style.Image = SampleImages.NoiseGrayscale(size, size, 0);
                var picture = style.GetImageRect(target);
                ok &= picture.Width > 0 && picture.Height > 0;
                style.Dispose();
            }

            return ok && bitmap.GetPixel(ValueCases.Side / ValueCases.Half, ValueCases.Side / ValueCases.Half) == SKColors.Red;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
