// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the fixed axis lines.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class AxisLinesUIPropertyTests
{
    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The furthest position tried.</summary>
    private const int FurthestPosition = 100;

    /// <summary>The largest axis number tried.</summary>
    private const int LargestAxis = 3;

    /// <summary>The label of a horizontal line.</summary>
    private const string Horizontal = "Horizontal";

    /// <summary>An orientation, sometimes one that draws nothing.</summary>
    private static readonly Gen<string> Orientation = Gen.OneOf(Horizontal, "Vertical", "Diagonal");

    /// <summary>Verifies every fixed line constructor draws the chosen line at the position, or none for an unknown orientation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedConstructors_DrawTheChosenLine() =>
        await Assert.That(static () => Gen.Select(Orientation, Gen.Int[-FurthestPosition, FurthestPosition], Gen.Int[0, LargestAxis], Gen.String, Drawn.Of).Sample(
            static (orientation, position, axis, text) =>
            {
                var plot = new AvaPlot();
                var pattern = LinePattern.Dashed;
                using var plain = new AxisLinesUI(plot, position, in pattern);
                using var typed = new AxisLinesUI(plot, position, in pattern, orientation);
                using var numbered = new AxisLinesUI(plot, position, in pattern, orientation, axis);
                using var colored = new AxisLinesUI(plot, position, in pattern, orientation, axis, "Red");
                using var labelled = new AxisLinesUI(plot, position, in pattern, orientation, axis, "#0000FF", text);
                return QueuedWork.Run(Draws(plain.AxisLine, Horizontal, position)
                    && Draws(typed.AxisLine, orientation, position)
                    && Draws(numbered.AxisLine, orientation, position)
                    && numbered.Axis == axis
                    && Draws(colored.AxisLine, orientation, position)
                    && (colored.AxisLine is null || colored.AxisLine.LineColor == ColorNames.Resolve("Red"))
                    && string.Equals(labelled.LabelText, text, StringComparison.Ordinal)
                    && string.Equals(labelled.LineOrientation, orientation, StringComparison.Ordinal)
                    && labelled.LinePattern1.Equals(pattern)
                    && ReferenceEquals(labelled.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every observable line constructor follows named positions and ignores the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObservableConstructors_FollowNamedPositions() =>
        await Assert.That(static () => Gen.Select(
            Orientation,
            Gen.Select(ControlSamples.Name, Gen.Int[-FurthestPosition, FurthestPosition].Nullable(), Drawn.Of).Array[1, 5],
            Gen.Bool,
            Drawn.Of).Sample(
            static (orientation, moves, paused) =>
            {
                var plot = new AvaPlot();
                using var data = new Signal<AxisLinePosition>();
                var pattern = LinePattern.Solid;
                using var plain = new AxisLinesUI(plot, data, pattern);
                using var typed = new AxisLinesUI(plot, data, pattern, orientation);
                using var numbered = new AxisLinesUI(plot, data, pattern, orientation, 1);
                using var colored = new AxisLinesUI(plot, data, pattern, orientation, 1, "Red");
                using var labelled = new AxisLinesUI(plot, data, pattern, orientation, 1, "Red", "Label");
                labelled.ChartSettings.IsPaused = paused;
                var expected = 0;
                var name = "---";
                foreach (var (next, position) in moves)
                {
                    data.OnNext(new(next, position));
                    if (string.IsNullOrEmpty(next) || position is null)
                    {
                        continue;
                    }

                    expected = position.Value;
                    name = next;
                }

                return QueuedWork.Run(Draws(plain.AxisLine, Horizontal, expected)
                    && Draws(typed.AxisLine, orientation, expected)
                    && Draws(numbered.AxisLine, orientation, expected)
                    && Draws(colored.AxisLine, orientation, expected)
                    && (labelled.AxisLine is null || string.Equals(labelled.ChartSettings.ItemName, name, StringComparison.Ordinal)));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the create methods draw a line at zero or at the position, and release keeps the settings until disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateLines_ReplaceTheLine()
    {
        var line = new AxisLinesUI(new(), 1, LinePattern.Solid);
        line.CreateVerticalLine();
        var vertical = Draws(line.AxisLine, "Vertical", 0);
        line.CreateHorizontalLine();
        var horizontal = Draws(line.AxisLine, Horizontal, 0);
        var kept = !line.ChartSettings.IsDisposed;
        line.Dispose();
        var observed = new CreateLinesReplaceTheLineObservation(vertical, horizontal, kept, line.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true, true, true));
    }

    /// <summary>Verifies a line follows the last named position of a stream given to it later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateAxisLineSubscription_FollowsTheLastPosition() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(string.Empty, "Limit"), Gen.Int[-FurthestPosition, FurthestPosition], Drawn.Of).Array.Sample(
            static updates =>
            {
                var pattern = LinePattern.Solid;
                using var line = new AxisLinesUI(new(), 0, in pattern);
                using var source = new Signal<AxisLinePosition>();
                line.UpdateAxisLineSubscription(source);
                double expected = 0;
                foreach (var (name, position) in updates)
                {
                    source.OnNext(new(name, position));
                    expected = name.Length > 0 ? position : expected;
                }

                return QueuedWork.Run(line.AxisLine!.Position.CompareTo(expected) == 0);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the line drawn for an orientation.</summary>
    /// <param name="line">The line, if one was drawn.</param>
    /// <param name="orientation">The orientation asked for.</param>
    /// <param name="position">The position expected.</param>
    /// <returns>Whether the line matches.</returns>
    private static bool Draws(IAxisLine? line, string orientation, double position) => orientation switch
    {
        Horizontal => line is HorizontalLine && line.Position.CompareTo(position) == 0,
        "Vertical" => line is VerticalLine && line.Position.CompareTo(position) == 0,
        _ => line is null,
    };
}
