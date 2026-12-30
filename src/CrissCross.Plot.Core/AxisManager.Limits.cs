// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Sets, scales, pans and zooms the limits of the axes. Each change waits for a drawing in progress, so the drawing cannot undo it.</summary>
public partial class AxisManager
{
    /// <summary>Sets horizontal limits for an axis. A left value above the right value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="horizontalAxis">The horizontal axis whose limits will be changed.</param>
    public void SetLimitsX(double left, double right, IXAxis horizontalAxis)
    {
        using (_plot.EnterSync())
        {
            if (!SetEnds(horizontalAxis, left, right))
            {
                return;
            }

            AutoScaler.InvertedX = left > right;
        }
    }

    /// <summary>Sets horizontal limits for the default bottom axis.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(double left, double right) => SetLimitsX(left, right, Bottom);

    /// <summary>Sets horizontal limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(CoordinateRect limits) => SetLimitsX(limits.Left, limits.Right, Bottom);

    /// <summary>Sets horizontal limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(AxisLimits limits) => SetLimitsX(limits.Left, limits.Right);

    /// <summary>Sets horizontal limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="horizontalAxis">The horizontal axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsX(AxisLimits limits, IXAxis horizontalAxis) => SetLimitsX(limits.Left, limits.Right, horizontalAxis);

    /// <summary>Sets vertical limits for an axis. A bottom value above the top value reverses the axis and sets the autoscaler to keep it reversed.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="verticalAxis">The vertical axis whose limits will be changed.</param>
    public void SetLimitsY(double bottom, double top, IYAxis verticalAxis)
    {
        using (_plot.EnterSync())
        {
            if (!SetEnds(verticalAxis, bottom, top))
            {
                return;
            }

            AutoScaler.InvertedY = bottom > top;
        }
    }

    /// <summary>Sets vertical limits for the default left axis.</summary>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(double bottom, double top) => SetLimitsY(bottom, top, Left);

    /// <summary>Sets vertical limits from a rectangular coordinate range.</summary>
    /// <param name="limits">The coordinate limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(CoordinateRect limits) => SetLimitsY(limits.Bottom, limits.Top, Left);

    /// <summary>Sets vertical limits from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(AxisLimits limits) => SetLimitsY(limits.Bottom, limits.Top);

    /// <summary>Sets vertical limits for the specified axis from an axis-limit value.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="verticalAxis">The vertical axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimitsY(AxisLimits limits, IYAxis verticalAxis) => SetLimitsY(limits.Bottom, limits.Top, verticalAxis);

    /// <summary>Sets all default axis limits.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(double left, double right, double bottom, double top) => SetLimits(left, right, bottom, top, Bottom, Left);

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="left">The minimum horizontal limit.</param>
    /// <param name="right">The maximum horizontal limit.</param>
    /// <param name="bottom">The minimum vertical limit.</param>
    /// <param name="top">The maximum vertical limit.</param>
    /// <param name="horizontalAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="verticalAxis">The vertical axis whose limits will be changed.</param>
    public void SetLimits(double left, double right, double bottom, double top, IXAxis horizontalAxis, IYAxis verticalAxis)
    {
        using (_plot.EnterSync())
        {
            SetLimitsX(left, right, horizontalAxis);
            SetLimitsY(bottom, top, verticalAxis);
        }
    }

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetLimits() =>
        SetLimits(null, null, null, null);

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetLimits(double? left) =>
        SetLimits(left, null, null, null);

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="right">The maximum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetLimits(double? left, double? right) =>
        SetLimits(left, right, null, null);

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="right">The maximum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="bottom">The minimum vertical limit, or <see langword="null"/> to keep the current value.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetLimits(double? left, double? right, double? bottom) =>
        SetLimits(left, right, bottom, null);

    /// <summary>Sets limits on the bottom and left axes. Each limit that you leave out keeps its current value.</summary>
    /// <param name="left">The minimum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="right">The maximum horizontal limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="bottom">The minimum vertical limit, or <see langword="null"/> to keep the current value.</param>
    /// <param name="top">The maximum vertical limit, or <see langword="null"/> to keep the current value.</param>
    public void SetLimits(double? left, double? right, double? bottom, double? top)
    {
        using (_plot.EnterSync())
        {
            SetLimitsX(left ?? Bottom.Min, right ?? Bottom.Max);
            SetLimitsY(bottom ?? Left.Min, top ?? Left.Max);
        }
    }

