// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Input;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what the live chart does when the pointer is pressed, moved and released over it.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The width of the drawn plot.</summary>
    private const int Width = 400;

    /// <summary>The height of the drawn plot.</summary>
    private const int Height = 300;

    /// <summary>The span of each axis.</summary>
    private const double Span = 10;

    /// <summary>The first day of a date axis, as an OLE Automation value.</summary>
    private const double FirstDay = 45_000;

    /// <summary>A position that is no date.</summary>
    private const double NoDate = -10_000_000_000;

    /// <summary>The lowest place on an axis that a test puts the pointer, as a tenth of the span.</summary>
    private const int Low = 2;

    /// <summary>The highest place on an axis that a test puts the pointer, as a tenth of the span.</summary>
    private const int High = 8;

    /// <summary>How far a place read back from pixels may be from the place asked for.</summary>
    private const double Tolerance = 0.1;

    /// <summary>The bit of the Ctrl key in the modifier keys of Windows.</summary>
    private const int ControlBit = 2;

    /// <summary>Every modifier key of Windows held at once.</summary>
    private const int AllModifiers = 15;

    /// <summary>Checks only Ctrl with the left button adds a marker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddsCoordinateMarker_NeedsControlAndTheLeftButton()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, Gen.Int[0, AllModifiers], Drawn.Of),
            static input =>
            {
                var (isPressed, keys) = input;
                var button = isPressed ? MouseButtonState.Pressed : MouseButtonState.Released;
                return LiveChart.AddsCoordinateMarker(button, (ModifierKeys)keys) == (isPressed && (keys & ControlBit) != 0);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a marker press puts a marker and its text where the pointer is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PressPointer_AddsAMarkerWhereThePointerIs()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Low, High], Gen.Int[Low, High], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, isDate) = input;
                using var host = new ChartHost();
                var left = isDate ? FirstDay : 0;
                var pixel = Draw(host, isDate, left, x + left, y);
                _ = ChartPointerRules.Press(host.Model, pixel, addsMarker: true);
                if (host.Model.LabelCollection.Count != 1)
                {
                    return false;
                }

                var (marker, text) = host.Model.LabelCollection[0];
                var expectedX = isDate
                    ? DateTime.FromOADate(marker.Location.X).ToString("T", CultureInfo.CurrentCulture)
                    : marker.Location.X.ToString("F2", CultureInfo.CurrentCulture);
                return Math.Abs(marker.Location.X - (x + left)) < Tolerance
                    && Math.Abs(marker.Location.Y - y) < Tolerance
                    && text.Location == marker.Location
                    && text.LabelText.StartsWith($"X : {expectedX}", StringComparison.Ordinal)
                    && text.LabelText.EndsWith($"Y : {marker.Location.Y:F2}", StringComparison.Ordinal);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a date axis gets no marker and no tooltip where the pointer is at no date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PressPointer_OutsideEveryDate_AddsNothing()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Low, High], Gen.Int[Low, High], Drawn.Of),
            static input =>
            {
                var (x, y) = input;
                using var host = new ChartHost();
                var pixel = Draw(host, isDate: true, NoDate, NoDate + x, y);
                _ = ChartPointerRules.Press(host.Model, pixel, addsMarker: true);
                ChartPointer.PutUnderPointer(host.Chart, new(NoDate + x, y));
                ChartPointer.Move(host.Chart);
                return host.Model.LabelCollection.Count == 0 && host.Model.WpfPlot1vm!.ToolTip is null;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the tooltip names the place under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MovePointer_NamesThePlaceInTheTooltip()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Low, High], Gen.Int[Low, High], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (x, y, isDate) = input;
                using var host = new ChartHost();
                var left = isDate ? FirstDay : 0;
                _ = Draw(host, isDate, left, x + left, y);
                ChartPointer.PutUnderPointer(host.Chart, new(x + left, y));
                ChartPointer.Move(host.Chart);
                var place = host.Model.WpfPlot1vm!.Plot.GetCoordinates(ChartPointer.MousePixel(host.Chart), host.Model.XAxis1, host.Model.YAxisList[0]);
                var horizontal = isDate
                    ? DateTime.FromOADate(place.X).ToString("G", CultureInfo.CurrentCulture)
                    : place.X.ToString("F3", CultureInfo.CurrentCulture);
                return Equals(host.Model.WpfPlot1vm.ToolTip, $"X: {horizontal}{Environment.NewLine}Y: {place.Y:F3}");
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a line under the pointer follows a drag until the button is released, and input is off until then or while locked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ADraggedLine_FollowsThePointerUntilReleased()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Low, High], Gen.Int[Low, High], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (from, to, isVertical, isDate, isLocked) = input;
                using var host = new ChartHost();
                var left = isDate ? FirstDay : 0;

                // Opening the settings lays the chart out again, so it is done before the plot is drawn.
                if (!isLocked)
                {
                    ChartPointer.ToggleLock(host.Chart);
                }

                // The other line of the crosshair stays at the far corner, away from where the pointer goes.
                _ = Draw(host, isDate, left, left + from, from);
                host.Model.AddCrosshair();
                var crosshair = host.Model.CrosshairCollection[0].PlotLine!;
                crosshair.VerticalLine.X = isVertical ? left + from : left;
                crosshair.HorizontalLine.Y = isVertical ? 0 : from;
                var processor = host.Model.WpfPlot1vm!.UserInputProcessor;

                ChartPointer.PutUnderPointer(host.Chart, new(left + from, from));
                ChartPointer.Press(host.Chart);
                var isOff = !processor.IsEnabled;
                ChartPointer.PutUnderPointer(host.Chart, new(left + to, to));
                ChartPointer.Move(host.Chart);
                var moved = isVertical ? crosshair.VerticalLine.X - left : crosshair.HorizontalLine.Y;
                var shown = isVertical ? crosshair.VerticalLine.Text : crosshair.HorizontalLine.Text;
                var expected = $"{moved + (isVertical ? left : 0):0.00}";
                if (isVertical && isDate)
                {
                    expected = DateTime.FromOADate(crosshair.VerticalLine.X).ToString("T", CultureInfo.CurrentCulture);
                }

                ChartPointer.Release(host.Chart);
                var isReleased = processor.IsEnabled != isLocked;
                ChartPointer.PutUnderPointer(host.Chart, new(left + from, from));
                ChartPointer.Move(host.Chart);
                var stayed = isVertical ? crosshair.VerticalLine.X - left : crosshair.HorizontalLine.Y;
                return isOff && isReleased && Math.Abs(moved - to) < Tolerance && Math.Abs(stayed - to) < Tolerance && shown == expected;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the pointer takes the drag cursor of the line it is over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MovePointer_OverALine_ShowsItsDragCursor()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[Low, High], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (at, isVertical) = input;
                using var host = new ChartHost();
                _ = Draw(host, isDate: false, 0, at, at);
                host.Model.AddCrosshair();
                var crosshair = host.Model.CrosshairCollection[0].PlotLine!;
                crosshair.VerticalLine.X = isVertical ? at : 0;
                crosshair.HorizontalLine.Y = isVertical ? 0 : at;
                crosshair.VerticalLine.IsDraggable = true;
                crosshair.HorizontalLine.IsDraggable = true;
                try
                {
                    ChartPointer.PutUnderPointer(host.Chart, new(at, at));
                    ChartPointer.Move(host.Chart);
                    var overLine = Mouse.OverrideCursor;
                    ChartPointer.PutUnderPointer(host.Chart, new(at + 1, at + 1));
                    ChartPointer.Move(host.Chart);
                    return overLine == (isVertical ? Cursors.SizeWE : Cursors.SizeNS) && Mouse.OverrideCursor == Cursors.Arrow;
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the events of the chart grid reach the pointer handling.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChartGridEvents_ReachThePointerHandling()
    {
        using var host = new ChartHost();
        _ = Draw(host, isDate: false, 0, Low, Low);
        var grid = host.Chart.MainChartGrid;
        var processor = host.Model.WpfPlot1vm!.UserInputProcessor;
        ChartPointer.ToggleLock(host.Chart);
        grid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseDownEvent });
        grid.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });
        var hasTooltip = host.Model.WpfPlot1vm.ToolTip is string;
        processor.Disable();
        grid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseUpEvent });

        await Assert.That(hasTooltip && processor.IsEnabled).IsTrue();
    }

    /// <summary>Draws a chart whose axes each span ten units, and gives the pixel of a place on it.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="isDate">Whether the X axis shows dates.</param>
    /// <param name="left">The lowest X value.</param>
    /// <param name="x">The X value of the place.</param>
    /// <param name="y">The Y value of the place.</param>
    /// <returns>The pixel of the place.</returns>
    private static Pixel Draw(ChartHost host, bool isDate, double left, double x, double y)
    {
        var model = host.Model;
        model.YAxesSetup(new(["Value"], ["#FF0000"]));
        model.IsXAxisDateTime = isDate;
        model.CreateAxisWithPoints();
        var plot = model.WpfPlot1vm!.Plot;
        plot.Axes.SetLimitsX(left, left + Span, model.XAxis1);
        plot.Axes.SetLimitsY(0, Span, model.YAxisList[0]);
        _ = plot.GetImage(Width, Height);
        return Pixel(host, x, y);
    }

    /// <summary>Gives the pixel of a place on a drawn chart.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="x">The X value of the place.</param>
    /// <param name="y">The Y value of the place.</param>
    /// <returns>The pixel of the place.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Pixel Pixel(ChartHost host, double x, double y) =>
        host.Model.WpfPlot1vm!.Plot.GetPixel(new(x, y), host.Model.XAxis1, host.Model.YAxisList[0]);
}
