// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the axis lines over generated input.</summary>
public sealed class AxisLinesUIPropertyTests
{
    /// <summary>The horizontal direction.</summary>
    private const string Across = "Horizontal";

    /// <summary>The vertical direction.</summary>
    private const string Up = "Vertical";

    /// <summary>The default color.</summary>
    private const string DefaultColor = "Blue";

    /// <summary>The default label.</summary>
    private const string DefaultText = "---";

    /// <summary>Known and unknown directions.</summary>
    private static readonly Gen<string> Orientation = Gen.OneOf(Across, Up, "horizontal", string.Empty);

    /// <summary>Line styles.</summary>
    private static readonly Gen<LinePattern> Pattern = Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.Dotted);

    /// <summary>The last argument that a constructor is given after the plot, position and line style.</summary>
    private enum Last
    {
        /// <summary>The line style.</summary>
        Pattern = 0,

        /// <summary>The direction.</summary>
        Orientation = 1,

        /// <summary>The axis number.</summary>
        Axis = 2,

        /// <summary>The color.</summary>
        Color = 3,

        /// <summary>The label.</summary>
        Text = 4,
    }

    /// <summary>Checks every fixed constructor places a line of its direction, or none for an unknown direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedConstructors_PlaceTheLine()
    {
        var done = await ChartGen.Holds(
            Gen.Select(
                Gen.Enum<Last>(),
                Gen.Select(ChartGen.Value, Pattern, Orientation, Drawn.Of),
                Gen.Select(Gen.Int[0, ChartGen.Longest], ChartGen.NamedColor, ChartGen.Name, Drawn.Of),
                Drawn.Of),
            static input =>
            {
                var (last, (position, pattern, orientation), (axis, color, text)) = input;
                var control = new PlotControl();
                using var line = last switch
                {
                    Last.Pattern => new AxisLinesUI(control, position, pattern),
                    Last.Orientation => new AxisLinesUI(control, position, pattern, orientation),
                    Last.Axis => new AxisLinesUI(control, position, pattern, orientation, axis),
                    Last.Color => new AxisLinesUI(control, position, pattern, orientation, axis, color),
                    _ => new AxisLinesUI(control, position, pattern, orientation, axis, color, text),
                };
                var direction = last == Last.Pattern ? Across : orientation;
                return HasSettings(line, control, pattern, direction, last >= Last.Axis ? axis : 0, last >= Last.Color ? color : DefaultColor, last == Last.Text ? text : DefaultText)
                    && IsPlaced(line, direction, position);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks every streaming constructor moves its line to the last complete position and takes its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamConstructors_FollowThePosition()
    {
        var moves = Gen.Select(
            Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)string.Empty), ChartGen.Name.Select(static name => (string?)name)),
            Gen.OneOf(Gen.Const((double?)null), ChartGen.Value.Select(static value => (double?)value)),
            Gen.Bool,
            static (name, position, paused) => new NamePositionAndPaused(name, position, paused));
        var done = await ChartGen.Holds(
            Gen.Select(
                Gen.Enum<Last>(),
                Gen.Select(Pattern, Orientation, moves.Array[0, ChartGen.Longest], Drawn.Of),
                Gen.Select(Gen.Int[0, ChartGen.Longest], ChartGen.NamedColor, ChartGen.Name, Drawn.Of),
                Drawn.Of),
            static input =>
            {
                var (last, (pattern, orientation, changes), (axis, color, text)) = input;
                var control = new PlotControl();
                using var data = new Signal<AxisLinePosition>();
                using var line = last switch
                {
                    Last.Pattern => new AxisLinesUI(control, data, pattern),
                    Last.Orientation => new AxisLinesUI(control, data, pattern, orientation),
                    Last.Axis => new AxisLinesUI(control, data, pattern, orientation, axis),
                    Last.Color => new AxisLinesUI(control, data, pattern, orientation, axis, color),
                    _ => new AxisLinesUI(control, data, pattern, orientation, axis, color, text),
                };
                var direction = last == Last.Pattern ? Across : orientation;
                return HasSettings(line, control, pattern, direction, last >= Last.Axis ? axis : 0, last >= Last.Color ? color : DefaultColor, last == Last.Text ? text : DefaultText)
                    && Follows(line, data, direction, changes);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a line can be created again in either direction, and a second stream moves it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateLines_UpdateAxisLineSubscription_MoveTheLine()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Value, ChartGen.Value, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (position, next, isAcross) = input;
                var control = new PlotControl();
                using var data = new Signal<AxisLinePosition>();
                using var line = new AxisLinesUI(control, 0, LinePattern.Solid, "unknown");
                if (isAcross)
                {
                    line.CreateHorizontalLine();
                }
                else
                {
                    line.CreateVerticalLine();
                }

                var isAtZero = IsPlaced(line, isAcross ? Across : Up, 0);
                if (isAcross)
                {
                    line.CreateHorizontalLine(position);
                }
                else
                {
                    line.CreateVerticalLine(position);
                }

                var isPlaced = IsPlaced(line, isAcross ? Across : Up, position);
                line.UpdateAxisLineSubscription(data);
                data.OnNext(new(DefaultColor, next));
                return isAtZero && isPlaced && IsPlaced(line, isAcross ? Across : Up, next) && control.Plot.PlottableList.Count == 2;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks every member gives back what it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_KeepTheirValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, Gen.Int, Pattern, Drawn.Of),
            static input =>
            {
                var (text, axis, pattern) = input;
                using var line = new AxisLinesUI(new PlotControl(), 0, LinePattern.Solid);
                var other = new PlotControl();
                var settings = new ChartObjects();
                var drawn = other.Plot.Add.VerticalLine(0);
                line.ChartSettings = settings;
                line.LineOrientation = text;
                line.LabelText = text;
                line.Axis = axis;
                line.LinePattern1 = pattern;
                line.Plot = other;
                line.AxisLine = drawn;
                return ReferenceEquals(line.ChartSettings, settings) && line.LineOrientation == text && line.LabelText == text
                    && line.Axis == axis && line.LinePattern1 == pattern && ReferenceEquals(line.Plot, other)
                    && ReferenceEquals(line.AxisLine, drawn);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a new line holds the constructor arguments.</summary>
    /// <param name="line">The line.</param>
    /// <param name="control">The plot.</param>
    /// <param name="pattern">The line style.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="axis">The axis number.</param>
    /// <param name="color">The color name.</param>
    /// <param name="text">The label.</param>
    /// <returns>True if all match.</returns>
    private static bool HasSettings(AxisLinesUI line, PlotControl control, LinePattern pattern, string direction, int axis, string color, string text) =>
        ReferenceEquals(line.Plot, control) && line.LinePattern1 == pattern && line.LineOrientation == direction
        && line.Axis == axis && line.ChartSettings.Color == color && line.LabelText == text
        && (line.AxisLine is null || (line.AxisLine.LabelText == text && line.AxisLine.LinePattern == pattern));

    /// <summary>Checks the line matches its direction and position.</summary>
    /// <param name="line">The line.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="position">The position.</param>
    /// <returns>True if it does; an unknown direction must have no line.</returns>
    private static bool IsPlaced(AxisLinesUI line, string direction, double position) => direction switch
    {
        Across => line.AxisLine is HorizontalLine && line.AxisLine.Position.CompareTo(position) == 0,
        Up => line.AxisLine is VerticalLine && line.AxisLine.Position.CompareTo(position) == 0,
        _ => line.AxisLine is null,
    };

    /// <summary>Sends moves and compares the line with the last complete one.</summary>
    /// <param name="line">The line.</param>
    /// <param name="data">The stream that moves it.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="changes">The moves.</param>
    /// <returns>True if every move leaves the expected position and name.</returns>
    private static bool Follows(AxisLinesUI line, Signal<AxisLinePosition> data, string direction, NamePositionAndPaused[] changes)
    {
        var position = 0D;
        var name = line.ChartSettings.ItemName;
        foreach (var (nextName, nextPosition, isPaused) in changes)
        {
            line.ChartSettings.IsPaused = isPaused;
            data.OnNext(new(nextName, nextPosition));
            if (direction is Across or Up && !string.IsNullOrEmpty(nextName) && nextPosition is { } moved)
            {
                position = moved;
                name = nextName;
            }

            if (!IsPlaced(line, direction, position) || line.ChartSettings.ItemName != name)
            {
                return false;
            }
        }

        return true;
    }
}
