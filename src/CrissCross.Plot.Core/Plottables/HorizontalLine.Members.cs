// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class HorizontalLine
{
    /// <summary>Gets or sets whether the axis line is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes associated with this line.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the line style.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the text displayed by the line.</summary>
    public string Text { get => LabelText; set => LabelText = value; }

    /// <summary>Gets or sets the text displayed in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets the manual label alignment.</summary>
    public Alignment? ManualLabelAlignment { get; set; }

    /// <summary>Gets or sets whether the label is positioned opposite the axis.</summary>
    public bool LabelOppositeAxis { get; set; }

    /// <summary>Gets or sets whether the line can be dragged.</summary>
    public bool IsDraggable { get; set; }

    /// <summary>Gets or sets whether the line is excluded from the legend.</summary>
    public bool ExcludeFromLegend { get; set; }

    /// <summary>Gets or sets whether the line contributes to autoscaling.</summary>
    public bool EnableAutoscale { get; set; } = true;

    /// <summary>Gets or sets the line and label background color.</summary>
    public Color Color
    {
        get => LineStyle.Color;
        set
        {
            LineStyle.Color = value;
            LabelStyle.BackgroundColor = value;
        }
    }

    /// <summary>Gets or sets the coordinate position of the axis line.</summary>
    public double Position { get; set; }

    /// <summary>Gets the legend item represented by this line.</summary>
    public IEnumerable<LegendItem> LegendItems =>
        LegendItem.Single(new() { Plottable = this, LabelText = ExcludeFromLegend ? string.Empty : LegendText, LineStyle = LineStyle, MarkerStyle = MarkerStyle.None, });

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

    /// <summary>Determines whether the line is under the specified coordinate rectangle.</summary>
    /// <param name="rect">The coordinate rectangle to test.</param>
    /// <returns><see langword="true"/> when the line is draggable and its y-coordinate is contained by the rectangle.</returns>
    public virtual bool IsUnderMouse(CoordinateRect rect) => IsDraggable && rect.ContainsY(Y);
}
