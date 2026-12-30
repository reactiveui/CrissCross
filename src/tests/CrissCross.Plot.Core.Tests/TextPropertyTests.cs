// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Text</c>.</summary>
public sealed partial class TextPropertyTests
{
    /// <summary>Half the width and height of the view.</summary>
    private const int View = 10;

    /// <summary>Moves a whole number off the edge of the view.</summary>
    private const double Nudge = 0.5;

    /// <summary>The width of each drawing.</summary>
    private const int Width = 320;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 240;

    /// <summary>Makes a position in or out of view, which never sits on the edge of it.</summary>
    private static readonly Gen<double> _positions = Gen.Int[-View - View, View + View - 1].Select(static value => value + Nudge);

    /// <summary>Checks the text of a Smith chart is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmithChart_DrawsItsText()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.String[Gen.Char.AlphaNumeric, 1, ReportedFaultCases.Maximum], static text =>
        {
            using var plain = new Plot();
            using var titled = new Plot();
            _ = plain.Add.SmithChartAxis();
            titled.Add.SmithChartAxis().LabelText = text;
            return !plain.GetImage(ReportedFaultCases.Size, ReportedFaultCases.Size).GetImageBytes().AsSpan().SequenceEqual(titled.GetImage(
                ReportedFaultCases.Size,
                ReportedFaultCases.Size).GetImageBytes());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a fixed line is drawn, with its label, only while it is in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedLines_ShowOnlyInView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(_positions, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (position, upright, opposite) = input;
            var bare = Render(plot => _ = Add(plot, position, upright));
            var labelled = Render(plot =>
            {
                var line = Add(plot, position, upright);
                line.Text = "line";
                line.LabelOppositeAxis = opposite;
            });
            var hidden = Render(plot => Add(plot, position, upright).IsVisible = false);
            var shown = Math.Abs(position) < View;
            return !Same(bare, hidden) == shown && !Same(labelled, bare) == shown;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Adds a fixed line.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="position">Where it sits.</param>
    /// <param name="upright">Whether it runs up the plot.</param>
    /// <returns>The line.</returns>
    private static IAxisLine Add(Plot plot, double position, bool upright) =>
        upright ? plot.Add.VerticalLine(position) : plot.Add.HorizontalLine(position);

    /// <summary>Draws a plot of a fixed view.</summary>
    /// <param name="fill">Adds what to draw.</param>
    /// <returns>The drawing.</returns>
    private static byte[] Render(Action<Plot> fill)
    {
        using var plot = new Plot();
        fill(plot);
        plot.Axes.SetLimits(-View, View, -View, View);
        return plot.GetImage(Width, Height).GetImageBytes();
    }

    /// <summary>Checks two drawings are the same.</summary>
    /// <param name="first">One drawing.</param>
    /// <param name="second">The other drawing.</param>
    /// <returns>Whether every byte matches.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Same(byte[] first, byte[] second) => first.AsSpan().SequenceEqual(second);
}