    /// <summary>Sets all default axis limits from a rectangular coordinate range.</summary>
    /// <param name="rect">The rectangular coordinate range.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(CoordinateRect rect) => SetLimits(rect.Left, rect.Right, rect.Bottom, rect.Top);

    /// <summary>Sets the default axis limits.</summary>
    /// <param name="limits">The limits to apply.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(AxisLimits limits) => SetLimits(limits, Bottom, Left);

    /// <summary>Sets limits for the specified horizontal and vertical axes.</summary>
    /// <param name="limits">The axis limits to apply.</param>
    /// <param name="horizontalAxis">The horizontal axis whose limits will be changed.</param>
    /// <param name="verticalAxis">The vertical axis whose limits will be changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetLimits(AxisLimits limits, IXAxis horizontalAxis, IYAxis verticalAxis) =>
        SetLimits(limits.Left, limits.Right, limits.Bottom, limits.Top, horizontalAxis, verticalAxis);

    /// <summary>Sets default axis limits from horizontal and vertical coordinate ranges.</summary>
    /// <param name="rangeX">The horizontal coordinate range.</param>
    /// <param name="rangeY">The vertical coordinate range.</param>
    public void SetLimits(CoordinateRange rangeX, CoordinateRange rangeY)
    {
        using (_plot.EnterSync())
        {
            AxisLimits limits = new(rangeX.Min, rangeX.Max, rangeY.Min, rangeY.Max);
            SetLimits(limits);
        }
    }

    /// <summary>Sets the bottom axis so that values go down from left to right. It autoscales first if the limits have not been set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InvertX() => AxisDirection.Set(this, _plot, false, true);

    /// <summary>Sets the bottom axis so that values go up from left to right. It autoscales first if the limits have not been set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RectifyX() => AxisDirection.Set(this, _plot, false, false);

    /// <summary>Sets the left axis so that values go down from bottom to top. It autoscales first if the limits have not been set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InvertY() => AxisDirection.Set(this, _plot, true, true);

    /// <summary>Sets the left axis so that values go up from bottom to top. It autoscales first if the limits have not been set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RectifyY() => AxisDirection.Set(this, _plot, true, false);

    /// <summary>Gets the current limits of the bottom and left axes.</summary>
    /// <returns>The current limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => GetLimits(Bottom, Left);

    /// <summary>Returns the 2D axis limits for the given horizontal and vertical axes.</summary>
    /// <param name="horizontalAxis">The horizontal axis.</param>
    /// <param name="verticalAxis">The vertical axis.</param>
    /// <returns>The axis limits for the given axes.</returns>
    public AxisLimits GetLimits(IXAxis horizontalAxis, IYAxis verticalAxis) => new(horizontalAxis.Min, horizontalAxis.Max, verticalAxis.Min, verticalAxis.Max);

    /// <summary>Gets the current limits of a pair of horizontal and vertical axes.</summary>
    /// <param name="axes">The object that holds the two axes.</param>
    /// <returns>The current limits of the two axes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits(IAxes axes) => GetLimits(axes.XAxis, axes.YAxis);

    /// <summary>Gets the limits of the data of all plottables that use both the bottom and left axes. No margins are added.</summary>
    /// <returns>The combined data limits.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetDataLimits() => GetDataLimits(_plot.Axes.Bottom, _plot.Axes.Left);

    /// <summary>Returns data limits for plottables using the given horizontal and vertical axes.</summary>
    /// <param name="horizontalAxis">The horizontal axis.</param>
    /// <param name="verticalAxis">The vertical axis.</param>
    /// <returns>The combined data limits for matching plottables.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetDataLimits(IXAxis horizontalAxis, IYAxis verticalAxis) => GetDataLimits(horizontalAxis, verticalAxis, false);

    /// <summary>Automatically scales all axes to fit the data in all plottables.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AutoScale() =>
        AutoScale(default(bool?), null);

    /// <summary>Automatically scales all axes to fit the data in all plottables.</summary>
    /// <param name="invertX">Whether horizontal autoscaling should be inverted, or null to retain the current setting.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AutoScale(bool? invertX) =>
        AutoScale(invertX, null);

