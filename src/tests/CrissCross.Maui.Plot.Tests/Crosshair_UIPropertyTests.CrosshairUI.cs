// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="Crosshair_UI"/>.</summary>
public sealed class Crosshair_UIPropertyTests
{
    /// <summary>The latest OLE Automation date that the pointer reaches.</summary>
    private const double LastDate = 40_000;

    /// <summary>The label of the pointer at (1, 2).</summary>
    private const string PointerLabel = "2\n1";

    /// <summary>Checks every constructor adds a draggable crosshair and labels the pointer position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Constructors_AddACrosshairAndLabelThePointer() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.OneOf("Red", "Blue", "Green"), PlotGenerators.Value, Gen.Double[1, LastDate], Drawn.Of).Sample(
            static (isDate, auto, manual, color, y, x) =>
            {
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                Crosshair_UI[] all =
                [
                    new(plot, new CrosshairTarget("a", 0), color),
                    new(plot, new CrosshairTarget("b", 0), color, isDate),
                    new(plot, new CrosshairTarget("c", 0), color, isDate, auto),
                    new(plot, new CrosshairTarget("d", 0), color, isDate, auto, manual),
                    new(plot, new CrosshairTarget("e", 0), color, isDate, pointer),
                    new(plot, new CrosshairTarget("f", 0), color, isDate, auto, manual, pointer),
                    new(plot, new CrosshairTarget("g", 0), color, new CrosshairUIOptions(isDate, auto, manual, pointer, TimeProvider.System)),
                ];
                pointer.OnNext(new(x, y));
                var expected = isDate ? $"{y:0.##}\n{AxisDates.ToText(x, "T")}" : $"{y:0.##}\n{x:0.##}";

                var isRight = Array.TrueForAll(all, static item => item.PlotLine!.VerticalLine.IsDraggable && item.PlotLine.HorizontalLine.IsDraggable)
                    && all[4].ChartSettings.MarkerText.LabelText == expected
                    && all[6].ChartSettings.MarkerText.LabelText == expected
                    && all[0].MouseCoordinatesObs is null
                    && all[0].AutoScale
                    && all[2].AutoScale == auto
                    && all[3].ManualScale == manual
                    && all[6].ChartSettings.ItemName == "g"
                    && (isDate != PlotGenerators.IsNear(all[5].PlotLine!.Position.X, 0));
                foreach (var item in all)
                {
                    item.Dispose();
                }

                return isRight;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a crosshair lands where it is created, and keeps its pointer updates after unmanaged disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCrosshair_UsesThePosition() =>
        await Assert.That(static () => PlotGenerators.Value.Sample(
            static position =>
            {
                using var pointer = new Signal<Coordinates>();
                using var plot = new PlotControl();
                using var item = new Crosshair_UI(plot, new CrosshairTarget("a", 0), PlotGenerators.Red, false, pointer);
                item.CreateCrosshair(PlotGenerators.Red, position);
                var isPlaced = PlotGenerators.IsNear(item.PlotLine!.Position.X, position);
                item.CreateCrosshair(PlotGenerators.Red);
                pointer.OnNext(new(1, 1 + 1));
                item.Mode = (int)position;
                if (item.Mode != (int)position)
                {
                    return false;
                }

                return isPlaced && PlotGenerators.IsNear(item.PlotLine.Position.X, 0) && item.ChartSettings.MarkerText.LabelText == PointerLabel;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();
}
