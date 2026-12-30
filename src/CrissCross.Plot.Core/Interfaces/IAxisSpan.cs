// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A filled band across the plot between two positions of an axis, which can be dragged and resized.</summary>
public interface IAxisSpan : IPlottable, IHasLine, IHasFill, IHasLegendText
{
    /// <summary>Gets or sets whether the span counts when the axes are scaled to the data.</summary>
    bool EnableAutoscale { get; set; }

    /// <summary>Gets or sets whether the span can be moved.</summary>
    bool IsDraggable { get; set; }

    /// <summary>Gets or sets whether the edges of the span can be moved.</summary>
    bool IsResizable { get; set; }

    /// <summary>Finds what a rectangle around the pointer would drag.</summary>
    /// <param name="rect">The rectangle around the pointer.</param>
    /// <returns>The drag, or null when nothing is under the pointer.</returns>
    AxisSpanUnderMouse? UnderMouse(CoordinateRect rect);

    /// <summary>Checks whether the span can be dragged from a rectangle around the pointer.</summary>
    /// <param name="rect">The rectangle around the pointer.</param>
    /// <returns>Whether it is under the pointer.</returns>
    bool IsUnderMouse(CoordinateRect rect);

    /// <summary>Moves or resizes the span to follow the pointer.</summary>
    /// <param name="start">The drag that began.</param>
    /// <param name="mouseNow">The pointer position.</param>
    void DragTo(AxisSpanUnderMouse start, Coordinates mouseNow);
}
