// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="AxisLinesUI"/>.</summary>
public sealed class AxisLinesUIPropertyTests
{
    /// <summary>The orientation of a horizontal line.</summary>
    private const string Level = "Horizontal";

    /// <summary>The orientation of a vertical line.</summary>
    private const string Upright = "Vertical";

    /// <summary>The axis number given to a line.</summary>
    private const int AxisNumber = 2;

    /// <summary>The label of a line.</summary>
    private const string Label = "Top";

    /// <summary>The largest number of updates.</summary>
    private const int UpdateCount = 6;

    /// <summary>Gets a generator of orientations, including ones that draw no line.</summary>
    private static Gen<string> Orientation { get; } = Gen.OneOf(Level, Upright, "horizontal", "Diagonal");

    /// <summary>Checks a line moves to the last usable position that its source sends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_MovesTheLine()
    {
        var update = Gen.Select(Gen.OneOf(null, string.Empty, "Limit"), PlotGenerators.Value.Nullable(), static (name, position) => new AxisLinePosition(name, position));

        Gen.Select(Orientation, update.Array[0, UpdateCount], Gen.Bool, Drawn.Of).Sample(
            (orientation, updates, isPaused) =>
            {
                using var positions = new Signal<AxisLinePosition>();
                using var plot = new PlotControl();
                AxisLinesUI[] all =
                [
                    new(plot, positions, LinePattern.Dashed, orientation),
                    new(plot, positions, LinePattern.Solid, orientation, AxisNumber),
                    new(plot, positions, LinePattern.Solid, orientation, AxisNumber, PlotGenerators.Red),
                    new(plot, positions, LinePattern.Solid, orientation, AxisNumber, PlotGenerators.Red, Label),
                ];
                using var basic = new AxisLinesUI(plot, positions, LinePattern.Solid);
                all[0].ChartSettings.IsPaused = isPaused;
                foreach (var item in updates)
                {
                    positions.OnNext(item);
                }

                var expected = 0.0;
                foreach (var (name, position) in updates)
                {
                    expected = !string.IsNullOrEmpty(name) && position is { } value ? value : expected;
                }

                var isDrawn = orientation is Level or Upright;
                var isRight = Array.TrueForAll(all, item => isDrawn ? PlotGenerators.IsNear(item.AxisLine!.Position, expected) : item.AxisLine is null)
                    && PlotGenerators.IsNear(basic.AxisLine!.Position, expected)
                    && basic.LineOrientation == Level
                    && all[^1].Axis == AxisNumber
                    && all[^1].LabelText == Label;
                foreach (var item in all)
                {
                    item.Dispose();
                }

                return isRight;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);
    }

    /// <summary>Checks every fixed line constructor draws the line at its position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedLine_IsDrawnAtItsPosition() =>
        await Assert.That(() => Gen.Select(Orientation, PlotGenerators.Value, Drawn.Of).Sample(
            static (orientation, position) =>
            {
                using var plot = new PlotControl();
                AxisLinesUI[] all =
                [
                    new(plot, position, LinePattern.Dotted, orientation),
                    new(plot, position, LinePattern.Dotted, orientation, AxisNumber),
                    new(plot, position, LinePattern.Dotted, orientation, AxisNumber, PlotGenerators.Red),
                    new(plot, position, LinePattern.Dotted, orientation, AxisNumber, PlotGenerators.Red, Label),
                ];
                using var basic = new AxisLinesUI(plot, position, LinePattern.Dotted);
                var isDrawn = orientation is Level or Upright;
                var isRight = Array.TrueForAll(
                        all,
                        item => isDrawn
                            ? PlotGenerators.IsNear(item.AxisLine!.Position, position) && item.AxisLine is VerticalLine == (orientation == Upright)
                            : item.AxisLine is null)
                    && basic.AxisLine is HorizontalLine
                    && (!isDrawn || all[^1].AxisLine!.LabelText == Label);
                foreach (var item in all)
                {
                    item.Dispose();
                }

                return isRight;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the lines can be added again by hand, and unmanaged disposal keeps the line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateLines_AddNewLines()
    {
        using var plot = new PlotControl();
        using var item = new AxisLinesUI(plot, 1, LinePattern.Solid);
        item.CreateVerticalLine();
        var vertical = item.AxisLine is VerticalLine { Position: 0 };
        item.CreateHorizontalLine();
        var horizontal = item.AxisLine is HorizontalLine { Position: 0 };
        var observed = new VerticalHorizontalAndLines(vertical, horizontal, PlotGenerators.ItemsOf(plot).Length);

        await Assert.That(observed.Vertical).IsTrue();
        await Assert.That(observed.Horizontal).IsTrue();
        await Assert.That(observed.Lines).IsEqualTo(AxisNumber + 1);
    }

    /// <summary>Checks another source can move a line, and the stored pattern is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateAxisLineSubscription_FollowsAnotherSource() =>
        await Assert.That(static () => PlotGenerators.Value.Sample(
            static position =>
            {
                using var positions = new Signal<AxisLinePosition>();
                using var plot = new PlotControl();
                using var item = new AxisLinesUI(plot, 0, LinePattern.Solid);
                item.UpdateAxisLineSubscription(positions);
                positions.OnNext(new(Label, position));
                item.LinePattern1 = LinePattern.Dotted;
                return PlotGenerators.IsNear(item.AxisLine!.Position, position) && item.LinePattern1.Equals(LinePattern.Dotted);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();
}
