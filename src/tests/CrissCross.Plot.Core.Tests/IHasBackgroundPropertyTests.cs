// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IHasBackground</c>.</summary>
public sealed class IHasBackgroundPropertyTests
{
    /// <summary>Checks a background and a shadow keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BackgroundsAndShadows_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            var hatch = new Hatches.Striped();
            var ok = true;
            foreach (var item in new IHasBackground[] { plot.Legend })
            {
                item.BackgroundColor = StyleCases.SampleColors[input.First];
                item.BackgroundHatchColor = StyleCases.SampleColors[input.Second];
                item.BackgroundHatch = hatch;
                ok &= item.BackgroundColor.Equals(StyleCases.SampleColors[input.First]) && item.BackgroundFillStyle.Color.Equals(StyleCases.SampleColors[input.First])
                    && item.BackgroundHatchColor.Equals(StyleCases.SampleColors[input.Second]) && ReferenceEquals(item.BackgroundHatch, hatch);
            }

            foreach (var item in new IHasShadow[] { plot.Legend })
            {
                PixelOffset offset = new(input.Number, input.Number);
                item.ShadowColor = StyleCases.SampleColors[input.First];
                item.ShadowOffset = offset;
                item.ShadowAlignment = Alignment.UpperLeft;
                ok &= item.ShadowColor.Equals(StyleCases.SampleColors[input.First]) && item.ShadowFillStyle.Color.Equals(StyleCases.SampleColors[input.First])
                    && item.ShadowOffset.Equals(offset) && item.ShadowAlignment == Alignment.UpperLeft;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