    /// <summary>Automatically scales all axes to fit the data in all plottables.</summary>
    /// <param name="invertX">Whether horizontal autoscaling should be inverted, or null to retain the current setting.</param>
    /// <param name="invertY">Whether vertical autoscaling should be inverted, or null to retain the current setting.</param>
    public void AutoScale(bool? invertX, bool? invertY)
    {
        using (_plot.EnterSync())
        {
            ReplaceNullAxesWithDefaults();
            AutoScaler.InvertedX = invertX ?? AutoScaler.InvertedX;
            AutoScaler.InvertedY = invertY ?? AutoScaler.InvertedY;
            AutoScaler.AutoScaleAll(_plot.PlottableList);
        }
    }

    /// <summary>Autoscales the specified axes to accommodate their plottable data.</summary>
    /// <param name="horizontalAxis">The horizontal axis to scale.</param>
    /// <param name="verticalAxis">The vertical axis to scale.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AutoScale(IXAxis horizontalAxis, IYAxis verticalAxis) =>
        AutoScale(horizontalAxis, verticalAxis, true, true);

    /// <summary>Autoscales the specified axes to accommodate their plottable data.</summary>
    /// <param name="horizontalAxis">The horizontal axis to scale.</param>
    /// <param name="verticalAxis">The vertical axis to scale.</param>
    /// <param name="horizontal">Whether to scale the horizontal axis.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AutoScale(IXAxis horizontalAxis, IYAxis verticalAxis, bool horizontal) =>
        AutoScale(horizontalAxis, verticalAxis, horizontal, true);

    /// <summary>Autoscales the specified axes to accommodate their plottable data.</summary>
    /// <param name="horizontalAxis">The horizontal axis to scale.</param>
    /// <param name="verticalAxis">The vertical axis to scale.</param>
    /// <param name="horizontal">Whether to scale the horizontal axis.</param>
    /// <param name="vertical">Whether to scale the vertical axis.</param>
    public void AutoScale(IXAxis horizontalAxis, IYAxis verticalAxis, bool horizontal, bool vertical)
    {
        using (_plot.EnterSync())
        {
            var limits = Measure(horizontalAxis, verticalAxis);

            if (horizontal)
            {
                SetLimitsX(limits.Left, limits.Right, horizontalAxis);
            }

            if (!vertical)
            {
                return;
            }

            SetLimitsY(limits.Bottom, limits.Top, verticalAxis);
        }
    }

    /// <summary>Sets the bottom and left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScale(IEnumerable<IPlottable> plottables)
    {
        using (_plot.EnterSync())
        {
            if (!PlottableFit.TryGetLimits(this, _plot.PlottableList, plottables, out var limits))
            {
                return;
            }

            SetLimits(limits);
        }
    }

    /// <summary>Widens the bottom and left axis limits where needed to fit the data. The limits never shrink.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpand() => AutoScaleExpand(Bottom, Left);

    /// <summary>Widens a pair of axes where needed to fit the data of the plottables that use both. The limits never shrink.</summary>
    /// <param name="horizontalAxis">The horizontal axis whose data is measured.</param>
    /// <param name="verticalAxis">The vertical axis whose data is measured.</param>
    public void AutoScaleExpand(IXAxis horizontalAxis, IYAxis verticalAxis)
    {
        using (_plot.EnterSync())
        {
            var suggestedLimits = Measure(horizontalAxis, verticalAxis);
            horizontalAxis.Range = ExpandRange(horizontalAxis.Range, suggestedLimits.XRange);
            verticalAxis.Range = ExpandRange(verticalAxis.Range, suggestedLimits.YRange);
        }
    }

    /// <summary>Widens a horizontal axis where needed to fit the data of the plottables that use it together with the left axis.</summary>
    /// <param name="horizontalAxis">The horizontal axis whose data is measured.</param>
    public void AutoScaleExpandX(IXAxis horizontalAxis)
    {
        using (_plot.EnterSync())
        {
            var suggestedLimits = Measure(horizontalAxis, Left);
            horizontalAxis.Range = ExpandRange(horizontalAxis.Range, suggestedLimits.XRange);
        }
    }

    /// <summary>Widens the bottom axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandX() => AutoScaleExpandX(Bottom);

    /// <summary>Widens a vertical axis where needed to fit the data of the plottables that use it together with the bottom axis.</summary>
    /// <param name="verticalAxis">The vertical axis whose data is measured.</param>
    public void AutoScaleExpandY(IYAxis verticalAxis)
    {
        using (_plot.EnterSync())
        {
            var suggestedLimits = Measure(Bottom, verticalAxis);
            verticalAxis.Range = ExpandRange(verticalAxis.Range, suggestedLimits.YRange);
        }
    }

