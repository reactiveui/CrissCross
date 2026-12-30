// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>A base for an axis span of your own: supply the limits, the drawing and the dragging.</summary>
[System.Diagnostics.DebuggerDisplay("AxisSpan: {IsVisible}")]
public abstract class AxisSpan : IAxisSpan
{
    /// <inheritdoc/>
    public bool IsVisible { get; set; } = true;

    /// <inheritdoc/>
    public IAxes Axes { get; set; } = new Axes();

    /// <inheritdoc/>
    public string LegendText { get; set; } = string.Empty;

    /// <inheritdoc/>
    public LineStyle LineStyle { get; set; } = new();

    /// <summary>Gets or sets the width of the outline.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the pattern of the outline.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the color of the outline.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <inheritdoc/>
    public FillStyle FillStyle { get; set; } = new();

    /// <summary>Gets or sets the fill color.</summary>
    public Color FillColor { get => FillStyle.Color; set => FillStyle.Color = value; }

    /// <summary>Gets or sets the fill hatch color.</summary>
    public Color FillHatchColor { get => FillStyle.HatchColor; set => FillStyle.HatchColor = value; }

    /// <summary>Gets or sets the fill hatch.</summary>
    public IHatch? FillHatch { get => FillStyle.Hatch; set => FillStyle.Hatch = value; }

    /// <inheritdoc/>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, FillStyle);

    /// <inheritdoc/>
    public bool EnableAutoscale { get; set; } = true;

    /// <inheritdoc/>
    public bool IsDraggable { get; set; }

    /// <inheritdoc/>
    public bool IsResizable { get; set; }

    /// <inheritdoc/>
    public abstract AxisLimits GetAxisLimits();

    /// <inheritdoc/>
    public abstract void Render(RenderPack rp);

    /// <inheritdoc/>
    public abstract AxisSpanUnderMouse? UnderMouse(CoordinateRect rect);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool IsUnderMouse(CoordinateRect rect) => UnderMouse(rect) is not null;

    /// <inheritdoc/>
    public abstract void DragTo(AxisSpanUnderMouse start, Coordinates mouseNow);

    /// <summary>Fills and outlines the rectangle of the span.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="rect">The rectangle.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void Render(RenderPack rp, PixelRect rect) => AxisSpans.Draw(rp, rect, FillStyle, LineStyle);
}
