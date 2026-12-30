// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontStyler</c>.</summary>
[TestExecutor<FontSettingsExecutor>]
public sealed class FontStylerPropertyTests
{
    /// <summary>Checks a set font is used by the title and every axis, and automatic picks one that can write the title.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetAndAutomatic_ChooseTheFontsOfTheAxes()
    {
        var checks = PropertyCheck.Holds(NameCases(), static input =>
        {
            using var plot = new Plot();
            var typeface = plot.Font.Set(input);
            var right = typeface is not null && plot.Axes.Title.Label.FontName == input && CrissCross.Plot.Fonts.Default == input;
            foreach (var axis in plot.Axes.GetAxes())
            {
                right &= axis.Label.FontName == input && axis.TickLabelStyle.FontName == input && ReferenceEquals(axis.Label.Font, typeface);
            }

            plot.Axes.Title.Label.Text = "\u4E2D";
            plot.Font.Automatic();
            right &= plot.Axes.Title.Label.FontName == CrissCross.Plot.Fonts.Detect("\u4E2D") && plot.Legend.SetBestFontOnEachRender;
            CrissCross.Plot.Fonts.Reset();
            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a font name, installed or not.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<string> NameCases() => Gen.OneOf(CrissCross.Plot.Fonts.Sans, CrissCross.Plot.Fonts.Serif, CrissCross.Plot.Fonts.Monospace, "No Such Font");
}
