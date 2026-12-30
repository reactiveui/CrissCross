// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A straight line at one position of an axis, which can be dragged.</summary>
public interface IAxisLine : IPlottable, IRenderLast, IHasLine, IHasLegendText, IHasLabel
{
    /// <summary>Gets or sets the coordinate of the line on its axis.</summary>
    double Position { get; set; }

    /// <summary>Gets or sets the color of the line and its label background.</summary>
    Color Color { get; set; }

    /// <summary>Gets or sets the label text.</summary>
    string Text { get; set; }

    /// <summary>Gets or sets the label alignment, or null to align by the side of the label.</summary>
    Alignment? ManualLabelAlignment { get; set; }

    /// <summary>Gets or sets whether the label is drawn on the opposite side of the plot.</summary>
    bool LabelOppositeAxis { get; set; }

    /// <summary>Gets or sets whether the line can be dragged.</summary>
    bool IsDraggable { get; set; }

    /// <summary>Gets or sets whether the line is left out of the legend.</summary>
    bool ExcludeFromLegend { get; set; }

    /// <summary>Gets or sets whether the line counts when the axes are scaled to the data.</summary>
    bool EnableAutoscale { get; set; }

    /// <summary>Checks whether the line can be dragged and lies within a rectangle.</summary>
    /// <param name="rect">The rectangle around the pointer.</param>
    /// <returns>Whether it is under the pointer.</returns>
    bool IsUnderMouse(CoordinateRect rect);
}
