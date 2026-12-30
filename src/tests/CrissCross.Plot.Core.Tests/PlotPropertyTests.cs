// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.CatalogueCases;
using static CrissCross.Plot.Core.Tests.MemoryLimitCases;
using static CrissCross.Plot.Core.Tests.PlotCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlotPlot = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how a plot turns pixels into positions on its axes, and finds what is under the pointer.</summary>
public sealed partial class PlotPropertyTests
{
    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const double Tolerance = 0.05;

    /// <summary>The width and height of each drawing.</summary>
    private const int Size = 280;

    /// <summary>The largest value at the start of an axis.</summary>
    private const int MaximumValue = 100;

    /// <summary>The largest search radius, in pixels.</summary>
    private const int MaximumRadius = 20;

    /// <summary>The largest scale of the plot.</summary>
    private const int MaximumScale = 3;

    /// <summary>The largest side of a picture.</summary>
    private const int Side = 24;

    /// <summary>Makes plots with either axis reversed, at any scale.</summary>
    private static readonly Gen<View> _views =
        from left in Gen.Int[-MaximumValue, MaximumValue]
        from bottom in Gen.Int[-MaximumValue, MaximumValue]
        from width in Gen.Int[1, MaximumValue]
        from height in Gen.Int[1, MaximumValue]
        from reversedX in Gen.Bool
        from reversedY in Gen.Bool
        from scale in Gen.Int[1, MaximumScale]
        from x in Gen.Int[0, Size]
        from y in Gen.Int[0, Size]
        from radius in Gen.Int[1, MaximumRadius]
        select new View(left, bottom, reversedX ? -width : width, reversedY ? -height : height, scale, new(x, y), radius);

