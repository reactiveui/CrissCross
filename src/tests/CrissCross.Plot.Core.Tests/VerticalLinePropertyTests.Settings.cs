// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using VerticalLine = CrissCross.Plot.Plottables.VerticalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>VerticalLine</c>.</summary>
public sealed partial class VerticalLinePropertyTests
{
    /// <summary>Half the width and height of the view.</summary>
    private const int View = 10;

    /// <summary>The width of each drawing.</summary>
    private const int Width = 320;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 240;

    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<VerticalLine>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a fixed line stops at its ends.</summary>
    /// <param name="upright">Whether the line runs up the plot.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FixedLines_StopAtTheirEnds(bool upright)
    {
        var whole = Render(plot => _ = Add(plot, 0, upright));
        var part = Render(plot =>
        {
            if (upright)
            {
                var line = plot.Add.VerticalLine(0);
                line.Minimum = -1;
                line.Maximum = 1;
            }
            else
            {
                var line = plot.Add.HorizontalLine(0);
                line.Minimum = -1;
                line.Maximum = 1;
            }
        });

        await Assert.That(Same(whole, part)).IsFalse();
    }

    /// <summary>Sets every setting of <c>VerticalLine</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(VerticalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "VerticalLine.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "VerticalLine.Minimum", AsNumber(values), x => o.Minimum = x, () => o.Minimum);
        Expect(problems, "VerticalLine.Maximum", AsNumber(values), x => o.Maximum = x, () => o.Maximum);
        Expect(problems, "VerticalLine.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "VerticalLine.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "VerticalLine.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "VerticalLine.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "VerticalLine.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "VerticalLine.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "VerticalLine.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "VerticalLine.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "VerticalLine.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "VerticalLine.ManualLabelAlignment", (Alignment?)Member<Alignment>(values), x => o.ManualLabelAlignment = x, () => o.ManualLabelAlignment);
        Expect(problems, "VerticalLine.LabelOppositeAxis", values.Flag, x => o.LabelOppositeAxis = x, () => o.LabelOppositeAxis);
        Expect(problems, "VerticalLine.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "VerticalLine.ExcludeFromLegend", values.Flag, x => o.ExcludeFromLegend = x, () => o.ExcludeFromLegend);
        Expect(problems, "VerticalLine.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "VerticalLine.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "VerticalLine.Position", AsNumber(values), x => o.Position = x, () => o.Position);
        Expect(problems, "VerticalLine.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "VerticalLine.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "VerticalLine.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "VerticalLine.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "VerticalLine.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "VerticalLine.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "VerticalLine.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "VerticalLine.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "VerticalLine.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "VerticalLine.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "VerticalLine.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "VerticalLine.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "VerticalLine.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "VerticalLine.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "VerticalLine.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "VerticalLine.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "VerticalLine.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>VerticalLine</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(VerticalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "VerticalLine.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "VerticalLine.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "VerticalLine.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "VerticalLine.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "VerticalLine.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "VerticalLine.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "VerticalLine.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "VerticalLine.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "VerticalLine.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "VerticalLine.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "VerticalLine.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "VerticalLine.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "VerticalLine.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "VerticalLine.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "VerticalLine.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "VerticalLine.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "VerticalLine.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "VerticalLine.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "VerticalLine.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "VerticalLine.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "VerticalLine.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "VerticalLine.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "VerticalLine.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "VerticalLine.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "VerticalLine.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "VerticalLine.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "VerticalLine.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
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
