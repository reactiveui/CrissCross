// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ChartObjects"/>.</summary>
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>Checks every constructor keeps its name and color and starts visible and ticked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepNameAndColor()
    {
        Gen.Select(Gen.String, Gen.String, Drawn.Of).Sample(static (name, color) =>
        {
            using var basic = new ChartObjects();
            using var named = new ChartObjects(name);
            using var full = new ChartObjects(name, color);
            return basic.ItemName == "---" && basic.Color == "Green" && named.ItemName == name && named.Color == "Green"
                && full.ItemName == name && full.Color == color && full.IsChecked && full.IsVisible && full.Visibility == "Visible"
                && PlotGenerators.IsNear(full.LineWidth, DefaultWidth) && !full.IsPaused && !full.IsCrossHairVisible && !full.AutoScale && full.DisplayedValue == 0
                && full.ColorText == "#FFD3D3D3" && full.OpacityCheckBox == "1" && full.Icon is null && full.IsCheckedCmd is null;
        });

        using var item = new ChartObjects { Icon = "star" };
        item.CrosshairSubscription();
        await Assert.That(item.Icon).IsEqualTo("star");
    }

    /// <summary>Checks a series color accepts names and hexadecimal codes with or without "#".</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParseSeriesColor_ReadsNamesAndCodes()
    {
        var channel = Gen.Byte;
        Gen.Select(channel, channel, channel, Gen.Bool, Drawn.Of).Sample(static (red, green, blue, hasHash) =>
        {
            var text = $"{(hasHash ? "#" : string.Empty)}{red:X2}{green:X2}{blue:X2}";
            var color = ChartObjects.ParseSeriesColor(text);
            return color.Red == red && color.Green == green && color.Blue == blue && color.Alpha == byte.MaxValue;
        });

        await Assert.That(ChartObjects.ParseSeriesColor("Blue").Blue).IsEqualTo(byte.MaxValue);
        await Assert.That(ChartObjects.ParseSeriesColor("Blue").Alpha).IsEqualTo(byte.MaxValue);
        await Assert.That(ChartObjects.ParseSeriesColor("nonsense")).IsEqualTo(ColorNames.Resolve(ColorNames.Fallback));
    }
}