    /// <summary>Checks a label keeps any text, and any size that is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetLabel_KeepsTheTextAndGivenSize()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.String, Gen.Int[1, MaximumValue], Gen.Bool, Drawn.Of), static input =>
        {
            var (text, size, hasSize) = input;
            LabelStyle style = new();
            var before = style.FontSize;

            Plot.SetLabel(style, text, hasSize ? size : null);

            return style.Text == text && Exactly.Same(style.FontSize, hasSize ? size : before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot drawn on a surface is laid out at exactly the size of the surface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderOnASurface_LaysTheFigureOutAtItsSize()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Size + Size], Gen.Int[1, Size + Size], Drawn.Of), static input =>
        {
            var (width, height) = input;
            using var plot = new Plot();
            using var surface = SkiaSharp.SKSurface.Create(new SKImageInfo(width, height));
            plot.Render(surface);
            PixelRect expected = new(0, width, height, 0);
            return plot.LastRender.FigureRect.Equals(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot drawn on a scaled surface is laid out in the coordinates of the canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderOnAScaledSurface_LaysTheFigureOutInCanvasUnits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Size], Gen.Int[1, Size], Gen.Int[1, MaximumScale], Drawn.Of), static input =>
        {
            var (width, height, scale) = input;
            using var plot = new Plot();
            using var surface = SkiaSharp.SKSurface.Create(new SKImageInfo(width * scale, height * scale));
            surface.Canvas.Scale(scale);
            plot.Render(surface);
            PixelRect expected = new(0, width, height, 0);
            return plot.LastRender.FigureRect.Equals(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a canvas squashed flat has no area to draw in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderOnAFlattenedSurface_HasNoFigure()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Size], Gen.Int[1, Size], Drawn.Of), static input =>
        {
            var (width, height) = input;
            using var plot = new Plot();
            using var surface = SkiaSharp.SKSurface.Create(new SKImageInfo(width, height));
            surface.Canvas.Scale(0);
            plot.Render(surface);
            PixelRect expected = new(0, 0, 0, 0);
            return plot.LastRender.FigureRect.Equals(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a pixel turned into a position and back is the same pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixel_SurvivesTheRoundTrip()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = view.Open();
            return IsClose(plot.GetPixel(plot.GetCoordinates(view.Pointer)), view.Pointer)
                && plot.GetCoordinates(view.Pointer.X, view.Pointer.Y) == plot.GetCoordinates(view.Pointer);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the area around the pointer reaches the search radius on every side, even on reversed axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Area_SurroundsThePointer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(_views, static view =>
        {
            using var plot = view.Open();
            var pointer = plot.GetCoordinates(view.Pointer);
            var fromPixel = plot.GetCoordinateRect(view.Pointer, view.Radius);
            return fromPixel == plot.GetCoordinateRect(view.Pointer.X, view.Pointer.Y, view.Radius)
                && Reaches(plot, view, fromPixel)
                && Reaches(plot, view, plot.GetCoordinateRect(pointer, view.Radius))
                && fromPixel.Contains(pointer);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis beside each edge of the data is found, and none is found over the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axis_IsFoundBesideTheData()
    {
        using var plot = new Plot();
        plot.DrawLayout(Size, Size);
        var data = plot.LastRender.DataRect;

        await Assert.That(plot.GetAxis(new(data.Left - 1, data.Center.Y))).IsSameReferenceAs(plot.Axes.Left);
        await Assert.That(plot.GetAxis(new(data.Center.X, data.Bottom + 1))).IsSameReferenceAs(plot.Axes.Bottom);
        await Assert.That(plot.GetAxis(data.Center)).IsNull();
    }

    /// <summary>Checks the pointer can move over a plot that was never drawn, or has a new axis that is not drawn yet.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panel_IsNotFoundBeforeItIsDrawn()
    {
        using var plot = new Plot();
        await Assert.That(plot.GetPanel(new(1, 1), axesOnly: false)).IsNull();

        plot.DrawLayout(Size, Size);
        var data = plot.LastRender.DataRect;
        var added = plot.Axes.AddLeftAxis();

        await Assert.That(plot.GetPanel(new(data.Left - 1, data.Center.Y), axesOnly: false)).IsSameReferenceAs(plot.Axes.Left);
        await Assert.That(plot.GetAxis(data.Center)).IsNull();

        plot.DrawLayout(Size, Size);
        await Assert.That(plot.LastRender.Layout.PanelSizes.ContainsKey(added)).IsTrue();
    }

    /// <summary>Checks the newest item under the pointer is the one that can be dragged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handle_BelongsToTheNewestItem()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(0, 1, 0, 1);
        plot.DrawLayout(Size, Size);
        var pointer = plot.LastRender.DataRect.Center;
        await Assert.That(plot.GetInteractiveHandle(pointer.X, pointer.Y)).IsNull();

        var position = plot.GetCoordinates(pointer);
        _ = plot.Add.InteractiveMarker(position);
        var newest = plot.Add.InteractiveMarker(position);
        _ = plot.Add.Marker(position);

        var handle = plot.GetInteractiveHandle(pointer.X, pointer.Y);
        await Assert.That(handle?.Parent).IsSameReferenceAs(newest);
        await Assert.That(plot.GetInteractiveHandle(pointer.X + Size, pointer.Y)).IsNull();
    }

    /// <summary>Checks a background set to null draws nothing there, and the plot still closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullBackgrounds_DrawNothingAndClose()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (noData, noFigure, clear) = input;
            var plot = new Plot();
            plot.Grid.IsVisible = false;
            plot.RenderManager.ClearCanvasBeforeEachRender = clear;
            plot.FigureBackground.Color = Colors.Blue;
            plot.DataBackground.Color = Colors.Red;
            if (noData)
            {
                plot.DataBackground = null!;
            }

            if (noFigure)
            {
                plot.FigureBackground = null!;
            }

            SKImageInfo info = new(AbsentInputCases.Side, AbsentInputCases.Side, SKColorType.Rgba8888, SKAlphaType.Premul);
            using var surface = SKSurface.Create(info);
            plot.Render(surface.Canvas, AbsentInputCases.Side, AbsentInputCases.Side);
            using var image = surface.Snapshot();
            using var pixels = SKBitmap.FromImage(image);
            var data = plot.RenderManager.LastRender.DataRect;
            var corner = pixels.GetPixel(0, 0);
            var middle = pixels.GetPixel((int)data.Center.X + 1, (int)data.Center.Y + 1);
            plot.Dispose();

            var figureColor = noFigure ? default(SKColor) : Colors.Blue.ToSKColor();
            var dataColor = noData ? figureColor : Colors.Red.ToSKColor();
            return corner == figureColor && middle == dataColor;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a menu a control offers is told what the library needs to tell it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotMenus_CanBeEdited()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, CatalogueCases.Most], static count =>
        {
            using var plot = new Plot();
            var invoked = 0;
            var ok = true;
            foreach (var menu in new IPlotMenu[] { new RecordingMenu() })
            {
                menu.Reset();
                menu.Clear();
                for (var index = 0; index < count; index++)
                {
                    menu.Add("entry", _ => invoked++);
                }

                menu.AddSeparator();
                menu.ContextMenuItems[0].OnInvoke(plot);
                menu.ShowContextMenu(new(count, count));
                ok &= menu.ContextMenuItems.Count == count + 1 && menu.ContextMenuItems[count].IsSeparator && invoked == 1;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest point along the X axis is the point under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Nearest_FindsThePointUnderThePointer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(DataLoggerCases.SampleValues, Gen.Int[0, DataLoggerCases.Maximum - 1], Drawn.Of), static input =>
        {
            var (values, chosen) = input;
            var index = chosen % values.Length;
            using var plot = new Plot();
            var logger = plot.Add.DataLogger();
            foreach (var value in values)
            {
                logger.Add(value);
            }

            _ = plot.GetImage(DataLoggerCases.Size, DataLoggerCases.Size);
            plot.Axes.SetLimits(0, DataLoggerCases.Maximum, -DataLoggerCases.Largest, DataLoggerCases.Largest);
            var rect = new PixelRect(0, DataLoggerCases.Size, DataLoggerCases.Size, 0);
            var found = logger.GetNearestX(new(index, values[index]), rect);
            return found.Index == index && Exactly.Same(found.Y, values[index]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks turning a plot round before it has a view frames the data first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TurningRoundWithoutAView_FramesTheDataFirst()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (across, up, which) = input;
            using var plot = new Plot();
            _ = plot.Add.Marker(across.First, up.First);
            _ = plot.Add.Marker(across.Second, up.Second);
            var axes = plot.Axes;
            Action turn = which switch
            {
                0 => axes.InvertX,
                1 => axes.InvertY,
                LimitCases.Third => axes.RectifyX,
                _ => axes.RectifyY,
            };
            turn();
            var limits = axes.GetLimits();
            var framedX = Math.Abs(limits.HorizontalSpan) >= Math.Abs(across.Second - across.First);
            var framedY = Math.Abs(limits.VerticalSpan) >= Math.Abs(up.Second - up.First);
            return framedX && framedY && limits.Left < limits.Right == (which != 0) && limits.Bottom < limits.Top == (which != 1);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks data anywhere on the number line can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtremeData_IsDrawn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Anywhere, Anywhere, Anywhere, Anywhere, Drawn.Of), static input =>
        {
            var (firstX, secondX, firstY, secondY) = input;
            using var plot = new Plot();
            double[] across = [firstX, secondX];
            double[] up = [firstY, secondY];
            _ = plot.Add.Scatter(across, up);
            using var image = plot.GetImage(SmallSide, SmallSide);
            var limits = plot.Axes.GetLimits();
            return double.IsFinite(limits.HorizontalSpan) && double.IsFinite(limits.VerticalSpan);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks moving an item to the front or back changes only its place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Items_MoveToTheFrontOrBack()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, PlotCases.Maximum], Gen.Int[0, PlotCases.Maximum - 1], Gen.Int[0, PlotCases.Moves - 1], Drawn.Of), static input =>
        {
            var (count, chosen, move) = input;
            using var plot = new Plot();
            var items = new List<IPlottable>();
            for (var index = 0; index < count; index++)
            {
                items.Add(plot.Add.Marker(index, index));
            }

            var item = items[chosen % count];
            switch (move)
            {
                case 0:
                {
                    plot.MoveToTop(item);
                    break;
                }

                case 1:
                {
                    plot.MoveToBottom(item);
                    break;
                }

                case PlotCases.Two:
                {
                    plot.MoveToFront(item);
                    break;
                }

                default:
                {
                    plot.MoveToBack(item);
                    break;
                }
            }

            _ = items.Remove(item);
            items.Insert(move % PlotCases.Two == 0 ? items.Count : 0, item);
            return PlotCases.Same(plot.PlottableList, items);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a place on the plot and the coordinate there agree, and the axis, panel and handle under the pointer are found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointer_FindsWhatIsUnderIt()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, PlotCases.Largest - 1], Gen.Int[1, PlotCases.Largest - 1], Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            var line = plot.Add.InteractiveVerticalLine(x);
            var nothing = plot.GetPanel(default, axesOnly: false) is null;
            plot.Axes.SetLimits(0, PlotCases.Largest, 0, PlotCases.Largest);
            _ = plot.GetImage(PlotCases.Width, PlotCases.Height);
            var pixel = plot.GetPixel(new(x, y));
            var back = plot.GetCoordinates(pixel);
            var data = plot.RenderManager.LastRender.DataRect;
            var below = new Pixel(data.HorizontalCenter, data.Bottom + PlotCases.Two);
            var handle = plot.GetInteractiveHandle(pixel.X, pixel.Y);
            return nothing
                && Math.Abs(back.X - x) < 1 && Math.Abs(back.Y - y) < 1
                && plot.GetPixel(new(x, y), plot.Axes.Bottom, plot.Axes.Left) == pixel
                && plot.GetAxis(below) == plot.Axes.Bottom
                && plot.GetPanel(below, axesOnly: false) == (IPanel)plot.Axes.Bottom
                && plot.GetAxis(data.Center) is null
                && handle is { } found && found.Index == 0 && ReferenceEquals(line.GetHandle(plot.GetCoordinateRect(pixel.X, pixel.Y))?.GetType(), found.GetType())
                && plot.GetInteractiveHandle(data.Left - PlotCases.Width, data.Top - PlotCases.Height) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a style taken from one plot and given to another makes the same colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_AreCopiedBetweenPlots()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.UInt, Gen.UInt, Gen.Bool, Drawn.Of), static input =>
        {
            var (figure, data, throughStyle) = input;
            using var source = new Plot();
            using var target = new Plot();
            source.FigureBackground.Color = Color.FromARGB(figure);
            source.DataBackground.Color = Color.FromARGB(data);
            if (throughStyle)
            {
                target.SetStyle(source.GetStyle());
            }
            else
            {
                target.SetStyle(source);
            }

            return target.FigureBackground.Color == Color.FromARGB(figure)
                && target.DataBackground.Color == Color.FromARGB(data)
                && !target.IsSyncEntered
                && target.Benchmark is Benchmark;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a plot's borders are drawn and its handlers are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_AreDrawnAndKept()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, PlotCases.Maximum], Gen.Bool, Drawn.Of), static input =>
        {
            var (width, data) = input;
            using var plot = new Plot();
            EventHandler<InteractiveHandle> ignore = static (_, _) => { };
            plot.HandlePressed = ignore;
            plot.HandleMoved = plot.HandlePressed;
            plot.HandleReleased = plot.HandlePressed;
            plot.HandleHoverChanged = static (_, _) => { };
            var before = plot.GetImage(PlotCases.Width, PlotCases.Height).GetImageBytes();
            var border = data ? plot.DataBorder : plot.FigureBorder;
            border.Width = width + 1;
            border.Color = Colors.Red;
            var after = plot.GetImage(PlotCases.Width, PlotCases.Height).GetImageBytes();
            return !before.AsSpan().SequenceEqual(after)
                && plot.HandleMoved == plot.HandlePressed && plot.HandleReleased == plot.HandlePressed && plot.HandleHoverChanged is not null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlotPlot>(PlotPlotCases.ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks titles, labels, grids and legends are set and shown as asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Titles_GridsAndLegends_AreShownAsAsked()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, PlotCases.Maximum], Gen.Int[1, PlotCases.Largest], Gen.Bool, Gen.Int[0, PlotCases.Moves - 1], Drawn.Of),
            static input =>
        {
            var (text, size, flag, side) = input;
            using var plot = new Plot();
            var across = $"{text}x";
            var up = $"{text}y";
            plot.Title(text, size);
            plot.XLabel(across, size);
            plot.YLabel(up, size);
            var titled = plot.Axes.Title.Label.Text == text && PlotCases.Sized(plot.Axes.Title.Label.FontSize, size) && plot.Axes.Title.IsVisible
                && plot.Axes.Bottom.Label.Text == across && PlotCases.Sized(plot.Axes.Bottom.Label.FontSize, size)
                && plot.Axes.Left.Label.Text == up && PlotCases.Sized(plot.Axes.Left.Label.FontSize, size);
            plot.Title();
            plot.XLabel(text);
            plot.YLabel(text);
            var kept = plot.Axes.Title.Label.Text == text && PlotCases.Sized(plot.Axes.Bottom.Label.FontSize, size) && plot.Axes.Left.Label.Text == text;
            plot.Title(flag);
            var shown = plot.Axes.Title.IsVisible == flag;

            plot.HideAxesAndGrid();
            var hidden = !plot.Grid.IsVisible && !plot.Axes.Bottom.IsVisible;
            plot.ShowAxesAndGrid();
            var restored = plot.Grid.IsVisible && plot.Axes.Bottom.IsVisible;
            plot.HideGrid();
            plot.ShowGrid();

            var legend = plot.ShowLegend();
            var on = legend.IsVisible && legend == plot.Legend;
            _ = plot.ShowLegend(Alignment.UpperCenter);
            var aligned = legend.Alignment == Alignment.UpperCenter;
            _ = plot.ShowLegend(Alignment.UpperLeft, Orientation.Horizontal);
            var oriented = legend.Orientation == Orientation.Horizontal && legend.Alignment == Alignment.UpperLeft;
            _ = plot.HideLegend();
            var off = !legend.IsVisible;
            var panel = plot.ShowLegend((Edge)side);
            var docked = panel.Edge == (Edge)side && Array.IndexOf(plot.Axes.GetPanels(), panel) >= 0;

            plot.Developer_ShowAxisDetails(flag);
            var debugged = plot.Axes.Bottom.ShowDebugInformation == flag && plot.Axes.Left.ShowDebugInformation == flag;
            return titled && kept && shown && hidden && restored && plot.Grid.IsVisible && on && aligned && oriented && off && docked && debugged;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the pictures for web pages and the legend hold what the plot holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WebAndLegendPictures_HoldThePlot()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, PlotCases.Maximum], Gen.Int[PlotCases.Height, PlotCases.Width], Drawn.Of), static input =>
        {
            var (name, width) = input;
            using var plot = new Plot();
            plot.Add.Marker(0, 0).LegendText = name;
            var png = plot.GetPngHtml(width, PlotCases.Height, name, "border:0");
            var svg = plot.GetSvgHtml(width, PlotCases.Height);
            var xml = plot.GetSvgXml(width, PlotCases.Height);
            using var legend = plot.GetLegendImage();
            var legendXml = plot.GetLegendSvgXml();
            using SKBitmap bitmap = new(width, PlotCases.Height);
            using SKCanvas canvas = new(bitmap);
            PixelRect whole = new(0, width, PlotCases.Height, 0);
            plot.Render(canvas, whole);
            var painted = bitmap.GetPixel(1, 1).Alpha != 0;
            using var surface = SKSurface.Create(new SKImageInfo(width, PlotCases.Height));
            plot.Render(surface);
            return png.Contains("data:image/png;base64,", StringComparison.Ordinal)
                && png.Contains(name, StringComparison.Ordinal)
                && svg.Contains("<svg", StringComparison.Ordinal) && xml.Contains("<svg", StringComparison.Ordinal)
                && legend.Width > 0 && legendXml.Contains("<svg", StringComparison.Ordinal)
                && painted;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each way of saving writes a file of the asked size in the asked format.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Saving_WritesTheAskedFormat()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Formats.Length - 1], Gen.Int[PlotCases.Height, PlotCases.Width], Gen.Bool, Drawn.Of), static input =>
        {
            var (which, width, direct) = input;
            var (format, first, second) = Formats[which];
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            using var plot = new Plot();
            _ = plot.Add.Marker(0, 0);
            try
            {
                var saved = direct ? Save(plot, format, path, width) : plot.Save(path, width, PlotCases.Height, format);
                var bytes = File.ReadAllBytes(path);
                var memory = format == ImageFormat.Svg ? [first, second] : plot.GetImageBytes(width, PlotCases.Height, format);
                return saved.Path == path && saved.FileSize == bytes.Length
                    && saved.ToString().Contains($"[{width}x{PlotCases.Height}]", StringComparison.Ordinal)
                    && bytes[0] == first && bytes[1] == second && memory[0] == first && memory[1] == second;
            }
            finally
            {
                File.Delete(path);
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a drag that barely moves shows no zoom rectangle, and keys end nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drags_IgnoreTinyMovesAndKeys()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var control = MockPlotControl.Create();
            control.Plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            KeyboardState keys = new();
            Pixel start = new(SharedTailContractCases.Middle, SharedTailContractCases.Middle);

            MouseDragZoomRectangle zoom = new(StandardMouseButtons.Right);
            _ = zoom.Execute(control, new RightMouseDown(start), keys);
            var tiny = zoom.Execute(control, new MouseMove(start), keys);

            MouseDragZoom drag = new(StandardMouseButtons.Right);
            _ = drag.Execute(control, new RightMouseDown(start), keys);
            var keyed = drag.Execute(control, new KeyDown(StandardKeys.Control), keys);

            control.Plot.PlotControl = null;
            Coordinates origin = default;
            var handle = control.Plot.Add.InteractiveMarker(origin);
            control.Plot.Axes.SetLimits(-size, size, -size, size);
            control.Plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            MouseInteractWithPlottables hover = new(StandardMouseButtons.Left);
            Coordinates at = new(handle.X, handle.Y);
            Pixel corner = new(0, 0);
            _ = hover.Execute(control, new MouseMove(control.Plot.GetPixel(at)), keys);
            _ = hover.Execute(control, new MouseMove(corner), keys);
            return !tiny.RefreshNeeded && keyed.IsPrimary;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an image a plot draws keeps the plot's limits when it is resized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawnImages_KeepTheirPlotsLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[2, Side], static side =>
        {
            using var plot = new Plot { ResourceLimits = new() { MaximumImagePixels = side * side } };
            using var image = plot.GetImage(side, side);
            using var smaller = image.Resized(side - 1, side);
            return Refuses(() => image.Resized(side + 1, side)) && Refuses(() => smaller.Resized(side + 1, side));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of arranging the gauges draws them, and the font shows the levels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrangements_AreDrawn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(GaugeCases.Levels, Gen.Int[0, 1 + 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (values, mode, clockwise, inside) = input;
            using var plot = new Plot();
            using var blank = new Plot();
            var gauge = plot.Add.RadialGaugePlot(Array.ConvertAll(values, static value => (double)value));
            gauge.GaugeMode = (RadialGaugeMode)mode;
            gauge.Clockwise = clockwise;
            gauge.OrderInsideOut = inside;
            gauge.Font.Color = Colors.Black;
            blank.Add.RadialGaugePlot([1]).IsVisible = false;
            return !plot.GetImage(GaugeCases.Size, GaugeCases.Size).GetImageBytes().AsSpan().SequenceEqual(blank.GetImage(GaugeCases.Size, GaugeCases.Size).GetImageBytes())
                && gauge.Font.Color == Colors.Black;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the edges of an area are the search radius away from the pointer.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="view">The view.</param>
    /// <param name="area">The area.</param>
    /// <returns>Whether every edge is.</returns>
    private static bool Reaches(Plot plot, View view, in CoordinateRect area)
    {
        var first = plot.GetPixel(new(area.Left, area.Bottom));
        var second = plot.GetPixel(new(area.Right, area.Top));
        var start = new Pixel(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y));
        var end = new Pixel(Math.Max(first.X, second.X), Math.Max(first.Y, second.Y));
        return IsClose(start, new(view.Pointer.X - view.Radius, view.Pointer.Y - view.Radius))
            && IsClose(end, new(view.Pointer.X + view.Radius, view.Pointer.Y + view.Radius));
    }

    /// <summary>Checks two pixels are in the same place, apart from rounding.</summary>
    /// <param name="actual">The first pixel.</param>
    /// <param name="expected">The second pixel.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(Pixel actual, Pixel expected) =>
        Math.Abs(actual.X - expected.X) < Tolerance && Math.Abs(actual.Y - expected.Y) < Tolerance;

    /// <summary>Gets whether a request is refused as out of range.</summary>
    /// <param name="request">The request.</param>
    /// <returns>Whether it was refused.</returns>
    private static bool Refuses(Func<object> request)
    {
        try
        {
            _ = request();
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>A plot and the pointer over it.</summary>
    /// <param name="Left">The value at the left.</param>
    /// <param name="Bottom">The value at the bottom.</param>
    /// <param name="Width">The distance to the value at the right, which is negative on a reversed axis.</param>
    /// <param name="Height">The distance to the value at the top, which is negative on a reversed axis.</param>
    /// <param name="Scale">The scale of the plot.</param>
    /// <param name="Pointer">The pixel under the pointer.</param>
    /// <param name="Radius">The search radius, in pixels.</param>
    private sealed record View(int Left, int Bottom, int Width, int Height, int Scale, Pixel Pointer, int Radius)
    {
        /// <summary>Draws a plot with this view.</summary>
        /// <returns>The plot.</returns>
        internal Plot Open()
        {
            var plot = new Plot { ScaleFactor = Scale };
            plot.Axes.SetLimits(Left, Left + Width, Bottom, Bottom + Height);
            plot.DrawLayout(Size, Size);
            return plot;
        }
    }
}
