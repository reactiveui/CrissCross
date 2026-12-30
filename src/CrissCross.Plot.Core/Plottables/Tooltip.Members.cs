// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class Tooltip
{
    /// <summary>Gets or sets the tooltip outline style.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = Constants.DefaultLineWidth };

    /// <summary>Gets or sets the tooltip outline width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the tooltip outline pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the tooltip outline color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the tooltip fill style.</summary>
    public FillStyle FillStyle { get; set; } = new();

    /// <summary>Gets or sets the tooltip fill color.</summary>
    public Color FillColor { get => FillStyle.Color; set => FillStyle.Color = value; }

    /// <summary>Gets or sets the tooltip hatch color.</summary>
    public Color FillHatchColor { get => FillStyle.HatchColor; set => FillStyle.HatchColor = value; }

    /// <summary>Gets or sets the tooltip hatch pattern.</summary>
    public IHatch? FillHatch { get => FillStyle.Hatch; set => FillStyle.Hatch = value; }

    /// <summary>Gets or sets whether this tooltip is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position this tooltip.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this tooltip.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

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

    /// <summary>Gets the axis limits occupied by this tooltip and its tail.</summary>
    /// <returns>The axis limits of the tooltip and its tail.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => new AxisLimits(LabelLocation)
            .Expanded(TipLocation);
}
