// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Describes a plottable entry and its visual styles in a legend.</summary>
[System.Diagnostics.DebuggerDisplay("LegendItem: {IsVisible}")]
public partial class LegendItem : IHasLabel, IHasMarker, IHasLine, IHasFill, IHasArrow
{
    /// <summary>The label style, once it is used.</summary>
    private LabelStyle? _labelStyle;

    /// <summary>Gets an empty sequence of legend items.</summary>
    public static IEnumerable<LegendItem> None => [];

    /// <summary>Gets or sets whether this legend item is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the plottable associated with this legend item.</summary>
    public IPlottable? Plottable { get; set; }

    /// <summary>Gets or sets the position of this item among explicitly ordered legend items.</summary>
    public int? Index { get; set; }

    /// <summary>Gets or sets the label style used to render this legend item.</summary>
    public LabelStyle LabelStyle
    {
        // Items are made for every plottable, and the ones without text are dropped, so each style is made when it is first used.
        get => _labelStyle ??= new() { Alignment = Alignment.MiddleLeft };
        set => _labelStyle = value;
    }

    /// <summary>Gets or sets the label text.</summary>
    public string LabelText
    {
        get => _labelStyle?.Text ?? string.Empty;
        set
        {
            // A label without text is what an unused style already stands for.
            if (_labelStyle is null && string.IsNullOrEmpty(value))
            {
                return;
            }

            LabelStyle.Text = value;
        }
    }

    /// <summary>Gets or sets the outline width.</summary>
    public float OutlineWidth { get => OutlineStyle.Width; set => OutlineStyle.Width = value; }

    /// <summary>Gets or sets the outline pattern.</summary>
    public LinePattern OutlinePattern { get => OutlineStyle.Pattern; set => OutlineStyle.Pattern = value; }

    /// <summary>Gets or sets the outline color.</summary>
    public Color OutlineColor { get => OutlineStyle.Color; set => OutlineStyle.Color = value; }

    /// <summary>Gets or sets both the marker fill and line colors.</summary>
    public Color MarkerColor
    {
        get => MarkerFillColor;
        set
        {
            MarkerFillColor = value;
            MarkerLineColor = value;
        }
    }

    /// <summary>Gets or sets the marker line width.</summary>
    public float MarkerLineWidth { get => MarkerStyle.LineWidth; set => MarkerStyle.LineWidth = value; }

    /// <summary>Gets or sets the arrow style displayed by this legend item.</summary>
    public ArrowStyle ArrowStyle { get => field ??= new(); set; }

    /// <summary>Creates a legend item with the specified marker style.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="markerStyle">The marker style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, MarkerStyle markerStyle)
    {
        LegendItem item = new() { Plottable = plottable, LabelText = label, MarkerStyle = markerStyle, LineStyle = LineStyle.None, };

        return Single(item);
    }

    /// <summary>Creates a legend item with the specified marker and line styles.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="markerStyle">The marker style to display.</param>
    /// <param name="lineStyle">The line style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, MarkerStyle markerStyle, LineStyle lineStyle)
    {
        LegendItem item = new() { Plottable = plottable, LabelText = label, MarkerStyle = markerStyle, LineStyle = lineStyle, };

        return Single(item);
    }

    /// <summary>Creates a legend item with the specified line style.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="lineStyle">The line style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, LineStyle lineStyle)
    {
        LegendItem item = new() { Plottable = plottable, LabelText = label, MarkerStyle = MarkerStyle.None, LineStyle = lineStyle, };

        return Single(item);
    }

    /// <summary>Creates a legend item with the specified fill style.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="fillStyle">The fill style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, FillStyle fillStyle)
    {
        LegendItem item = new() { Plottable = plottable, LabelText = label, MarkerStyle = MarkerStyle.None, FillStyle = fillStyle, LineStyle = LineStyle.None, };

        return Single(item);
    }

    /// <summary>Creates a legend item with the specified fill and line styles.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="fillStyle">The fill style to display.</param>
    /// <param name="lineStyle">The line style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, FillStyle fillStyle, LineStyle lineStyle)
    {
        LegendItem item = new() { Plottable = plottable, LabelText = label, MarkerStyle = MarkerStyle.None, FillStyle = fillStyle, LineStyle = lineStyle, };

        return Single(item);
    }

    /// <summary>Creates a legend item with the specified line and marker styles.</summary>
    /// <param name="plottable">The associated plottable.</param>
    /// <param name="label">The legend label.</param>
    /// <param name="lineStyle">The line style to display.</param>
    /// <param name="markerStyle">The marker style to display.</param>
    /// <returns>A sequence containing the created item.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<LegendItem> Single(IPlottable plottable, string label, LineStyle lineStyle, MarkerStyle markerStyle) =>
        Single(plottable, label, markerStyle, lineStyle);
}
