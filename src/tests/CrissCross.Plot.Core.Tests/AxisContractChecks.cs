// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;
using CrissCross.Plot.TickGenerators;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The rules every axis keeps about where things are, how much room it takes and what it draws.</summary>
internal static class AxisContractChecks
{
    /// <summary>The side of the picture drawn on.</summary>
    private const int Side = 300;

    /// <summary>The data area inset from each side of the picture.</summary>
    private const int Inset = 80;

    /// <summary>The largest start or length of a range.</summary>
    private const int Reach = 1000;

    /// <summary>The largest panel size and offset.</summary>
    private const int Panel = 60;

    /// <summary>The parts a range is split into.</summary>
    private const int Parts = 100;

    /// <summary>The rounding allowed, as a share of the length of the range.</summary>
    private const double Share = 1e-4;

    /// <summary>Gets a range, a place along it, and the size and offset of a panel.</summary>
    internal static Gen<Placement> Placements => Gen.Select(
        Gen.Int[-Reach, Reach],
        Gen.Int[1, Reach],
        Gen.Int[-Parts, Parts + Parts],
        Gen.Int[1, Panel],
        Gen.Int[0, Panel],
        static (low, length, part, size, offset) => new Placement(low, low + length, low + (length * (part / (double)Parts)), size, offset));

    /// <summary>Checks positions and pixels of an axis convert to each other, and the two distances are inverses.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="range">Sets the range the axis shows.</param>
    /// <param name="placement">The range and place.</param>
    /// <returns>Whether the rules hold.</returns>
    internal static bool Converts(IStandardAxis axis, Action<CoordinateRange> range, in Placement placement)
    {
        CoordinateRange shown = new(placement.Low, placement.High);
        range(shown);
        PixelRect data = new(Inset, Side - Inset, Side - Inset, Inset);
        var horizontal = axis is IXAxis;
        var length = axis is IXAxis across ? across.Width : ((IYAxis)axis).Height;
        var allowed = length * Share;
        var pixel = axis.GetPixel(placement.Value, data);
        var first = axis.GetPixel(placement.Low, data);
        var distance = placement.Value - placement.Low;

        // A vertical axis rises while pixels count down, so its pixel distances run the other way from its pixels.
        return axis.Min.CompareTo(placement.Low) == 0
            && axis.Max.CompareTo(placement.High) == 0
            && axis.Range == shown
            && length.CompareTo(placement.High - placement.Low) == 0
            && Math.Abs(first - (horizontal ? data.Left : data.Bottom)) < 1
            && Math.Abs(axis.GetCoordinate(pixel, data) - placement.Value) <= allowed
            && Math.Abs(axis.GetCoordinateDistance((float)axis.GetPixelDistance(distance, data), data) - distance) <= allowed
            && Math.Abs(Math.Abs(pixel - first) - Math.Abs(axis.GetPixelDistance(distance, data))) < 1;
    }

    /// <summary>Checks the panel of an axis sits outside the data area on the side of its edge.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="placement">The size and offset of the panel.</param>
    /// <returns>Whether the rules hold.</returns>
    internal static bool SitsOutside(IStandardAxis axis, in Placement placement)
    {
        PixelRect data = new(Inset, Side - Inset, Side - Inset, Inset);
        using var paint = Paint.NewDisposablePaint();
        var panel = axis.GetPanelRect(data, placement.Size, placement.Offset, paint);
        var across = panel.Height.CompareTo(data.Height) == 0 && panel.Width.CompareTo(placement.Size) == 0;
        var along = panel.Width.CompareTo(data.Width) == 0 && panel.Height.CompareTo(placement.Size) == 0;
        return axis.Edge switch
        {
            Edge.Left => across && panel.Right.CompareTo(data.Left - placement.Offset) == 0,
            Edge.Right => across && panel.Left.CompareTo(data.Right + placement.Offset) == 0,
            Edge.Bottom => along && panel.Top.CompareTo(data.Bottom + placement.Offset) == 0,
            _ => along && panel.Bottom.CompareTo(data.Top - placement.Offset) == 0,
        };
    }

