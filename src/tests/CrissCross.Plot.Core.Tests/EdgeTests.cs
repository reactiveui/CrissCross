// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.Plottables;
using static CrissCross.Plot.Core.Tests.AxisAndPanelCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Edge</c>.</summary>
public sealed class EdgeTests
{
    /// <summary>Checks a mirrored axis shows the range of the axis it copies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MirroredAxes_FollowTheirAxis()
    {
        using var plot = new Plot();
        var across = new MirroredXAxis(plot.Axes.Bottom, Edge.Top);
        var up = new MirroredYAxis(plot.Axes.Left, Edge.Right);
        var sameEdge = new MirroredXAxis(plot.Axes.Bottom, null);
        var sameSide = new MirroredYAxis(plot.Axes.Left, null);

        plot.Axes.SetLimits(1, Decade, Decade, AxisAndPanelCases.Maximum);

        await Assert.That(Drawn.Of(across.Edge, up.Edge, sameEdge.Edge, sameSide.Edge)).IsEqualTo(Drawn.Of(Edge.Top, Edge.Right, Edge.Bottom, Edge.Left));
        await Assert.That(Drawn.Of(across.Min, across.Max, up.Min, up.Max)).IsEqualTo(Drawn.Of(1D, (double)Decade, (double)Decade, (double)AxisAndPanelCases.Maximum));
        await Assert.That(across.TickGenerator).IsSameReferenceAs(plot.Axes.Bottom.TickGenerator);
        await Assert.That(up.TickGenerator).IsSameReferenceAs(plot.Axes.Left.TickGenerator);
    }

    /// <summary>Checks an edge takes its title and color, and the triangle is drawn with them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangle_DrawsItsEdges()
    {
        using var plot = new Plot();
        var axis = plot.Add.TriangularAxis();
        var plain = plot.GetImage(BracketAndTriangleCases.Size, BracketAndTriangleCases.Size).GetImageBytes();

        axis.Left.Title("left");
        axis.Right.Title("right", Colors.Red);
        var titled = plot.GetImage(BracketAndTriangleCases.Size, BracketAndTriangleCases.Size).GetImageBytes();

        await Assert.That(Drawn.Of(axis.Left.LabelText, axis.Right.LabelText)).IsEqualTo(Drawn.Of("left", "right"));
        await Assert.That(axis.Right.LabelStyle.ForeColor).IsEqualTo(Colors.Red);
        await Assert.That(axis.Right.TickLabelStyle.ForeColor).IsEqualTo(Colors.Red);
        await Assert.That(axis.Right.TickMarkStyle.Color).IsEqualTo(Colors.Red);
        await Assert.That(axis.Right.EdgeLineStyle.Color).IsEqualTo(Colors.Red);
        await Assert.That(titled.AsSpan().SequenceEqual(plain)).IsFalse();
        await Assert.That(axis.LegendItems).IsEmpty();
    }

    /// <summary>Checks every edge is level or upright, every format is known and every alignment reaches Skia.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choices_AreAllHandled()
    {
        foreach (var edge in Enum.GetValues<Edge>())
        {
            await Assert.That(edge.IsHorizontal()).IsNotEqualTo(edge.IsVertical());
        }

        foreach (var format in Enum.GetValues<ImageFormat>())
        {
            await Assert.That(format.IsRasterFormat()).IsEqualTo(format != ImageFormat.Svg);
            if (format.IsRasterFormat())
            {
                await Assert.That(format.ToSKFormat().ToString()).IsEqualTo(format.ToString()).IgnoringCase();
            }
        }

        foreach (var alignment in Enum.GetValues<HorizontalAlignment>())
        {
            await Assert.That(alignment.ToSKTextAlign().ToString()).IsEqualTo(alignment.ToString());
        }

        await Assert.That(static () => ((Edge)PrimitiveValueCases.Maximum).IsHorizontal()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ((Edge)PrimitiveValueCases.Maximum).IsVertical()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ImageFormat.Svg.ToSKFormat()).Throws<NotSupportedException>();
        await Assert.That(static () => ((HorizontalAlignment)PrimitiveValueCases.Maximum).ToSKTextAlign()).Throws<NotSupportedException>();
    }
}