    /// <summary>Widens the left axis limits where needed to fit the data.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleExpandY() => AutoScaleExpandY(Left);

    /// <summary>Autoscales the bottom axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleX() => AutoScaleX(Bottom);

    /// <summary>Autoscales a horizontal axis to fit the data of the plottables that use it together with the left axis.</summary>
    /// <param name="horizontalAxis">The horizontal axis to scale.</param>
    public void AutoScaleX(IXAxis horizontalAxis)
    {
        using (_plot.EnterSync())
        {
            var limits = Measure(horizontalAxis, Left);
            SetLimitsX(limits.Left, limits.Right, horizontalAxis);
        }
    }

    /// <summary>Sets the bottom axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleX(IEnumerable<IPlottable> plottables)
    {
        using (_plot.EnterSync())
        {
            if (!PlottableFit.TryGetLimits(this, _plot.PlottableList, plottables, out var limits))
            {
                return;
            }

            SetLimitsX(limits);
        }
    }

    /// <summary>Autoscales the left axis to fit the data of the plottables that use the bottom and left axes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScaleY() => AutoScaleY(Left);

    /// <summary>Autoscales a vertical axis to fit the data of the plottables that use it together with the bottom axis.</summary>
    /// <param name="verticalAxis">The vertical axis to scale.</param>
    public void AutoScaleY(IYAxis verticalAxis)
    {
        using (_plot.EnterSync())
        {
            var limits = Measure(Bottom, verticalAxis);
            SetLimitsY(limits.Bottom, limits.Top, verticalAxis);
        }
    }

    /// <summary>Sets the left axis limits to fit tightly around the data of some plottables. No margins are added.</summary>
    /// <param name="plottables">The plottables to fit. Those not on this plot are ignored. If the sequence is empty, nothing changes.</param>
    public void AutoScaleY(IEnumerable<IPlottable> plottables)
    {
        using (_plot.EnterSync())
        {
            if (!PlottableFit.TryGetLimits(this, _plot.PlottableList, plottables, out var limits))
            {
                return;
            }

            SetLimitsY(limits);
        }
    }

