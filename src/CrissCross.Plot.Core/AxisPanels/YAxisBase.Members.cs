// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.AxisPanels;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public abstract partial class YAxisBase
{
    /// <inheritdoc/>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets the edge the axis is on.</summary>
    public abstract Edge Edge { get; }

    /// <summary>Gets or sets the range of positions the axis shows.</summary>
    public virtual CoordinateRange Range { get; set; } = CoordinateRange.NotSet;

    /// <summary>Gets or sets the smallest size of the axis.</summary>
    public float MinimumSize { get; set; }

    /// <summary>Gets or sets the largest size of the axis.</summary>
    public float MaximumSize { get; set; } = float.MaxValue;

    /// <summary>Gets or sets the size of the axis while it has no data.</summary>
    public float SizeWhenNoData { get; set; } = AxisDefaults.SizeWhenNoData;

    /// <summary>Gets or sets the space the axis keeps when it has no title.</summary>
    public PixelPadding EmptyLabelPadding { get; set; } = AxisDefaults.EmptyLabelPadding;

    /// <summary>Gets or sets the space between the tick labels and the title.</summary>
    public PixelPadding PaddingBetweenTickAndAxisLabels { get; set; } = AxisDefaults.PaddingBetweenTickAndAxisLabels;

    /// <summary>Gets or sets the space outside the title.</summary>
    public PixelPadding PaddingOutsideAxisLabels { get; set; } = AxisDefaults.PaddingOutsideAxisLabels;

    /// <summary>Gets or sets a value indicating whether the title is kept inside the panel of the axis.</summary>
    public bool ClipLabel { get; set; }

    /// <summary>Gets or sets the lowest position shown.</summary>
    public double Min { get => Range.Value1; set => Range = new(value, Range.Value2); }

    /// <summary>Gets or sets the highest position shown.</summary>
    public double Max { get => Range.Value2; set => Range = new(Range.Value1, value); }

    /// <summary>Gets or sets the generator of the ticks.</summary>
    public virtual ITickGenerator TickGenerator { get; set; } = null!;

    /// <summary>Gets or sets the style of the title.</summary>
    public virtual LabelStyle LabelStyle { get; set; } = AxisDefaults.CreateLabelStyle(AxisDefaults.LeftLabelRotation);

    /// <summary>Gets the style of the title.</summary>
    public LabelStyle Label => LabelStyle;

    /// <summary>Gets or sets a value indicating whether the panel of the axis is outlined for debugging.</summary>
    public bool ShowDebugInformation { get; set; }

    /// <summary>Gets the style of the frame line.</summary>
    public LineStyle FrameLineStyle { get; } = AxisDefaults.CreateFrameLineStyle();

    /// <summary>Gets or sets the style of the major ticks.</summary>
    public TickMarkStyle MajorTickStyle { get; set; } = AxisDefaults.CreateMajorTickStyle();

    /// <summary>Gets or sets the style of the minor ticks.</summary>
    public TickMarkStyle MinorTickStyle { get; set; } = AxisDefaults.CreateMinorTickStyle();

    /// <summary>Gets or sets the style of the tick labels.</summary>
    public LabelStyle TickLabelStyle { get; set; } = AxisDefaults.CreateTickLabelStyle();

    /// <inheritdoc/>
    public double Height => Range.Span;

    /// <summary>Gets or sets the horizontal label offset.</summary>
    public float LabelOffsetX { get => LabelStyle.OffsetX; set => LabelStyle.OffsetX = value; }

    /// <summary>Gets or sets the vertical label offset.</summary>
    public float LabelOffsetY { get => LabelStyle.OffsetY; set => LabelStyle.OffsetY = value; }

    /// <summary>Gets or sets the label rotation.</summary>
    public float LabelRotation { get => LabelStyle.Rotation; set => LabelStyle.Rotation = value; }

    /// <summary>Gets or sets uniform label padding; reading gives the top padding.</summary>
    public float LabelPadding { get => LabelStyle.PixelPadding.Top; set => LabelStyle.Padding = value; }

    /// <summary>Gets or sets the label padding in pixels.</summary>
    public PixelPadding LabelPixelPadding { get => LabelStyle.PixelPadding; set => LabelStyle.PixelPadding = value; }

    /// <summary>Gets the pixel rectangle used for the last label render.</summary>
    public PixelRect LabelLastRenderPixelRect => LabelStyle.LastRenderPixelRect;

    /// <summary>Gets or sets the label text.</summary>
    public string LabelText { get => LabelStyle.Text; set => LabelStyle.Text = value; }

    /// <summary>Gets or sets the label alignment.</summary>
    public Alignment LabelAlignment { get => LabelStyle.Alignment; set => LabelStyle.Alignment = value; }

    /// <summary>Gets or sets the label font family name.</summary>
    public string LabelFontName { get => LabelStyle.FontName; set => LabelStyle.FontName = value; }

    /// <summary>Gets or sets the label font size.</summary>
    public float LabelFontSize { get => LabelStyle.FontSize; set => LabelStyle.FontSize = value; }

    /// <summary>Gets or sets the label line spacing.</summary>
    public float? LabelLineSpacing { get => LabelStyle.LineSpacing; set => LabelStyle.LineSpacing = value; }

    /// <summary>Gets or sets whether the label font is italic.</summary>
    public bool LabelItalic { get => LabelStyle.Italic; set => LabelStyle.Italic = value; }

    /// <summary>Gets or sets whether the label font is bold.</summary>
    public bool LabelBold { get => LabelStyle.Bold; set => LabelStyle.Bold = value; }

    /// <summary>Gets or sets whether the label is underlined.</summary>
    public bool LabelUnderline { get => LabelStyle.Underline; set => LabelStyle.Underline = value; }

    /// <summary>Gets or sets the label underline width.</summary>
    public double LabelUnderlineWidth { get => LabelStyle.UnderlineWidth; set => LabelStyle.UnderlineWidth = value; }

    /// <summary>Gets or sets the label underline offset.</summary>
    public double LabelUnderlineOffset { get => LabelStyle.UnderlineOffset; set => LabelStyle.UnderlineOffset = value; }

    /// <summary>Gets or sets the label font color.</summary>
    public Color LabelFontColor { get => LabelStyle.ForeColor; set => LabelStyle.ForeColor = value; }

    /// <summary>Gets or sets the label background color.</summary>
    public Color LabelBackgroundColor { get => LabelStyle.BackgroundColor; set => LabelStyle.BackgroundColor = value; }

    /// <summary>Gets or sets the label border radius.</summary>
    public float LabelBorderRadius { get => LabelStyle.BorderRadius; set => LabelStyle.BorderRadius = value; }

    /// <summary>Gets or sets the horizontal label border radius.</summary>
    public float LabelBorderRadiusX { get => LabelStyle.BorderRadiusX; set => LabelStyle.BorderRadiusX = value; }

    /// <summary>Gets or sets the vertical label border radius.</summary>
    public float LabelBorderRadiusY { get => LabelStyle.BorderRadiusY; set => LabelStyle.BorderRadiusY = value; }

    /// <summary>Gets or sets the label border width.</summary>
    public float LabelBorderWidth { get => LabelStyle.BorderWidth; set => LabelStyle.BorderWidth = value; }

    /// <summary>Gets or sets the label border color.</summary>
    public Color LabelBorderColor { get => LabelStyle.BorderColor; set => LabelStyle.BorderColor = value; }

    /// <summary>Gets or sets the label shadow color.</summary>
    public Color LabelShadowColor { get => LabelStyle.ShadowColor; set => LabelStyle.ShadowColor = value; }

    /// <summary>Gets or sets the label shadow offset.</summary>
    public PixelOffset LabelShadowOffset { get => LabelStyle.ShadowOffset; set => LabelStyle.ShadowOffset = value; }

    /// <summary>Draws the line along the side of an axis panel that faces the data.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="edge">The edge the axis is on.</param>
    /// <param name="lineStyle">The line style.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawFrame(RenderPack rp, PixelRect panelRect, Edge edge, LineStyle lineStyle) =>
        AxisDrawing.DrawFrame(rp, panelRect, edge, lineStyle);

    /// <summary>Draws the ticks of an axis and their labels.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="label">The tick label style.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="ticks">The ticks.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="majorStyle">The major tick style.</param>
    /// <param name="minorStyle">The minor tick style.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DrawTicks(
        RenderPack rp,
        LabelStyle label,
        PixelRect panelRect,
        IEnumerable<Tick> ticks,
        IAxis axis,
        TickMarkStyle majorStyle,
        TickMarkStyle minorStyle) => AxisDrawing.DrawTicks(rp, label, panelRect, ticks, axis, majorStyle, minorStyle);

    /// <inheritdoc/>
    public override string ToString()
    {
        var baseText = base.ToString();
        return $"{baseText} {Range}";
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Color(Color color) => StandardAxisRules.ApplyColor(this, color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetTicks(double[] xs, string[] labels) => TickGenerator = new NumericManual(StandardAxisRules.CreateTicks(xs, labels));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float GetPixel(double position, PixelRect dataArea) => StandardAxisRules.GetVerticalPixel(position, Min, Height, dataArea);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetCoordinate(float pixel, PixelRect dataArea) => StandardAxisRules.GetVerticalCoordinate(pixel, Min, Height, dataArea);

    /// <inheritdoc/>
    public double GetPixelDistance(double coordinateDistance, PixelRect dataArea) => coordinateDistance * dataArea.Height / Height;

    /// <inheritdoc/>
    public double GetCoordinateDistance(float pixelDistance, PixelRect dataArea) => pixelDistance / (dataArea.Height / Height);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PixelRect GetPanelRect(PixelRect dataRect, float size, float offset, Paint paint) =>
        LayoutEngines.LayoutPanels.GetRect(Edge, dataRect, size, offset);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RegenerateTicks(PixelLength size, Paint paint) => StandardAxisRules.RegenerateTicks(this, size, paint);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual float Measure(Paint paint) => StandardAxisRules.MeasureVertical(this, paint);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual void Render(RenderPack rp, float size, float offset) => StandardAxisRules.RenderVertical(this, rp, size, offset);
}