    /// <summary>Checks an axis takes no room and draws nothing while hidden, and takes room and draws while shown.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="range">Sets the range the axis shows.</param>
    /// <param name="placement">The range and the size and offset of the panel.</param>
    /// <returns>Whether the rules hold.</returns>
    internal static bool DrawsOnlyWhenShown(IStandardAxis axis, Action<CoordinateRange> range, in Placement placement)
    {
        range(new(placement.Low, placement.High));
        using var plot = new Plot();
        using SKBitmap bitmap = new(Side, Side);
        using SKCanvas canvas = new(bitmap);
        using var paint = Paint.NewDisposablePaint();
        using RenderPack pack = new(plot, new(0, Side, Side, 0), canvas);
        new CalculateLayout().Render(pack);
        axis.FrameLineStyle.Color = Colors.Black;
        axis.FrameLineStyle.Width = 1;
        axis.TickGenerator.Regenerate(new(placement.Low, placement.High), axis.Edge, Side, paint, axis.TickLabelStyle);

        axis.IsVisible = false;
        canvas.Clear(SKColors.White);
        var hidden = axis.Measure(paint);
        axis.Render(pack, placement.Size, placement.Offset);
        var blank = IsBlank(bitmap);

        axis.IsVisible = true;
        var shown = axis.Measure(paint);
        axis.Render(pack, Math.Max(shown, 1), 0);
        return hidden.CompareTo(0) == 0 && blank && shown > 0 && float.IsFinite(shown) && !IsBlank(bitmap) && axis.ToString()!.Contains(axis.Range.ToString()!, StringComparison.Ordinal);
    }

    /// <summary>Checks ticks placed by hand are the ticks of the axis, and its styles can be replaced.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="range">Sets the range the axis shows.</param>
    /// <param name="placement">The range and the place of a tick.</param>
    /// <returns>Whether the rules hold.</returns>
    internal static bool KeepsHandPlacedTicks(IStandardAxis axis, Action<CoordinateRange> range, in Placement placement)
    {
        range(new(placement.Low, placement.High));
        using var paint = Paint.NewDisposablePaint();
        var value = placement.Value;
        axis.SetTicks([value], ["here"]);
        axis.RegenerateTicks(new(Side), paint);
        var ticks = axis.TickGenerator.Ticks;
        TickMarkStyle major = new();
        TickMarkStyle minor = new();
        LabelStyle labels = new();
        axis.MajorTickStyle = major;
        axis.MinorTickStyle = minor;
        axis.TickLabelStyle = labels;
        return axis.TickGenerator is NumericManual
            && Array.TrueForAll(ticks, tick => tick.Position.CompareTo(value) == 0 && tick.Label == "here")
            && (ticks.Length == 1 || placement.Value < placement.Low || placement.Value > placement.High)
            && ReferenceEquals(axis.MajorTickStyle, major)
            && ReferenceEquals(axis.MinorTickStyle, minor)
            && ReferenceEquals(axis.TickLabelStyle, labels);
    }

    /// <summary>Checks the padding of the title reaches its style, and the box of the drawn title is read from it.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="padding">Sets the padding of the title.</param>
    /// <param name="read">Reads the padding and the drawn box of the title.</param>
    /// <param name="value">The padding.</param>
    /// <returns>Whether the rules hold.</returns>
    internal static bool PadsItsTitle(IStandardAxis axis, Action<float> padding, Func<Titled> read, int value)
    {
        padding(value);
        axis.Label.Text = "title";
        using var surface = Drawing.CreateSurface(Side, Side);
        using var paint = Paint.NewDisposablePaint();
        axis.Label.Render(surface.Canvas, new(Inset, Inset), paint);
        var titled = read();
        PixelPadding expected = new(value);
        return titled.Padding.CompareTo(value) == 0
            && axis.Label.PixelPadding == expected
            && titled.Drawn == axis.Label.LastRenderPixelRect
            && titled.Drawn.HasArea;
    }

    /// <summary>Gets whether nothing was drawn on a white bitmap.</summary>
    /// <param name="bitmap">The bitmap.</param>
    /// <returns><see langword="true"/> when blank.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool IsBlank(SKBitmap bitmap) => Array.TrueForAll(bitmap.Pixels, static pixel => pixel == SKColors.White);

    /// <summary>A range shown by an axis, a place along it, and a panel.</summary>
    /// <param name="Low">The lowest position.</param>
    /// <param name="High">The highest position.</param>
    /// <param name="Value">A position near or in the range.</param>
    /// <param name="Size">The size of the panel.</param>
    /// <param name="Offset">The distance of the panel from the data area.</param>
    internal readonly record struct Placement(double Low, double High, double Value, int Size, int Offset);

    /// <summary>What an axis says about its title.</summary>
    /// <param name="Padding">The padding.</param>
    /// <param name="Drawn">The box it was last drawn in.</param>
    internal readonly record struct Titled(float Padding, PixelRect Drawn);
}
