// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the crosshair series over generated input.</summary>
public sealed class Crosshair_UIPropertyTests
{
    /// <summary>The first generated date as an axis position.</summary>
    private static readonly double FirstDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).ToOADate();

    /// <summary>The constructors, from the fewest arguments to the most.</summary>
    private enum Shape
    {
        /// <summary>Color only.</summary>
        Color = 0,

        /// <summary>Color and date flag.</summary>
        Date = 1,

        /// <summary>Date flag and pointer stream.</summary>
        DatePointer = 2,

        /// <summary>Date flag and automatic scaling.</summary>
        AutoScale = 3,

        /// <summary>Date flag and both scaling flags.</summary>
        ManualScale = 4,

        /// <summary>Every flag and the pointer stream.</summary>
        AllAndPointer = 5,

        /// <summary>An options object.</summary>
        Options = 6,
    }

    /// <summary>Checks every constructor names and colors the crosshair and applies its flags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_ApplyTheirArguments()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Shape>(), ChartGen.Name, ChartGen.NamedColor, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (shape, name, color, isDate, autoScale, manualScale) = input;
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                CrosshairTarget data = new(name, 0);
                using var line = shape switch
                {
                    Shape.Color => new Crosshair_UI(control, data, color),
                    Shape.Date => new Crosshair_UI(control, data, color, isDate),
                    Shape.DatePointer => new Crosshair_UI(control, data, color, isDate, pointer),
                    Shape.AutoScale => new Crosshair_UI(control, data, color, isDate, autoScale),
                    Shape.ManualScale => new Crosshair_UI(control, data, color, isDate, autoScale, manualScale),
                    Shape.AllAndPointer => new Crosshair_UI(control, data, color, isDate, autoScale, manualScale, pointer),
                    _ => new Crosshair_UI(control, data, color, new CrosshairUIOptions(isDate, autoScale, manualScale, null, TimeProvider.System)),
                };
                var isAutoScaled = shape < Shape.AutoScale || autoScale;
                var isManual = shape >= Shape.ManualScale && manualScale;
                var hasPointer = shape is Shape.DatePointer or Shape.AllAndPointer;
                return ReferenceEquals(line.Plot, control)
                    && line.AutoScale == isAutoScaled && line.ManualScale == isManual
                    && line.ChartSettings.ItemName == name && line.ChartSettings.Color == color
                    && line.MouseCoordinatesObs is null != hasPointer
                    && line.PlotLine!.IsVisible
                    && line.PlotLine.LineColor == CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color))
                    && (hasPointer && isDate ? line.PlotLine.X > FirstDate : line.PlotLine.X.CompareTo(0D) == 0);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the marker label shows each pointer position, as a time on a date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MouseCoordinatesObs_LabelsThePointer()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Select(Gen.Double[0, 1000], Gen.Double[-1000, 1000], Drawn.Of).Array[1, 5], Drawn.Of),
            static input =>
            {
                var (isDate, positions) = input;
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                using var line = new Crosshair_UI(control, new CrosshairTarget("a", 0), "Blue", isDate, pointer);
                var isSame = true;
                foreach (var (x, y) in positions)
                {
                    var across = isDate ? FirstDate + x : x;
                    pointer.OnNext(new(across, y));
                    var text = isDate
                        ? DateTime.FromOADate(across).ToString("T", CultureInfo.CurrentCulture)
                        : across.ToString("0.##", CultureInfo.CurrentCulture);
                    isSame = isSame && line.ChartSettings.MarkerText.LabelText == $"{y.ToString("0.##", CultureInfo.CurrentCulture)}\n{text}";
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each new crosshair is placed where asked, and members can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCrosshair_Plot_PlotLine_MouseCoordinatesObs_CanBeReplaced()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Value, ChartGen.NamedColor, Drawn.Of),
            static input =>
            {
                var (position, color) = input;
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                using var line = new Crosshair_UI(control, new CrosshairTarget("a", 0), "Blue");
                line.CreateCrosshair(color, position);
                var placed = line.PlotLine!;
                var expected = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color));
                var isPlaced = placed.X.CompareTo(position) == 0 && placed.LineColor == expected
                    && control.Plot.PlottableList.Contains(placed)
                    && placed.HorizontalLine.IsDraggable && placed.VerticalLine.IsDraggable;
                line.CreateCrosshair(color);
                var isReset = line.PlotLine!.X.CompareTo(0D) == 0 && !ReferenceEquals(line.PlotLine, placed);
                var other = new PlotControl();
                using var subscription = pointer.Subscribe(static _ => { });
                line.Plot = other;
                line.PlotLine = placed;
                line.MouseCoordinatesObs = subscription;
                return isPlaced && isReset && ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, placed)
                    && ReferenceEquals(line.MouseCoordinatesObs, subscription);
            });

        await Assert.That(done).IsTrue();
    }
}
