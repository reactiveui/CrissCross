// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the draggable crosshair.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class Crosshair_UIPropertyTests
{
    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The furthest position tried.</summary>
    private const int FurthestPosition = 100;

    /// <summary>Gets the name and axis of the crosshair.</summary>
    private static CrosshairTarget Data => new("Cross", 0);

    /// <summary>Verifies every constructor keeps its flags, draws the line in the color and labels the pointer position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Constructors_KeepFlagsAndLabelThePointer() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[-FurthestPosition, FurthestPosition], Drawn.Of).Sample(
            static (dateTime, auto, manual, position) =>
            {
                var plot = new AvaPlot();
                using var pointer = new Signal<Coordinates>();
                using var plain = new Crosshair_UI(plot, Data, "Red");
                using var dated = new Crosshair_UI(plot, Data, "Red", dateTime);
                using var followed = new Crosshair_UI(plot, Data, "Red", dateTime, pointer);
                using var scaled = new Crosshair_UI(plot, Data, "Red", dateTime, auto);
                using var both = new Crosshair_UI(plot, Data, "Red", dateTime, auto, manual);
                using var all = new Crosshair_UI(plot, Data, "Red", dateTime, auto, manual, null);
                pointer.OnNext(new(position, position));
                var x = dateTime ? AxisDates.ToText(position, "T") : $"{(double)position:0.##}";
                return QueuedWork.Run(scaled.AutoScale == auto
                    && both.ManualScale == manual
                    && all.ManualScale == manual
                    && dated.PlotLine!.LineColor == ColorNames.Resolve("Red")
                    && followed.MouseCoordinatesObs is not null
                    && plain.MouseCoordinatesObs is null
                    && string.Equals(followed.ChartSettings.MarkerText.LabelText, $"{(double)position:0.##}\n{x}", StringComparison.Ordinal)
                    && string.Equals(plain.ChartSettings.ItemName, Data.Name, StringComparison.Ordinal)
                    && ReferenceEquals(plain.Plot, plot));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the create methods draw a draggable crosshair at the position in the color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCrosshair_DrawsAtThePosition() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-FurthestPosition, FurthestPosition], Gen.OneOf("Red", "#0000FF", "nonsense"), Drawn.Of).Sample(
            static (position, color) =>
            {
                using var cross = new Crosshair_UI(new(), Data, "Red");
                cross.CreateCrosshair(color);
                var atZero = cross.PlotLine!.Position.X.CompareTo(0) == 0;
                cross.CreateCrosshair(color, position);
                var line = cross.PlotLine!;
                return QueuedWork.Run(atZero
                    && line.Position.X.CompareTo(position) == 0
                    && line.LineColor == ColorNames.Resolve(color)
                    && line.HorizontalLine.IsDraggable
                    && line.VerticalLine.IsDraggable);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies missing options are refused, and release keeps the settings until disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Dispose_ReleasesTheSettings()
    {
        var cross = new Crosshair_UI(new(), Data, "Red");
        cross.ChartSettings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        var kept = !cross.ChartSettings.IsDisposed;
        cross.MouseCoordinatesObs = null;
        cross.Dispose();
        var observed = new KeptAndIsDisposed(kept, cross.ChartSettings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true));
        await Assert.That(static () => new Crosshair_UI(null!, Data, "Red", (CrosshairUIOptions)null!)).Throws<ArgumentNullException>();
    }
}
