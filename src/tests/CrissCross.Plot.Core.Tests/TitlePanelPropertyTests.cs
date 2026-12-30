// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Panels;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TitlePanel</c>.</summary>
public sealed partial class TitlePanelPropertyTests
{
    /// <summary>Checks a title takes room only when it has words, and draws them above the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_TakesRoomForItsWords()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, AxisPanelCases.Wide], Gen.String[Gen.Char.AlphaNumeric, 1, AxisPanelCases.Kinds], Gen.Bool, Drawn.Of), static input =>
        {
            var (padding, text, centred) = input;
            using var plot = new Plot();
            var title = new TitlePanel { VerticalPadding = padding, FullFigureCenter = centred, ShowDebugInformation = true };
            using var paint = Paint.NewDisposablePaint();
            var empty = title.Measure(paint);
            title.Label.Text = text;
            var size = title.Measure(paint);
            var placed = AxisPanelCases.Near(empty, 0) && size > padding && title.Edge == Edge.Top && title.IsVisible
                && title.FullFigureCenter == centred && title.ShowDebugInformation && AxisPanelCases.Near(title.VerticalPadding, padding)
                && Room(title, size, paint) && Renders(plot, title, size);
            title.MinimumSize = AxisPanelCases.Size;
            title.MaximumSize = AxisPanelCases.Size;
            var bounded = AxisPanelCases.Near(title.MinimumSize, AxisPanelCases.Size) && AxisPanelCases.Near(title.MaximumSize, AxisPanelCases.Size);
            title.IsVisible = false;
            return placed && bounded && AxisPanelCases.Near(title.Measure(paint), 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