    /// <summary>Pans (moves) all axis limits to follow a mouse drag between two pixel positions. Does nothing before the first render.</summary>
    /// <param name="mouseDown">The starting pixel position.</param>
    /// <param name="mouseUp">The ending pixel position.</param>
    public void Pan(Pixel mouseDown, Pixel mouseUp)
    {
        using (_plot.EnterSync())
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            // note that the plot axis limits move in the direction OPPOSITE to the mouse.
            // this line also flips the vertical orientation.
            PixelOffset offset = new(-(mouseUp.X - mouseDown.X), mouseUp.Y - mouseDown.Y);

            Pan(offset);
        }
    }

    /// <summary>Pans (moves) all axis limits by a distance in pixels. Does nothing before the first render.</summary>
    /// <param name="offset">The horizontal and vertical distances in pixels.</param>
    public void Pan(PixelOffset offset)
    {
        using (_plot.EnterSync())
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            XAxes.ForEach(ax => ax.Range = ax.Range.Panned(ax.GetCoordinateDistance(offset.X, _plot.RenderManager.LastRender.DataRect)));
            YAxes.ForEach(ax => ax.Range = ax.Range.Panned(ax.GetCoordinateDistance(offset.Y, _plot.RenderManager.LastRender.DataRect)));
        }
    }

    /// <summary>Pans (moves) all axis limits by a distance in axis units.</summary>
    /// <param name="distance">The amounts added to the limits of the horizontal and vertical axes.</param>
    public void Pan(CoordinateOffset distance)
    {
        using (_plot.EnterSync())
        {
            XAxes.ForEach(x => x.Range = x.Range.Panned(distance.X));
            YAxes.ForEach(x => x.Range = x.Range.Panned(distance.Y));
        }
    }

    /// <summary>Zooms all axes as if the user dragged with the right mouse button. Dragging right or up zooms in. Does nothing before the first render.</summary>
    /// <param name="px1">The starting pixel position.</param>
    /// <param name="px2">The ending pixel position.</param>
    public void Zoom(Pixel px1, Pixel px2)
    {
        using (_plot.EnterSync())
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            var pixelDeltaX = px2.X - px1.X;
            var pixelDeltaY = -(px2.Y - px1.Y);

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range = horizontalAxis.Range.ZoomedByMouse(pixelDeltaX, _plot.LastRender.DataRect.Width));
            YAxes.ForEach(verticalAxis => verticalAxis.Range = verticalAxis.Range.ZoomedByMouse(pixelDeltaY, _plot.LastRender.DataRect.Height));
        }
    }

    /// <summary>Zooms all axes around a pixel position. Does nothing before the first render.</summary>
    /// <param name="px">The pixel position used as the zoom center.</param>
    /// <param name="fracX">The horizontal zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    /// <param name="fracY">The vertical zoom fraction. Values above 1 zoom in and values between 0 and 1 zoom out.</param>
    public void Zoom(Pixel px, double fracX, double fracY)
    {
        using (_plot.EnterSync())
        {
            // at least one render is required before pixel panning is possible
            if (_plot.RenderManager.LastRender.Count == 0)
            {
                return;
            }

            XAxes.ForEach(horizontalAxis => horizontalAxis.Range = horizontalAxis.Range.ZoomedByFraction(fracX, horizontalAxis.GetCoordinate(px.X, _plot.LastRender.DataRect)));
            YAxes.ForEach(verticalAxis => verticalAxis.Range = verticalAxis.Range.ZoomedByFraction(fracY, verticalAxis.GetCoordinate(px.Y, _plot.LastRender.DataRect)));
        }
    }

    /// <summary>Zooms all axes around their centers. Fractions greater than one zoom in, and fractions less than one zoom out.</summary>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Zoom() =>
        Zoom(DefaultZoom, DefaultZoom);

    /// <summary>Zooms all axes around their centers. Fractions greater than one zoom in, and fractions less than one zoom out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Zoom(double fracX) =>
        Zoom(fracX, DefaultZoom);

    /// <summary>Zooms all axes around their centers. Fractions greater than one zoom in, and fractions less than one zoom out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    public void Zoom(double fracX, double fracY)
    {
        using (_plot.EnterSync())
        {
            ZoomFractions.ThrowIfNotPositive(fracX, fracY);
            XAxes.ForEach(horizontalAxis => horizontalAxis.Range = horizontalAxis.Range.ZoomedByFraction(fracX));
            YAxes.ForEach(verticalAxis => verticalAxis.Range = verticalAxis.Range.ZoomedByFraction(fracY));
        }
    }

    /// <summary>Zooms all axes in around their centers. It works like <see cref="Zoom(double, double)"/>, so a fraction less than one zooms out.</summary>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomIn() =>
        ZoomIn(DefaultZoom, DefaultZoom);

    /// <summary>Zooms all axes in around their centers. It works like <see cref="Zoom(double, double)"/>, so a fraction less than one zooms out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomIn(double fracX) =>
        ZoomIn(fracX, DefaultZoom);

    /// <summary>Zooms all axes in around their centers. It works like <see cref="Zoom(double, double)"/>, so a fraction less than one zooms out.</summary>
    /// <param name="fracX">The horizontal zoom fraction. The default is 1, which makes no change.</param>
    /// <param name="fracY">The vertical zoom fraction. The default is 1, which makes no change.</param>
    /// <exception cref="ArgumentException">A fraction is zero or less.</exception>
    public void ZoomIn(double fracX, double fracY)
    {
        using (_plot.EnterSync())
        {
            ZoomFractions.ThrowIfNotPositive(fracX, fracY);
            Zoom(fracX, fracY);
        }
    }

    /// <summary>Zooms all axes out around their centers by multiplying each axis span. A span is the distance between the two limits.</summary>
    /// <exception cref="ArgumentException">A multiplier is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomOut() =>
        ZoomOut(DefaultZoom, DefaultZoom);

    /// <summary>Zooms all axes out around their centers by multiplying each axis span. A span is the distance between the two limits.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">A multiplier is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomOut(double x) =>
        ZoomOut(x, DefaultZoom);

    /// <summary>Zooms all axes out around their centers by multiplying each axis span. A span is the distance between the two limits.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">A multiplier is zero or less.</exception>
    public void ZoomOut(double x, double y)
    {
        using (_plot.EnterSync())
        {
            ZoomFractions.ThrowIfNotPositive(x, y);
            XAxes.ForEach(horizontalAxis => horizontalAxis.Range = horizontalAxis.Range.ZoomedOut(x));
            YAxes.ForEach(verticalAxis => verticalAxis.Range = verticalAxis.Range.ZoomedOut(y));
        }
    }

    /// <summary>Zooms the horizontal axes out around their centers by multiplying each span. Vertical axes keep their span.</summary>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomOutX() =>
        ZoomOutX(DefaultZoom);

    /// <summary>Zooms the horizontal axes out around their centers by multiplying each span. Vertical axes keep their span.</summary>
    /// <param name="x">The horizontal span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    public void ZoomOutX(double x)
    {
        using (_plot.EnterSync())
        {
            ZoomFractions.ThrowIfNotPositive(x, DefaultZoom);
            ZoomOut(x);
        }
    }

    /// <summary>Zooms the vertical axes out around their centers by multiplying each span. Horizontal axes keep their span.</summary>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ZoomOutY() =>
        ZoomOutY(DefaultZoom);

    /// <summary>Zooms the vertical axes out around their centers by multiplying each span. Horizontal axes keep their span.</summary>
    /// <param name="y">The vertical span multiplier. Values above 1 zoom out. The default is 1.</param>
    /// <exception cref="ArgumentException">The multiplier is zero or less.</exception>
    public void ZoomOutY(double y)
    {
        using (_plot.EnterSync())
        {
            ZoomFractions.ThrowIfNotPositive(DefaultZoom, y);
            ZoomOut(DefaultZoom, y);
        }
    }

    /// <summary>Sets the two ends of an axis.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="first">The value at the left or bottom end.</param>
    /// <param name="second">The value at the right or top end.</param>
    /// <returns>Whether the axis now has a range, which it lacks while an end is not a number.</returns>
    internal static bool SetEnds(IAxis axis, double first, double second)
    {
        axis.Min = first;
        axis.Max = second;
        return axis.Range.HasBeenSet;
    }

    /// <summary>Returns data limits for plottables using the given horizontal and vertical axes.</summary>
    /// <param name="horizontal">The horizontal axis.</param>
    /// <param name="vertical">The vertical axis.</param>
    /// <param name="visibleOnly">Whether hidden plottables are left out, as they are when the view is scaled to fit.</param>
    /// <returns>The combined data limits for matching plottables.</returns>
    internal AxisLimits GetDataLimits(IXAxis horizontal, IYAxis vertical, bool visibleOnly)
    {
        using (_plot.EnterSync())
        {
            // A new plottable names no axes until it is given the defaults, which otherwise happens at the first drawing.
            ReplaceNullAxesWithDefaults();

            ExpandingAxisLimits expandingLimits = new();

            foreach (var plottable in _plot.PlottableList)
            {
                if (plottable.Axes.XAxis != horizontal || plottable.Axes.YAxis != vertical || (visibleOnly && !plottable.IsVisible))
                {
                    continue;
                }

                expandingLimits = expandingLimits.Including(plottable.GetAxisLimits());
            }

            return expandingLimits.AxisLimits;
        }
    }

    /// <summary>Widens a range where needed to hold another, keeping its direction.</summary>
    /// <param name="range">The range, which takes the other as it is when it has not been set.</param>
    /// <param name="wanted">The range to hold.</param>
    /// <returns>The widened range.</returns>
    private static CoordinateRange ExpandRange(in CoordinateRange range, in CoordinateRange wanted)
    {
        if (!range.HasBeenSet)
        {
            return new(wanted.Value1, wanted.Value2);
        }

        var lowest = Math.Min(range.Min, wanted.Min);
        var highest = Math.Max(range.Max, wanted.Max);
        return range.IsInverted ? new(highest, lowest) : new(lowest, highest);
    }

    /// <summary>Gives every plottable its axes, then measures the data on a pair of them with the margins of the autoscaler.</summary>
    /// <param name="horizontalAxis">The horizontal axis.</param>
    /// <param name="verticalAxis">The vertical axis.</param>
    /// <returns>The limits that fit the data.</returns>
    private AxisLimits Measure(IXAxis horizontalAxis, IYAxis verticalAxis)
    {
        ReplaceNullAxesWithDefaults();
        return AutoScaler.GetAxisLimits(_plot, horizontalAxis, verticalAxis);
    }
}
