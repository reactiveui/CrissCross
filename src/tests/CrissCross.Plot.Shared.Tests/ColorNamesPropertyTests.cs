// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using PlotColor = CrissCross.Plot.Color;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that every place that reads color text accepts names and hex, and shows gray for other text.</summary>
public sealed partial class ColorNamesPropertyTests
{
    /// <summary>Verifies any text gives its own color when it is one, and otherwise gray.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_GivesGrayForAnyTextThatIsNotAColor()
    {
        Gen.OneOf(Gen.String, Gen.String.Select(static text => $"#{text}")).Sample(static text =>
            ColorNames.IsColor(text) || ColorNames.Resolve(text) == PlotColor.FromHex(Fallback));

        await Assert.That(ColorNames.Resolve(null)).IsEqualTo(PlotColor.FromHex(Fallback));
    }

    /// <summary>Verifies a source can style a series with any color text without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_AcceptsAnyColorText()
    {
        Gen.OneOf(Example.Select(static example => example.Text), Gen.String).Sample(static text =>
        {
            PlotSeriesKey key = new("Series", 0);
            using ReactivePlotSeriesSettings settings = new(key, PlotType.Signal, "Red");
            settings.Initialize(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [], [], PlotXAxisKind.Numeric, 0, Style: new() { Color = text }));
            return ColorNames.IsColor(settings.Color)
                && ColorNames.Resolve(settings.Color) == ColorNames.Resolve(text);
        });

        await Task.CompletedTask;
    }
}
