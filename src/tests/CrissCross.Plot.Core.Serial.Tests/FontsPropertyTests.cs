// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Fonts</c>.</summary>
[TestExecutor<FontSettingsExecutor>]
public sealed partial class FontsPropertyTests
{
    /// <summary>Checks a chosen font reaches the title, every axis and later labels, and picking fonts automatically is remembered by the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChosenFont_ReachesEveryLabel()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 1 + 1 + 1], Gen.Bool, Drawn.Of), static input =>
        {
            var (which, heavy) = input;
            var original = Fonts.Default;
            var face = Fonts.DefaultFontStyle;
            string[] names = [Fonts.Default, Fonts.Sans, Fonts.Serif, Fonts.Monospace];
            var name = names[which];
            using var plot = new Plot();
            try
            {
                var set = plot.Font.Set(name, heavy ? FontWeight.Bold : FontWeight.Normal);
                var later = new LabelStyle();
                var reached = set is not null
                    && Fonts.Default == name
                    && later.Font == set
                    && plot.Axes.Title.Label.FontName == name && plot.Axes.Title.Label.Font == set;
                foreach (var axis in plot.Axes.GetAxes())
                {
                    reached &= axis.Label.Font == set && axis.Label.FontName == name && axis.TickLabelStyle.Font == set && axis.TickLabelStyle.FontName == name;
                }

                plot.Font.Automatic();
                return reached && plot.Legend.SetBestFontOnEachRender;
            }
            finally
            {
                Fonts.Default = original;
                Fonts.DefaultFontStyle = face;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
